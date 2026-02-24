namespace OrderManagementApp.Data
{
    public class Product : BaseEntity
    {
        public string Description { get; set; } = null!;

        public decimal Price { get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; } = new HashSet<OrderItem>();

    }
}
