using Microsoft.EntityFrameworkCore.Storage;

namespace OrderManagementApp.Repositories
{
    public interface IUnitOfWork
    {
        UserRepository UserRepository { get; }
        CustomerRepository CustomerRepository { get; }

        InventoryRepository InventoryRepository { get; }

        OrderRepository OrderRepository { get; }

        OrderItemRepository OrderItemRepository { get; }

        ProductRepository ProductRepository { get; }

        StaffRepository StaffRepository { get; }

        Task<bool> SaveAsync();

        Task<IDbContextTransaction> BeginTransactionAsync();
    }
}
