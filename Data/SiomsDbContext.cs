using Microsoft.EntityFrameworkCore;
using SIOMS.Models;

namespace SIOMS.Data
{
    public class SiomsDbContext : DbContext
    {
        public SiomsDbContext(DbContextOptions<SiomsDbContext> options) : base(options) { }

        public DbSet<Customer> Customers { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<OrderItem> OrderItems { get; set; } = null!;
        public DbSet<Product> Products { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Customer>(b =>
            {
                b.HasKey(c => c.CustomerId);
                b.Property(c => c.Name).IsRequired();
                b.Property(c => c.Email).IsRequired(false);
            });

            modelBuilder.Entity<Order>(b =>
            {
                b.HasKey(o => o.OrderId);
                b.Property(o => o.TotalAmount).HasColumnType("decimal(18,2)");
                b.HasMany(o => o.Items).WithOne(i => i.Order).HasForeignKey(i => i.OrderId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<OrderItem>(b =>
            {
                b.HasKey(i => i.OrderItemId);
                b.Property(i => i.ProductId).IsRequired();
                b.Property(i => i.UnitPrice).HasColumnType("decimal(18,2)");
                b.HasOne(i => i.Product).WithMany().HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.Restrict);
                b.HasOne(i => i.Order).WithMany(o => o.Items).HasForeignKey(i => i.OrderId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Product>(b =>
            {
                b.HasKey(p => p.ProductId);
                b.Property(p => p.Name).IsRequired();
                b.Property(p => p.UnitPrice).HasColumnName("UnitPrice").HasColumnType("decimal(18,2)");
                b.Property(p => p.Category).HasMaxLength(100).IsRequired(false);
                b.Property(p => p.StockQuantity).IsRequired();
                b.Property(p => p.CreatedDate).HasColumnType("datetime2");
            });
        }
    }
}
