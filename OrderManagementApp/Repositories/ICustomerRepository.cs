using OrderManagementApp.Data;
using OrderManagementApp.Models;
using System.Linq.Expressions;

namespace OrderManagementApp.Repositories
{
    public interface ICustomerRepository
    {
        Task<List<Order>> GetCustomerOrdersAsync(int customerId);
        Task<Customer?> GetByPhoneNumberAsync(string phoneNumber);
        Task<Customer?> GetByAfmAsync(string Afm);
        
        Task<Customer?> GetByUserIdAsync(int  userId);
        Task<PaginatedResult<User>> GetPaginatedUsersCustomersAsync(int pageNumber, int pageSize);

        Task<PaginatedResult<User>> GetPaginatedUsersCustomersFilteredAsync(int pageNumber, int pageSize, List<Expression<Func<User, bool>>> predicates);

    }
}
