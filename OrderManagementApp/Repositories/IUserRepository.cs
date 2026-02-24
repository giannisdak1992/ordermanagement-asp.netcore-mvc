using OrderManagementApp.Data;
using OrderManagementApp.Models;
using System.Linq.Expressions;

namespace OrderManagementApp.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetUserAsync(string username, string password);
        Task<User?> UpdateUserAsync(int id, User user);

        Task<User?> GetByUsernameAsync(string username);

        Task<PaginatedResult<User>> GetAllUsersFilteredPaginatedAsync(int pageNumber, int pageSize,
            List<Expression<Func<User, bool>>> predicates);
    }
}
