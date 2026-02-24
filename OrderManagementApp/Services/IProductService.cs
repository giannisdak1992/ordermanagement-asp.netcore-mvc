using OrderManagementApp.Data;
using OrderManagementApp.DTO;
using OrderManagementApp.Models;


namespace OrderManagementApp.Services
    {
        public interface IProductService
        {
            Task<Product?> GetProductByIdAsync(int id);        

            Task<(Product product, int stock)?> GetProductWithStockAsync(string description);

            Task<Product?> CreateProductAsync(ProductCreateDTO product);

            Task<List<ProductSelectDTO>> GetAvailableProductsAsync();
            
        }
    }
