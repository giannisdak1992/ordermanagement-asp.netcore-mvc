using OrderManagementApp.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace OrderManagementApp.DTO
{
    public class StaffSignupDTO
    {
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Username must be between 2 and 50 characters")]
        public string? Username { get; set; }
        [RegularExpression(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*\W).{8,}$",
    ErrorMessage = "Password must contain at least one uppercase, one lowercase, one digit, and one special character")]

        public string? Password { get; set; }
        [StringLength(100, ErrorMessage = "Email must not exceed 100 characters")]
        [EmailAddress(ErrorMessage = "Invalid email Address")]

        public string? Email { get; set; }

        [StringLength(50, MinimumLength = 2, ErrorMessage = "Firstname must be between 2 and 50 characters")]

        public string? Firstname { get; set; }

        [StringLength(50, MinimumLength = 2, ErrorMessage = "Lastname must be between 2 and 50 characters")]

        public string? Lastname { get; set; }


        [StringLength(15, MinimumLength = 10, ErrorMessage = "Phone number must be at least 10 characters and not exceed 15")]

        public string? PhoneNumber { get; set; }

        [StringLength(100, MinimumLength = 2, ErrorMessage = "Address must be between 2 and 100 characters")]

        public string? Address { get; set; }

        [StringLength(9, MinimumLength = 9, ErrorMessage = "Afm must be 9 characters")]

        public string? Afm { get; set; }

        [StringLength(50, MinimumLength = 4, ErrorMessage = "City must be between 4 and 50 characters")]

        public string? City { get; set; }

        public bool IsActive { get; set; } = true;

       
    }
}
