using System.ComponentModel.DataAnnotations;

namespace OrderManagementApp.DTO
{
    public class OrderItemUpdateDTO
    {
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }
    }
}
