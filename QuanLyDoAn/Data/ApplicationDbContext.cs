using Microsoft.EntityFrameworkCore;
using QuanLyDoAn.Models;

namespace QuanLyDoAn.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Package> Packages { get; set; }
        public DbSet<PackageItem> PackageItems { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<CartPackage> CartPackages { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<OrderPackage> OrderPackages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<PackageItem>()
                .HasKey(pi => new { pi.PackageId, pi.ItemId });

            modelBuilder.Entity<CartItem>()
                .HasKey(ci => new { ci.CartId, ci.ItemId });

            modelBuilder.Entity<CartPackage>()
                .HasKey(cp => new { cp.CartId, cp.PackageId });

            modelBuilder.Entity<OrderItem>()
                .HasKey(oi => new { oi.OrderId, oi.ItemId });

            modelBuilder.Entity<OrderPackage>()
                .HasKey(op => new { op.OrderId, op.PackageId });

            // Khởi tạo dữ liệu
            // Tạo tài khoản
            modelBuilder.Entity<User>().HasData(
                new User 
                { 
                    Id = 1,
                    Username = "admin",
                    Email = "admin@qlda.com",
                    PasswordHash = "jZae727K08KaOmKSgOaGzww/XVqGr/PKEgIMkjrcbJI=", // MK "123456"
                    FirstName = "Quan Ly",
                    LastName = "Do An",
                    PhoneNumber = "0123456789",
                    Address = "123 Do An",
                    Role = "Admin",
                    CreatedAt = DateTime.Now,
                    IsActive = true
                }
            );

            // Tạo sản phẩm
            modelBuilder.Entity<Item>().HasData(
                new Item
                {
                    Id = 1,
                    Name = "Gà giòn",
                    Description = "Gà giòn mới nóng",
                    BasePrice = 29990,
                    ImageUrl = "https://jollibee.com.vn/media/wysiwyg/today/ga_gion_vui_ve.png",
                    CreatedAt = DateTime.Now,
                    IsActive = true
                },
                new Item
                {
                    Id = 2,
                    Name = "Gà cay",
                    Description = "Gà siêu cay",
                    BasePrice = 31990,
                    ImageUrl = "https://jollibee.com.vn/media/wysiwyg/today/ga_sot_cay.png",
                    CreatedAt = DateTime.Now,
                    IsActive = true
                },
                new Item
                {
                    Id = 3,
                    Name = "Cơm gà giòn",
                    Description = "Cơm kèm với gà giòn ngon",
                    BasePrice = 79990,
                    ImageUrl = "https://jollibee.com.vn/media/catalog/product/cache/9011257231b13517d19d9bae81fd87cc/g/_/g_gi_n_vui_v_-_5.png",
                    CreatedAt = DateTime.Now,
                    IsActive = true
                }
            );

            // Tạo gói hàng
            modelBuilder.Entity<Package>().HasData(
                new Package
                {
                    Id = 1,
                    Name = "Cơm gà kèm với gà giòn",
                    Description = "Cơm gà kèm miếng gà giòn",
                    DiscountPercentage = 10,
                    CreatedAt = DateTime.Now,
                    IsActive = true
                },
                new Package
                {
                    Id = 2,
                    Name = "Cơm gà kèm với gà cay",
                    Description = "Cơm gà giòn kèm với miếng gà sốt cay",
                    DiscountPercentage = 10,
                    CreatedAt = DateTime.Now,
                    IsActive = true
                }
            );

            // Cho sản phẩm vào gói
            modelBuilder.Entity<PackageItem>().HasData(
                new PackageItem
                {
                    PackageId = 1,
                    ItemId = 1,
                    Quantity = 1,
                    IndividualDiscount = 0,
                    CreatedAt = DateTime.Now,
                    IsActive = true
                },
                new PackageItem
                {
                    PackageId = 1,
                    ItemId = 3,
                    Quantity = 1,
                    IndividualDiscount = 0,
                    CreatedAt = DateTime.Now,
                    IsActive = true
                },
                new PackageItem
                {
                    PackageId = 2,
                    ItemId = 2,
                    Quantity = 1,
                    IndividualDiscount = 0,
                    CreatedAt = DateTime.Now,
                    IsActive = true
                },
                new PackageItem
                {
                    PackageId = 2,
                    ItemId = 3,
                    Quantity = 2,
                    IndividualDiscount = 0,
                    CreatedAt = DateTime.Now,
                    IsActive = true
                }
            );
        }
    }
}