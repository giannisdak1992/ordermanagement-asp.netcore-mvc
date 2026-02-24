namespace OrderManagementApp.DTO
{
    public class OrderItemReadDTO
    {
        public int ProductId { get; set; }

        public string Description { get; set; } = null!;

        public decimal UnitPrice { get; set; }

        public int Quantity { get; set; }
        public decimal LineTotal => Quantity * UnitPrice;
    }
}
