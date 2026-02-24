using OrderManagementApp.Core.Enums;

namespace OrderManagementApp.Data
{
    public class User : BaseEntity
    {
        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Firstname { get; set; } = null!;
        public string Lastname { get; set; } = null!;
        public UserRole UserRole { get; set; }

        public virtual Customer? Customer { get; set; }

        public virtual Staff? Staff { get; set; }

    }
}
