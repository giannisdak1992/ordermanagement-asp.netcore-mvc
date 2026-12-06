
using Microsoft.EntityFrameworkCore.Storage;
using OrderManagementApp.Data;

namespace OrderManagementApp.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly OrderManagementAppDbContext _context;

        public UnitOfWork(OrderManagementAppDbContext context)
        {
            _context = context;
        }
        public UserRepository UserRepository => new(_context);

        public CustomerRepository CustomerRepository => new(_context);

        public InventoryRepository InventoryRepository => new(_context);

        public OrderRepository OrderRepository => new(_context);

        public OrderItemRepository OrderItemRepository => new(_context);

        public ProductRepository ProductRepository => new(_context);

        public StaffRepository StaffRepository => new(_context);

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await _context.Database.BeginTransactionAsync();
        }

        public async Task<bool> SaveAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
