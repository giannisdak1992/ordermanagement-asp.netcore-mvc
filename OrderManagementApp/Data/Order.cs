namespace OrderManagementApp.Data
{
    public class Order : BaseEntity
    {
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public int? StaffId { get; set; }
        public Staff? Staff { get; set; }
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new HashSet<OrderItem>();

        public decimal TotalAmount =>
            OrderItems?.Sum(i => i.Quantity * i.UnitPrice) ?? 0m;
    }
}
