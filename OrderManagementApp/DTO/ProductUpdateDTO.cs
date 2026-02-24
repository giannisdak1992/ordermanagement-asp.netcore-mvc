using System.ComponentModel.DataAnnotations;

namespace OrderManagementApp.DTO
{
    public class ProductUpdateDTO
    {
        public int Id { get; set; }

        [StringLength(200, MinimumLength = 2,
            ErrorMessage = "Description must be between 2 and 200 characters")]
        public string Description { get; set; } = null!;

        [Range(0.01, double.MaxValue,
            ErrorMessage = "Price must be greater than zero")]
        public decimal Price { get; set; }
    }
}
