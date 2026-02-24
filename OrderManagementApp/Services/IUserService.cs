using OrderManagementApp.Core.Filters;
using OrderManagementApp.Data;
using OrderManagementApp.DTO;
using OrderManagementApp.Models;

namespace OrderManagementApp.Services
{
    public interface IUserService 
    {
        Task<User?> VerifyAndGetUserAsync(UserLoginDTO credentials);

        Task<User?> GetUserByUsernameAsync(string username);

        Task<PaginatedResult<User>> GetAllUsersFilteredPaginatedAsync(int pageNumber, int pageSize,
            UserFiltersDTO userFiltersDTO);
    }
}
