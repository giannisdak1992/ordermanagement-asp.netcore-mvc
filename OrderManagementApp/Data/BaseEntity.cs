namespace OrderManagementApp.Data
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime InsertedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }
    }
}
