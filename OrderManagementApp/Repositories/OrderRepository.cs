using Microsoft.EntityFrameworkCore;
using OrderManagementApp.Core.Enums;
using OrderManagementApp.Core.Filters;
using OrderManagementApp.Data;
using OrderManagementApp.DTO;
using OrderManagementApp.Models;
using System;
using System.Linq.Expressions;

namespace OrderManagementApp.Repositories
{
    public class OrderRepository : BaseRepository<Order>, IOrderRepository
    {
        public OrderRepository(OrderManagementAppDbContext context) : base(context)
        {
        }

        public async Task<PaginatedResult<Order>> GetPaginatedOrdersFilteredAsync(
            int pageNumber,int pageSize, List<Expression<Func<Order, bool>>>? predicates)
        {
            int skip = (pageNumber - 1) * pageSize;

            IQueryable<Order> query = _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Staff)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product);

            if (predicates != null && predicates.Any())
            {
                foreach (var predicate in predicates)
                {
                    query = query.Where(predicate);
                }
            }

            var totalRecords = await query.CountAsync();

            var orders = await query
                .OrderByDescending(o => o.OrderDate)
                .Skip(skip)
                .Take(pageSize)
                .ToListAsync();

            return new PaginatedResult<Order>
            {
                Data = orders,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalRecords
            };
        }

        public async Task<List<Order>> GetAllWithDetailsAsync()
        {
            return await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Staff)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        public async Task<List<Order>> GetOrdersByStaffAsync(int userId)
        {
            var staff = await _context.Staffs
        .FirstOrDefaultAsync(s => s.UserId == userId && s.IsActive);

            if (staff == null)
                return new();

            return await _context.Orders
                .Where(o => o.StaffId == staff.Id)
                .Include(o => o.Customer)
                    .ThenInclude(u => u.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        public async Task<List<Order>> SearchOrdersAsync(OrderSearchDTO filters)
        { 
            IQueryable<Order> query = _context.Orders
                .Include(o => o.Customer)
                    .ThenInclude(c => c.User)
                .Include(o => o.Staff)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product);

            if (filters.OrderId.HasValue)
                query = query.Where(o => o.Id == filters.OrderId.Value);

            if (!string.IsNullOrEmpty(filters.CustomerAFM))
                query = query.Where(o => o.Customer!.Afm == filters.CustomerAFM);

            if (filters.FromDate.HasValue)
                query = query.Where(o => o.OrderDate >= filters.FromDate.Value);

            if (filters.ToDate.HasValue)
                query = query.Where(o => o.OrderDate <= filters.ToDate.Value);

            if (filters.StaffId.HasValue)
                query = query.Where(o => o.StaffId == filters.StaffId.Value);

            return await query
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

        }

       public async Task<decimal> GetTotalRevenueAsync()
        {
            return await _context.OrderItems
                .SumAsync(oi => oi.UnitPrice * oi.Quantity);
        }

    }
}
