using Microsoft.EntityFrameworkCore;
using OrderManagementApp.Data;
using OrderManagementApp.Models;
using OrderManagementApp.Security;
using System.Linq.Expressions;

namespace OrderManagementApp.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(OrderManagementAppDbContext context) : base(context)
        {
        }

        public async Task<PaginatedResult<User>> GetAllUsersFilteredPaginatedAsync(int pageNumber, int pageSize, List<Expression<Func<User, bool>>> predicates)
        {
            int skip = (pageNumber - 1) * pageSize;

            IQueryable<User> query = _context.Users;

            if (predicates != null && predicates.Any())
            {
                foreach (var predicate in predicates)
                {
                    query = query.Where(predicate);
                }
            }

            int totalRecords = await query.CountAsync();

            var users = await query
                .OrderBy(u => u.Id)
                .Skip(skip)
                .Take(pageSize)
                .ToListAsync();

            return new PaginatedResult<User>
            {
                Data = users,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalRecords
            };
        }


        public async Task<User?> GetByUsernameAsync(string username) =>
            await _context.Users.FirstOrDefaultAsync(u => u.Username == username);


        public async Task<User?> GetUserAsync(string username, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Username == username
                   || x.Email == username);
            if (user == null)
            {
                return null;
            }
            if (!EncryptionUtil.IsValidPassword(password, user.Password!))
            {
                return null;
            }
            return user;
        }

        public async Task<User?> UpdateUserAsync(int id, User user)
        {
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Id == user.Id);
            if (existingUser is null) return null;
            if (existingUser.Id != id) return null;

            _context.Users.Attach(user);
            _context.Entry(user).State = EntityState.Modified;
            return existingUser;
        }
    }
}
