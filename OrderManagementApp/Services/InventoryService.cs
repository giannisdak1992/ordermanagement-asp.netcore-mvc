using OrderManagementApp.DTO;
using OrderManagementApp.Repositories;
using Serilog;

namespace OrderManagementApp.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<InventoryService> _logger = new LoggerFactory().AddSerilog().CreateLogger<InventoryService>();

        public InventoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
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
