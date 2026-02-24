namespace OrderManagementApp.Data
{
    public class Customer : BaseEntity
    {
        public string PhoneNumber { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string Afm { get; set; } = null!;
        public string City { get; set; } = null!;

        public int UserId { get; set; }
        public virtual User User { get; set; } = null!;

        public virtual ICollection<Order> Orders { get; set; } = new HashSet<Order>();
    }
}
