using OrderManagementApp.Data;

namespace OrderManagementApp.DTO
{
    public class OrderDetailsDTO
    {
        public Order Order { get; set; } = null!;
        public List<OrderItem> Items { get; set; } = new();
        public decimal Total { get; set; }
    }
}
