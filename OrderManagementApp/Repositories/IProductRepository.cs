using OrderManagementApp.Data;

namespace OrderManagementApp.Repositories
{
    public interface IProductRepository
    {
        Task<(Product product, int stock)?> GetProductWithStockByDescription(string? description);
        Task<Product?> GetProductByDescriptionAsync(string description);
    }
}
