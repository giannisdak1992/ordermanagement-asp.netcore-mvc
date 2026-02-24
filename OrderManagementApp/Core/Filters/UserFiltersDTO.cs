using OrderManagementApp.Core.Enums;

namespace OrderManagementApp.Core.Filters
{
    public class UserFiltersDTO
    {
        public string? Username { get; set; }
        public string? Email { get; set; }

        public UserRole? UserRole { get; set; }
    }
}
