namespace OrderManagementApp.DTO
{
    public class ProductSelectDTO
    {
        public int ProductId { get; set; }
        public string Description { get; set; } = null!;

        public decimal Price { get; set; }

        public int AvailableStock { get; set; }
    }
}
