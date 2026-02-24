using Microsoft.EntityFrameworkCore;
using OrderManagementApp.Data;
using System.Collections.Generic;

namespace OrderManagementApp.Repositories
{
    public class StaffRepository : BaseRepository<Staff>, IStaffRepository
    {
        public StaffRepository(OrderManagementAppDbContext context) : base(context)
        {
        }

        public async Task<List<Staff>> GetAllActiveStaffAsync()
        {
           return await _context.Staffs
                .Where(s => s.IsActive)
                .Include(s => s.User)
                .ToListAsync();
        }

        public async Task<List<Order>> GetStaffOrdersAsync(int userId)
        {
            var staffId = await _context.Staffs
                .Where(s => s.UserId == userId && s.IsActive)
                .Select(s => s.Id)
                .FirstOrDefaultAsync();

            if (staffId == 0)
                return new List<Order>();

            return await _context.Orders
                .Where(o => o.StaffId == staffId)
                .Include(o => o.Customer)
                    .ThenInclude(c => c.User)   
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }



    }
}
