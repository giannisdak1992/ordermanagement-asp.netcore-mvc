using Microsoft.EntityFrameworkCore;
using OrderManagementApp.Data;

namespace OrderManagementApp.Repositories
{
    public class InventoryRepository : BaseRepository<Inventory>, IInventoryRepository
    {
        public InventoryRepository(OrderManagementAppDbContext context) 
            : base(context)
        {
        }

        public async Task<bool> DecreaseStockAsync(int productId, int quantity)
        {
            if (quantity <= 0) return false;

            var inventory = await GetByProductIdAsync(productId);
            if (inventory == null || inventory.Stock < quantity) return false;

            inventory.Stock -= quantity;
            return true;
        }

        public async Task<bool> TryDecreaseStockAtomicAsync(int productId, int quantity)
        {
            if (quantity <= 0) return false;

            int affectedRows = await _context.Inventories
                .Where(i => i.ProductId == productId && i.Stock >= quantity)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(i => i.Stock, i => i.Stock - quantity));
            return true;
        }
        public async Task<Inventory?> GetByProductIdAsync(int productId)
        {
            return await _context.Inventories
                .Include(i => i.Product)
                .FirstOrDefaultAsync(i => i.ProductId == productId);
        }

        public async Task<int> GetStockAsync(int productId)
        {
            var inventory = await GetByProductIdAsync(productId);
            return inventory?.Stock ?? 0;

        }

        public async Task<bool> HasSufficientStockAsync(int productId, int requestedQuantity)
        {
            var stock = await GetStockAsync(productId);
            return stock >= requestedQuantity;
        }

        public async Task<bool> IncreaseStockAsync(int productId, int quantity)
        {
            if (quantity <= 0) return false;

            var inventory = await GetByProductIdAsync(productId);
            if (inventory == null) return false;

            inventory.Stock += quantity;
            return true;
        }

        public async Task<IEnumerable<Inventory>> GetAvailableProductsAsync()
        {
            return await _context.Inventories
                .Include(i => i.Product)
                .Where(i => i.Stock > 0)
                .ToListAsync();
        }

        public async Task<bool> SetStockAsync(int productId, int quantity)
        {

            if (quantity < 0) return false;

            var inventory = await GetByProductIdAsync(productId);
            if (inventory == null) return false;

            inventory.Stock = quantity;
            return true;
        }
    }
}
