using Microsoft.EntityFrameworkCore;
using OrderManagementApp.Core.Enums;
using OrderManagementApp.Data;
using OrderManagementApp.Models;
using System.Linq.Expressions;

namespace OrderManagementApp.Repositories
{
    public class CustomerRepository : BaseRepository<Customer>, ICustomerRepository
    {
        public CustomerRepository(OrderManagementAppDbContext context)
            : base(context)
        {
        }

        public async Task<Customer?> GetByAfmAsync(string? Afm)
        {
            return await _context.Customers
                .Where(c => c.Afm == Afm)
                .FirstOrDefaultAsync();
        }

        public async Task<Customer?> GetByUserIdAsync(int userId)
        {
            return await _context.Customers
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }

        public async Task<Customer?> GetByPhoneNumberAsync(string? phoneNumber)
        {
           return await _context.Customers
                .Where(c => c.PhoneNumber == phoneNumber)
                .FirstOrDefaultAsync();
        }

        public async Task<List<Order>> GetCustomerOrdersAsync(int customerId)
        {
            List<Order> orders;

            orders = await _context.Orders
                .Where(o => o.CustomerId == customerId)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return orders;
        }

        public async Task<PaginatedResult<User>> GetPaginatedUsersCustomersAsync(int pageNumber, int pageSize)
        {
            var totalRecords = await _context.Users
                .Where(u => u.UserRole == UserRole.Customer)
                .CountAsync();
            int skip = (pageNumber - 1) * pageSize;

            var usersWithCustomerRole = await _context.Users
                .Where(u => u.UserRole == UserRole.Customer)
                .Include(u => u.Customer)
                .Skip(skip)
                .Take(pageSize)
                .ToListAsync();

            return new PaginatedResult<User>
            {
                Data = usersWithCustomerRole,
                TotalRecords = totalRecords,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<PaginatedResult<User>> GetPaginatedUsersCustomersFilteredAsync(int pageNumber, int pageSize, List<Expression<Func<User, bool>>> predicates)
        {
            IQueryable<User> query = _context.Users
                .Where(u => u.UserRole == UserRole.Customer)
                .Include(u => u.Customer);

            // filters
            if (predicates != null && predicates.Any())
            {
                foreach (var predicate in predicates)
                {
                    query = query.Where(predicate);
                }
            }

            // count
            var totalRecords = await query.CountAsync();

            // pagination
            int skip = (pageNumber - 1) * pageSize;

            var usersCustomers = await query
                .Skip(skip)
                .Take(pageSize)
                .ToListAsync();

            return new PaginatedResult<User>
            {
                Data = usersCustomers,
                TotalRecords = totalRecords,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }
    }
}
