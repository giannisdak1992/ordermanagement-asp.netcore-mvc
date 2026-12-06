using OrderManagementApp.Data;

namespace OrderManagementApp.Repositories
{
    public interface IInventoryRepository
    {
        Task<int> GetStockAsync(int productId);
        Task<bool> SetStockAsync(int productId, int quantity);

        Task<bool> IncreaseStockAsync(int productId, int quantity);
        Task<bool> DecreaseStockAsync(int productId, int quantity);

        Task<bool> TryDecreaseStockAtomicAsync(int productId, int quantity);
        Task<bool> HasSufficientStockAsync(int productId, int requestedQuantity);

        Task<IEnumerable<Inventory>> GetAvailableProductsAsync();
        Task<Inventory?> GetByProductIdAsync(int productId);

    }
}
