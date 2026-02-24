using OrderManagementApp.Data;
using OrderManagementApp.DTO;

namespace OrderManagementApp.Services
{
    public interface IStaffService
    {
        Task<Staff> SignupUserStaffAsync(StaffSignupDTO request);

        Task<IEnumerable<Staff>> GetAllActiveStaffAsync();

        Task<IEnumerable<Order>> GetStaffOrdersAsync(int staffId);

        Task<int> GetTotalStaffCountAsync();
    }
}
