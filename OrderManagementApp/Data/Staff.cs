namespace OrderManagementApp.Data
{
    public class Staff : BaseEntity
    {
        public int UserId { get; set; }
        public virtual User User { get; set; } = null!;

        public bool IsActive { get; set; }

        public virtual ICollection<Order> Orders { get; set; } = new HashSet<Order>();

    }
}
