namespace OrderManagementApp.Core.Filters
{
    public class OrderSearchDTO
    {
        public int? OrderId { get; set; }

        public string? CustomerAFM { get; set; }

        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }

        public int? StaffId { get; set; }

    }
}
