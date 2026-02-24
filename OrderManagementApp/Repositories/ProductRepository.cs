using Microsoft.EntityFrameworkCore;
using OrderManagementApp.Data;

namespace OrderManagementApp.Repositories
{
    public class ProductRepository : BaseRepository<Product>, IProductRepository
    {
        public ProductRepository(OrderManagementAppDbContext context) : base(context)
        {
        }


        public async Task<(Product product, int stock)?> GetProductWithStockByDescription(string? description)
        {
            var productStock = await _context.Products
                .Join(_context.Inventories,
                    p => p.Id,
                    i => i.ProductId,
                    (p, i) => new { Product = p, Stock = i.Stock})
                .FirstOrDefaultAsync(pi => pi.Product.Description == description);

            if (productStock == null) return null;
            return (productStock.Product, productStock.Stock);
        }


        public async Task<Product?> GetProductByDescriptionAsync(string description)
        {
            return await _context.Products
                .FirstOrDefaultAsync(p => p.Description == description);
        }
    }
}
