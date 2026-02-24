using AutoMapper;
using OrderManagementApp.Data;
using OrderManagementApp.DTO;
using OrderManagementApp.Exceptions;
using OrderManagementApp.Repositories;
using Serilog;

namespace OrderManagementApp.Services
{
    public class OrderItemService : IOrderItemService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<OrderItemService> _logger = new LoggerFactory().AddSerilog().CreateLogger<OrderItemService>();

        public OrderItemService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<OrderItem>> GetOrderItemsByOrderIdAsync(int orderId)
        {
            try
            {
                var order = await _unitOfWork.OrderRepository.GetAsync(orderId);
                if (order is null)
                    throw new EntityNotFoundException("Order", $"Order with id {orderId} was not found");

                return await _unitOfWork.OrderItemRepository.GetOrderItemsByIdAsync(orderId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving items for Order {OrderId}", orderId);
                throw;
            }
        }

        public async Task<decimal> GetOrderTotalAsync(int orderId)
        {
            try
            {
                var items = await GetOrderItemsByOrderIdAsync(orderId);
                return items.Sum(i => i.LineTotal);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating total for Order {OrderId}", orderId);
                throw;
            }
        }

        public async Task<OrderItem> AddOrderItemAsync(int orderId, OrderItemCreateDTO dto)
        {
            if (dto is null)
                throw new InvalidArgumentException("OrderItem", "OrderItem data is required");

            if (dto.Quantity <= 0)
                throw new InvalidArgumentException("OrderItem", "Quantity must be greater than zero");

            try
            {
                var order = await _unitOfWork.OrderRepository.GetAsync(orderId);
                if (order is null)
                    throw new EntityNotFoundException("Order", $"Order with id {orderId} was not found");

                var product = await _unitOfWork.ProductRepository.GetAsync(dto.ProductId);
                if (product is null)
                    throw new EntityNotFoundException("Product", $"Product with id {dto.ProductId} was not found");

                var inventory = await _unitOfWork.InventoryRepository.GetByProductIdAsync(dto.ProductId);
                if (inventory is null || inventory.Stock < dto.Quantity)
                    throw new InvalidArgumentException("Stock", $"Not enough stock for {product.Description}");

                var orderItem = new OrderItem
                {
                    OrderId = orderId,
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity,
                    UnitPrice = product.Price
                };

                await _unitOfWork.OrderItemRepository.AddAsync(orderItem);

                inventory.Stock -= dto.Quantity;

                await _unitOfWork.SaveAsync();

                _logger.LogInformation("OrderItem for product {ProductId} added to order {OrderId}", dto.ProductId, orderId);

                return orderItem;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding OrderItem for Order {OrderId} and Product {ProductId}", orderId, dto.ProductId);
                throw;
            }
        }

        public async Task<bool> UpdateOrderItemQuantityAsync(int orderItemId, OrderItemUpdateDTO dto)
        {
            if (dto is null)
                throw new InvalidArgumentException("OrderItem", "Updated quantity is required");

            if (dto.Quantity <= 0)
                throw new InvalidArgumentException("OrderItem", "Quantity must be greater than zero");

            try
            {
                var orderItem = await _unitOfWork.OrderItemRepository.GetAsync(orderItemId);
                if (orderItem is null)
                    throw new EntityNotFoundException("OrderItem", $"OrderItem with id {orderItemId} was not found");

                var inventory = await _unitOfWork.InventoryRepository.GetByProductIdAsync(orderItem.ProductId);
                if (inventory is null)
                    throw new EntityNotFoundException("Inventory", $"Inventory for product {orderItem.ProductId} was not found");

                int diff = dto.Quantity - orderItem.Quantity;

                if (diff > 0)
                {
                    if (inventory.Stock < diff)
                        throw new ServerException("Stock", "Not enough stock to update quantity");

                    inventory.Stock -= diff;
                }
                else if (diff < 0)
                {
                    inventory.Stock += Math.Abs(diff);
                }

                orderItem.Quantity = dto.Quantity;

                await _unitOfWork.SaveAsync();

                _logger.LogInformation("OrderItem {OrderItemId} quantity updated to {Quantity}", orderItemId, dto.Quantity);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating OrderItem {OrderItemId}", orderItemId);
                throw;
            }
        }

        public async Task<bool> DeleteOrderItemAsync(int orderItemId)
        {
            try
            {
                var orderItem = await _unitOfWork.OrderItemRepository.GetAsync(orderItemId);
                if (orderItem is null)
                    throw new EntityNotFoundException("OrderItem", $"OrderItem with id {orderItemId} was not found");

                var inventory = await _unitOfWork.InventoryRepository.GetByProductIdAsync(orderItem.ProductId);
                if (inventory is not null)
                    inventory.Stock += orderItem.Quantity;

                await _unitOfWork.OrderItemRepository.DeleteAsync(orderItemId);
                await _unitOfWork.SaveAsync();

                _logger.LogInformation("OrderItem {OrderItemId} deleted successfully", orderItemId);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting OrderItem {OrderItemId}", orderItemId);
                throw;
            }
        }
    }
}
