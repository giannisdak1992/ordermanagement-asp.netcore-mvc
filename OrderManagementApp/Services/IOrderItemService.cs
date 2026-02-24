using OrderManagementApp.Data;
using OrderManagementApp.DTO;

namespace OrderManagementApp.Services
{
    public interface IOrderItemService
    {
      
        Task<IEnumerable<OrderItem>> GetOrderItemsByOrderIdAsync(int orderId);

       
        Task<decimal> GetOrderTotalAsync(int orderId);

      
        Task<OrderItem> AddOrderItemAsync(int orderId, OrderItemCreateDTO dto);

    
        Task<bool> UpdateOrderItemQuantityAsync(int orderItemId, OrderItemUpdateDTO dto);

    
        Task<bool> DeleteOrderItemAsync(int orderItemId);
    }
}
