using OrderManagementApp.DTO;

namespace OrderManagementApp.Services
{
    public interface IInventoryService
    {
        Task<List<ProductSelectDTO>> GetAvailableProductsAsync();
        
    }
}
