using OrderManagementApp.Core.Filters;
using OrderManagementApp.Data;
using OrderManagementApp.DTO;

namespace OrderManagementApp.Services
{
    public interface IOrderService
    {
        Task<Order> CreateOrderAsync(int userId, OrderCreateDTO dto);

        Task<Order?> GetOrderByIdAsync(int orderId);

        Task<List<Order>> GetOrdersByCustomerAsync(int customerId);

        Task<List<Order>> GetAllOrdersAsync();

        Task AssignOrderToStaffAsync(int orderId, int staffId);

        Task<List<Order>> GetOrdersByStaffAsync(int staffId);

        Task<List<Order>> SearchOrdersAsync(OrderSearchDTO filters);

        Task<int> GetTotalOrdersCountAsync();

        Task<decimal> GetTotalRevenueAsync();
    }
}
