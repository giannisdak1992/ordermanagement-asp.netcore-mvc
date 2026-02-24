using OrderManagementApp.Data;

namespace OrderManagementApp.DTO
{
    public class OrderReadDTO
    {
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public DateTime OrderDate { get; set; } 
        public int? StaffId { get; set; }
        public Staff? Staff { get; set; }
        public List<OrderItemReadDTO> Items { get; set; } = new();

        public decimal TotalAmount { get; set; }
    }
}
