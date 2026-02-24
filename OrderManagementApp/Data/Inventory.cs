namespace OrderManagementApp.Data
{
    public class Inventory : BaseEntity
    {
        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public int Stock { get; set; }
    }
}
