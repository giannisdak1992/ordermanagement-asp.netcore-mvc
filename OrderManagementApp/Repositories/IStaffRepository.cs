using OrderManagementApp.Data;

namespace OrderManagementApp.Repositories
{
    public interface IStaffRepository
    {
        Task<List<Order>> GetStaffOrdersAsync(int userId);
        Task<List<Staff>> GetAllActiveStaffAsync();

    }
}
