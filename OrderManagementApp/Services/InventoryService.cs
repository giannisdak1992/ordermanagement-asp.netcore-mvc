using OrderManagementApp.DTO;
using OrderManagementApp.Repositories;
using Serilog;

namespace OrderManagementApp.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<InventoryService> _logger;

        public InventoryService(IUnitOfWork unitOfWork, ILogger<InventoryService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        /// <summary>
        /// fetch all products that currently have available stock.
        /// used when creating orders in order that users can select valid products
        /// </summary>
        
        public async Task<List<ProductSelectDTO>> GetAvailableProductsAsync()
        {
            var inventories = await _unitOfWork.InventoryRepository.GetAvailableProductsAsync();
            // for each inventory i, create a new object ProductSelectDTO and convert it to List<ProductSelectDTO>
            return inventories.Select(i => new ProductSelectDTO
            {
                ProductId = i.ProductId,
                Description = i.Product!.Description,
                Price = i.Product.Price,
                AvailableStock = i.Stock
            }).ToList();
        }
    }
}
