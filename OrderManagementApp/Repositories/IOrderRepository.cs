using OrderManagementApp.Core.Filters;
using OrderManagementApp.Data;
using OrderManagementApp.DTO;
using OrderManagementApp.Models;
using System.Linq.Expressions;

namespace OrderManagementApp.Repositories
{
    public interface IOrderRepository
    {
        Task<PaginatedResult<Order>> GetPaginatedOrdersFilteredAsync(
           int pageNumber, int pageSize, List<Expression<Func<Order, bool>>>? predicates);

        Task<List<Order>> GetAllWithDetailsAsync();

        Task<List<Order>> GetOrdersByStaffAsync(int staffId);

        Task<List<Order>> SearchOrdersAsync(OrderSearchDTO filters);

        Task<decimal> GetTotalRevenueAsync();
      

    }

   
}
