using Microsoft.EntityFrameworkCore;

namespace OrderManagementApp.Data
{
    public class OrderManagementAppDbContext : DbContext
    {
        public OrderManagementAppDbContext()
        {

        }

        public OrderManagementAppDbContext(DbContextOptions options)
            :base(options)
        {

        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Customer> Customers { get; set; } = null!;
        public DbSet<Inventory> Inventories { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;
        
        public DbSet<OrderItem> OrderItems { get; set; } = null!;

        public DbSet<Product> Products { get; set; } = null!;

        public DbSet<Staff> Staffs { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(static entity =>
            {
                entity.ToTable("Users");
                entity.Property(e => e.UserRole).HasConversion<string>();
                entity.Property(e => e.InsertedAt)
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.ModifiedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("GETUTCDATE()");

                entity.HasIndex(e => e.Email, "IX_Users_Email").IsUnique();
                entity.HasIndex(e => e.Username, "IX_Users_Username").IsUnique();
            });

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.ToTable("Customers");
                entity.Property(e => e.InsertedAt)
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.ModifiedAt)
                    .ValueGeneratedOnAddOrUpdate()
                    .HasDefaultValueSql("GETUTCDATE()");
                entity.HasIndex(e => e.UserId, "IX_Customers_UserId").IsUnique();
                entity.HasIndex(e => e.Afm, "IX_Customers_Afm").IsUnique();
                entity.HasIndex(e => e.PhoneNumber, "IX_Customers_PhoneNumber").IsUnique();

            });

            modelBuilder.Entity<Inventory>(entity =>
            {
                entity.ToTable("Inventories");
                entity.Property(e => e.InsertedAt)
               .ValueGeneratedOnAdd()
               .HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.ModifiedAt)
                    .ValueGeneratedOnAddOrUpdate()
                    .HasDefaultValueSql("GETUTCDATE()");
                entity.HasIndex(e => e.ProductId, "IX_Inventories_ProductId");

            });

            modelBuilder.Entity<Order>(entity =>
            {
                entity.ToTable("Orders");
                entity.Property(e => e.InsertedAt)
              .ValueGeneratedOnAdd()
              .HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.ModifiedAt)
                    .ValueGeneratedOnAddOrUpdate()
                    .HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.OrderDate)
                    .ValueGeneratedOnAddOrUpdate()
                    .HasDefaultValueSql("GETUTCDATE()");
                entity.HasIndex(e => e.OrderDate, "IX_Orders_OrderDate");
            });

            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.ToTable("OrderItems");
                entity.Property(e => e.InsertedAt)
              .ValueGeneratedOnAdd()
              .HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
                entity.Property(e => e.ModifiedAt)
                    .ValueGeneratedOnAddOrUpdate()
                    .HasDefaultValueSql("GETUTCDATE()");
                entity.HasIndex(e => e.OrderId, "IX_Orders_OrderId");
                entity.HasIndex(e => e.ProductId, "IX_Orders_ProductId");
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("Products");
                entity.Property(e => e.InsertedAt)
              .ValueGeneratedOnAdd()
              .HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.Price).HasPrecision(18, 2);
                entity.Property(e => e.ModifiedAt)
                    .ValueGeneratedOnAddOrUpdate()
                    .HasDefaultValueSql("GETUTCDATE()");
                entity.HasIndex(e => e.Description, "IX_Products_Description").IsUnique();
            });

            modelBuilder.Entity<Staff>(entity =>
            {
                entity.ToTable("Staffs");
                entity.Property(e => e.InsertedAt)
                     .ValueGeneratedOnAdd()
                     .HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.ModifiedAt)
                    .ValueGeneratedOnAddOrUpdate()
                    .HasDefaultValueSql("GETUTCDATE()");
                entity.HasIndex(e => e.UserId, "IX_Staffs_UserId").IsUnique();
                entity.HasIndex(e => e.IsActive, "IX_Staffs_IsActive");

            });
        }



    }
}
