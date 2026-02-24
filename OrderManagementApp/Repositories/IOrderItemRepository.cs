using OrderManagementApp.Data;

namespace OrderManagementApp.Repositories
{
    public interface IOrderItemRepository
    {
        Task<IEnumerable<OrderItem>> GetOrderItemsByIdAsync(int orderId);
    }
  
}
