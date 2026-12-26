using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
	// DbContext đại diện cho phiên làm việc với cơ sở dữ liệu SQL Server
	public class SupermarketDbContext : DbContext
	{
		// Mật khẩu mẫu "123456" được băm bằng SHA-256, không lưu văn bản thuần
		private const string DemoPasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92";

		public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options) { }

		// Khai báo 6 bảng dữ liệu ánh xạ từ Model
		public DbSet<User> Users { get; set; } = null!;
		public DbSet<Category> Categories { get; set; } = null!;
		public DbSet<Product> Products { get; set; } = null!;
		public DbSet<Customer> Customers { get; set; } = null!;
		public DbSet<Order> Orders { get; set; } = null!;
		public DbSet<OrderDetail> OrderDetails { get; set; } = null!;

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			// Các cột nghiệp vụ không được phép trùng lặp
			modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
			modelBuilder.Entity<Product>().HasIndex(p => p.Barcode).IsUnique();
			modelBuilder.Entity<Customer>().HasIndex(c => c.PhoneNumber).IsUnique();
			modelBuilder.Entity<Order>().HasIndex(o => o.OrderCode).IsUnique();

			// Dữ liệu mồi (Data Seeding): mỗi bảng 15 dòng mẫu
			SeedUsers(modelBuilder);
			SeedCategories(modelBuilder);
			SeedProducts(modelBuilder);
			SeedCustomers(modelBuilder);
			SeedOrders(modelBuilder);
			SeedOrderDetails(modelBuilder);
		}

		private static void SeedUsers(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<User>().HasData(
				new User { UserId = 1, Username = "admin", PasswordHash = DemoPasswordHash, FullName = "Quản trị viên hệ thống", Role = "Admin", IsActive = true },
				new User { UserId = 2, Username = "cashier", PasswordHash = DemoPasswordHash, FullName = "Nguyễn Thị Thu Ngân", Role = "Cashier", IsActive = true },
				new User { UserId = 3, Username = "cashier02", PasswordHash = DemoPasswordHash, FullName = "Trần Văn Hùng", Role = "Cashier", IsActive = true },
				new User { UserId = 4, Username = "cashier03", PasswordHash = DemoPasswordHash, FullName = "Lê Thị Hoa", Role = "Cashier", IsActive = true },
				new User { UserId = 5, Username = "cashier04", PasswordHash = DemoPasswordHash, FullName = "Phạm Văn Dũng", Role = "Cashier", IsActive = true },
				new User { UserId = 6, Username = "manager01", PasswordHash = DemoPasswordHash, FullName = "Nguyễn Hoàng Anh", Role = "Admin", IsActive = true },
				new User { UserId = 7, Username = "cashier05", PasswordHash = DemoPasswordHash, FullName = "Võ Thị Bích", Role = "Cashier", IsActive = true },
				new User { UserId = 8, Username = "cashier06", PasswordHash = DemoPasswordHash, FullName = "Đặng Quốc Bảo", Role = "Cashier", IsActive = true },
				new User { UserId = 9, Username = "cashier07", PasswordHash = DemoPasswordHash, FullName = "Bùi Minh Tuấn", Role = "Cashier", IsActive = true },
				new User { UserId = 10, Username = "cashier08", PasswordHash = DemoPasswordHash, FullName = "Hồ Thị Ánh", Role = "Cashier", IsActive = true },
				new User { UserId = 11, Username = "cashier09", PasswordHash = DemoPasswordHash, FullName = "Ngô Văn Kiệt", Role = "Cashier", IsActive = true },
				new User { UserId = 12, Username = "cashier10", PasswordHash = DemoPasswordHash, FullName = "Đỗ Thị Hằng", Role = "Cashier", IsActive = true },
				new User { UserId = 13, Username = "manager02", PasswordHash = DemoPasswordHash, FullName = "Trịnh Đức Thắng", Role = "Admin", IsActive = true },
				new User { UserId = 14, Username = "cashier11", PasswordHash = DemoPasswordHash, FullName = "Lý Thị Ngọc", Role = "Cashier", IsActive = true },
				new User { UserId = 15, Username = "cashier12", PasswordHash = DemoPasswordHash, FullName = "Phan Văn Lộc", Role = "Cashier", IsActive = false }
			);
		}

		private static void SeedCategories(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<Category>().HasData(
				new Category { CategoryId = 1, CategoryName = "Bánh kẹo & Đồ ăn vặt", Description = "Snack, bánh quy, kẹo dẻo" },
				new Category { CategoryId = 2, CategoryName = "Nước giải khát & Trà", Description = "Nước ngọt, nước khoáng, trà" },
				new Category { CategoryId = 3, CategoryName = "Sữa & Sản phẩm từ sữa", Description = "Sữa tươi, sữa chua, phô mai" },
				new Category { CategoryId = 4, CategoryName = "Mì gói & Thực phẩm ăn liền", Description = "Mì ăn liền, phở khô, cháo gói" },
				new Category { CategoryId = 5, CategoryName = "Gia vị & Dầu ăn", Description = "Nước mắm, hạt nêm, dầu thực vật" },
				new Category { CategoryId = 6, CategoryName = "Gạo & Ngũ cốc", Description = "Gạo thơm, yến mạch, ngũ cốc ăn sáng" },
				new Category { CategoryId = 7, CategoryName = "Thực phẩm đông lạnh", Description = "Chả giò, xúc xích, há cảo" },
				new Category { CategoryId = 8, CategoryName = "Trái cây & Rau củ", Description = "Trái cây tươi, rau xanh đóng gói" },
				new Category { CategoryId = 9, CategoryName = "Thịt, cá & Hải sản", Description = "Thịt heo, thịt bò, cá, tôm" },
				new Category { CategoryId = 10, CategoryName = "Bánh mì & Bánh ngọt", Description = "Bánh mì sandwich, bánh kem, bánh ngọt" },
				new Category { CategoryId = 11, CategoryName = "Đồ dùng vệ sinh cá nhân", Description = "Xà phòng, kem đánh răng, dầu gội" },
				new Category { CategoryId = 12, CategoryName = "Hóa phẩm & Tẩy rửa", Description = "Nước giặt, nước lau sàn, nước rửa chén" },
				new Category { CategoryId = 13, CategoryName = "Văn phòng phẩm & Dụng cụ", Description = "Bút, sổ, pin, đèn pin" },
				new Category { CategoryId = 14, CategoryName = "Đồ uống có cồn", Description = "Bia, rượu, đồ uống lên men" },
				new Category { CategoryId = 15, CategoryName = "Hàng tiêu dùng khác", Description = "Khẩu trang, túi bóng, nến" }
			);
		}

		private static void SeedProducts(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<Product>().HasData(
				new Product { ProductId = 1, Barcode = "8934563130021", ProductName = "Bánh quy bơ Cosy 300g", Price = 28000m, StockQuantity = 120, CategoryId = 1 },
				new Product { ProductId = 2, Barcode = "8934563130038", ProductName = "Kẹo dẻo hương trái cây 150g", Price = 15000m, StockQuantity = 200, CategoryId = 1 },
				new Product { ProductId = 3, Barcode = "8935001201019", ProductName = "Nước ngọt Coca-Cola lon 330ml", Price = 10500m, StockQuantity = 300, CategoryId = 2 },
				new Product { ProductId = 4, Barcode = "8935001201026", ProductName = "Trà xanh Không Độ chai 500ml", Price = 12000m, StockQuantity = 250, CategoryId = 2 },
				new Product { ProductId = 5, Barcode = "8934673120015", ProductName = "Sữa tươi Vinamilk có đường 1L", Price = 32000m, StockQuantity = 90, CategoryId = 3 },
				new Product { ProductId = 6, Barcode = "8934673120022", ProductName = "Sữa chua Vinamilk lốc 4 hộp", Price = 25000m, StockQuantity = 80, CategoryId = 3 },
				new Product { ProductId = 7, Barcode = "8934567890123", ProductName = "Mì Hảo Hảo tôm chua cay", Price = 4500m, StockQuantity = 500, CategoryId = 4 },
				new Product { ProductId = 8, Barcode = "8934567890130", ProductName = "Phở bò Vifon gói 65g", Price = 7000m, StockQuantity = 200, CategoryId = 4 },
				new Product { ProductId = 9, Barcode = "8934826110017", ProductName = "Nước mắm Nam Ngư 500ml", Price = 30000m, StockQuantity = 60, CategoryId = 5 },
				new Product { ProductId = 10, Barcode = "8934826110024", ProductName = "Dầu ăn Tường An 1L", Price = 45000m, StockQuantity = 70, CategoryId = 5 },
				new Product { ProductId = 11, Barcode = "8934974120013", ProductName = "Gạo ST25 túi 5kg", Price = 190000m, StockQuantity = 40, CategoryId = 6 },
				new Product { ProductId = 12, Barcode = "8934974120020", ProductName = "Yến mạch Quaker 500g", Price = 65000m, StockQuantity = 35, CategoryId = 6 },
				new Product { ProductId = 13, Barcode = "8935048210011", ProductName = "Xúc xích Vissan 500g", Price = 62000m, StockQuantity = 55, CategoryId = 7 },
				new Product { ProductId = 14, Barcode = "8935048210028", ProductName = "Há cảo tôm đông lạnh 500g", Price = 58000m, StockQuantity = 30, CategoryId = 7 },
				new Product { ProductId = 15, Barcode = "8935123450014", ProductName = "Nước giặt Omo 3kg", Price = 145000m, StockQuantity = 45, CategoryId = 12 }
			);
		}

		private static void SeedCustomers(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<Customer>().HasData(
				new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "Quận 1, TP. HCM", RewardPoints = 150, MembershipRank = "Vàng" },
				new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "Quận 3, TP. HCM", RewardPoints = 50, MembershipRank = "Bạc" },
				new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "Quận Gò Vấp, TP. HCM", RewardPoints = 10, MembershipRank = "Chuẩn" },
				new Customer { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "Quận Bình Thạnh, TP. HCM", RewardPoints = 520, MembershipRank = "Bạch Kim" },
				new Customer { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "Quận Phú Nhuận, TP. HCM", RewardPoints = 80, MembershipRank = "Bạc" },
				new Customer { CustomerId = 6, CustomerName = "Đặng Minh Khôi", PhoneNumber = "0903344557", Address = "Quận 7, TP. HCM", RewardPoints = 30, MembershipRank = "Chuẩn" },
				new Customer { CustomerId = 7, CustomerName = "Bùi Thị Lan", PhoneNumber = "0912233445", Address = "Quận 10, TP. HCM", RewardPoints = 210, MembershipRank = "Vàng" },
				new Customer { CustomerId = 8, CustomerName = "Hồ Quang Huy", PhoneNumber = "0938776655", Address = "TP. Thủ Đức, TP. HCM", RewardPoints = 95, MembershipRank = "Bạc" },
				new Customer { CustomerId = 9, CustomerName = "Ngô Thanh Trúc", PhoneNumber = "0977112233", Address = "Quận 5, TP. HCM", RewardPoints = 600, MembershipRank = "Bạch Kim" },
				new Customer { CustomerId = 10, CustomerName = "Đỗ Văn Tài", PhoneNumber = "0968554433", Address = "Quận Tân Bình, TP. HCM", RewardPoints = 15, MembershipRank = "Chuẩn" },
				new Customer { CustomerId = 11, CustomerName = "Trịnh Thị Mai", PhoneNumber = "0934112233", Address = "Quận 6, TP. HCM", RewardPoints = 180, MembershipRank = "Vàng" },
				new Customer { CustomerId = 12, CustomerName = "Lý Hoàng Long", PhoneNumber = "0945223366", Address = "Quận 8, TP. HCM", RewardPoints = 65, MembershipRank = "Bạc" },
				new Customer { CustomerId = 13, CustomerName = "Phan Thị Kim Ngân", PhoneNumber = "0956334477", Address = "Quận 12, TP. HCM", RewardPoints = 0, MembershipRank = "Chuẩn" },
				new Customer { CustomerId = 14, CustomerName = "Cao Văn Phúc", PhoneNumber = "0907665544", Address = "Huyện Bình Chánh, TP. HCM", RewardPoints = 320, MembershipRank = "Vàng" },
				new Customer { CustomerId = 15, CustomerName = "Mai Thị Thu Hà", PhoneNumber = "0919887766", Address = "Huyện Nhà Bè, TP. HCM", RewardPoints = 110, MembershipRank = "Bạc" }
			);
		}

		private static void SeedOrders(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<Order>().HasData(
				new Order { OrderId = 1, OrderCode = "HD0001", CustomerId = 1, UserId = 2, OrderDate = new DateTime(2026, 11, 1, 9, 15, 0), TotalAmount = 56000m, PaymentMethod = "Tiền mặt", Status = "Hoàn thành" },
				new Order { OrderId = 2, OrderCode = "HD0002", CustomerId = 2, UserId = 3, OrderDate = new DateTime(2026, 11, 2, 10, 5, 0), TotalAmount = 31500m, PaymentMethod = "Chuyển khoản", Status = "Hoàn thành" },
				new Order { OrderId = 3, OrderCode = "HD0003", CustomerId = 3, UserId = 4, OrderDate = new DateTime(2026, 11, 3, 14, 20, 0), TotalAmount = 32000m, PaymentMethod = "Tiền mặt", Status = "Hoàn thành" },
				new Order { OrderId = 4, OrderCode = "HD0004", CustomerId = 4, UserId = 5, OrderDate = new DateTime(2026, 11, 4, 8, 45, 0), TotalAmount = 22500m, PaymentMethod = "Thẻ ngân hàng", Status = "Hoàn thành" },
				new Order { OrderId = 5, OrderCode = "HD0005", CustomerId = 5, UserId = 7, OrderDate = new DateTime(2026, 11, 5, 16, 30, 0), TotalAmount = 60000m, PaymentMethod = "Tiền mặt", Status = "Hoàn thành" },
				new Order { OrderId = 6, OrderCode = "HD0006", CustomerId = 6, UserId = 8, OrderDate = new DateTime(2026, 11, 6, 11, 10, 0), TotalAmount = 190000m, PaymentMethod = "Chuyển khoản", Status = "Hoàn thành" },
				new Order { OrderId = 7, OrderCode = "HD0007", CustomerId = 7, UserId = 9, OrderDate = new DateTime(2026, 11, 7, 9, 50, 0), TotalAmount = 60000m, PaymentMethod = "Tiền mặt", Status = "Hoàn thành" },
				new Order { OrderId = 8, OrderCode = "HD0008", CustomerId = 8, UserId = 10, OrderDate = new DateTime(2026, 11, 8, 15, 25, 0), TotalAmount = 24000m, PaymentMethod = "Thẻ ngân hàng", Status = "Hoàn thành" },
				new Order { OrderId = 9, OrderCode = "HD0009", CustomerId = 9, UserId = 11, OrderDate = new DateTime(2026, 11, 9, 10, 40, 0), TotalAmount = 50000m, PaymentMethod = "Tiền mặt", Status = "Hoàn thành" },
				new Order { OrderId = 10, OrderCode = "HD0010", CustomerId = 10, UserId = 12, OrderDate = new DateTime(2026, 11, 10, 13, 15, 0), TotalAmount = 21000m, PaymentMethod = "Chuyển khoản", Status = "Hoàn thành" },
				new Order { OrderId = 11, OrderCode = "HD0011", CustomerId = 11, UserId = 14, OrderDate = new DateTime(2026, 11, 11, 17, 5, 0), TotalAmount = 45000m, PaymentMethod = "Tiền mặt", Status = "Hoàn thành" },
				new Order { OrderId = 12, OrderCode = "HD0012", CustomerId = 12, UserId = 15, OrderDate = new DateTime(2026, 11, 12, 8, 30, 0), TotalAmount = 130000m, PaymentMethod = "Thẻ ngân hàng", Status = "Hoàn thành" },
				new Order { OrderId = 13, OrderCode = "HD0013", CustomerId = 13, UserId = 2, OrderDate = new DateTime(2026, 11, 13, 12, 45, 0), TotalAmount = 62000m, PaymentMethod = "Tiền mặt", Status = "Đang xử lý" },
				new Order { OrderId = 14, OrderCode = "HD0014", CustomerId = 14, UserId = 3, OrderDate = new DateTime(2026, 11, 14, 18, 20, 0), TotalAmount = 116000m, PaymentMethod = "Chuyển khoản", Status = "Hoàn thành" },
				new Order { OrderId = 15, OrderCode = "HD0015", CustomerId = 15, UserId = 4, OrderDate = new DateTime(2026, 11, 15, 9, 5, 0), TotalAmount = 145000m, PaymentMethod = "Tiền mặt", Status = "Đã hủy" }
			);
		}

		private static void SeedOrderDetails(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<OrderDetail>().HasData(
				new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 2, UnitPrice = 28000m },
				new OrderDetail { OrderDetailId = 2, OrderId = 2, ProductId = 3, Quantity = 3, UnitPrice = 10500m },
				new OrderDetail { OrderDetailId = 3, OrderId = 3, ProductId = 5, Quantity = 1, UnitPrice = 32000m },
				new OrderDetail { OrderDetailId = 4, OrderId = 4, ProductId = 7, Quantity = 5, UnitPrice = 4500m },
				new OrderDetail { OrderDetailId = 5, OrderId = 5, ProductId = 9, Quantity = 2, UnitPrice = 30000m },
				new OrderDetail { OrderDetailId = 6, OrderId = 6, ProductId = 11, Quantity = 1, UnitPrice = 190000m },
				new OrderDetail { OrderDetailId = 7, OrderId = 7, ProductId = 2, Quantity = 4, UnitPrice = 15000m },
				new OrderDetail { OrderDetailId = 8, OrderId = 8, ProductId = 4, Quantity = 2, UnitPrice = 12000m },
				new OrderDetail { OrderDetailId = 9, OrderId = 9, ProductId = 6, Quantity = 2, UnitPrice = 25000m },
				new OrderDetail { OrderDetailId = 10, OrderId = 10, ProductId = 8, Quantity = 3, UnitPrice = 7000m },
				new OrderDetail { OrderDetailId = 11, OrderId = 11, ProductId = 10, Quantity = 1, UnitPrice = 45000m },
				new OrderDetail { OrderDetailId = 12, OrderId = 12, ProductId = 12, Quantity = 2, UnitPrice = 65000m },
				new OrderDetail { OrderDetailId = 13, OrderId = 13, ProductId = 13, Quantity = 1, UnitPrice = 62000m },
				new OrderDetail { OrderDetailId = 14, OrderId = 14, ProductId = 14, Quantity = 2, UnitPrice = 58000m },
				new OrderDetail { OrderDetailId = 15, OrderId = 15, ProductId = 15, Quantity = 1, UnitPrice = 145000m }
			);
		}
	}
}
