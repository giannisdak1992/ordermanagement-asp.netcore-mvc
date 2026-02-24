namespace OrderManagementApp.DTO
{
    public class ProductReadDTO
    {
        public int Id { get; set; }
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }
}
