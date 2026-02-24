using OrderManagementApp.Data;
using OrderManagementApp.DTO;
using OrderManagementApp.Models;

namespace OrderManagementApp.Services
{
    public interface ICustomerService
    {
        Task SignupUserCustomerAsync(CustomerSignupDTO request);

        Task<PaginatedResult<User>> GetPaginatedUsersCustomersAsync(int pageNumber, int pageSize);

        Task<int> GetCustomerCountAsync();
        Task<Customer?> GetCustomerByAfmAsync(string afm);

        Task<int> GetTotalCustomersCountAsync();
    }
}
