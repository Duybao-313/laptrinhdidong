namespace MiniSupermarket.WinForms.Models
{
	// DTO hứng dữ liệu sản phẩm trả về từ API (kèm tên nhóm hàng để hiển thị trên lưới)
	public class ProductDto
	{
		public int ProductId { get; set; }

		public string Barcode { get; set; } = string.Empty;

		public string ProductName { get; set; } = string.Empty;

		public decimal Price { get; set; }

		public int StockQuantity { get; set; }

		public int CategoryId { get; set; }

		public string CategoryName { get; set; } = string.Empty;
	}

	// DTO hứng dữ liệu tài khoản nhân viên trả về từ API
	public class UserDto
	{
		public int UserId { get; set; }

		public string Username { get; set; } = string.Empty;

		public string FullName { get; set; } = string.Empty;

		public string Role { get; set; } = string.Empty;

		public bool IsActive { get; set; }

		public string StatusText => IsActive ? "Đang hoạt động" : "Đã khóa";
	}

	// DTO hứng thông báo phản hồi từ API (message / orderCode)
	public class ApiMessageDto
	{
		public string Message { get; set; } = string.Empty;

		public string OrderCode { get; set; } = string.Empty;

		public decimal TotalAmount { get; set; }

		public int RewardPoints { get; set; }
	}

	// DTO hứng dữ liệu báo cáo doanh thu nhanh theo ngày
	public class QuickReportDto
	{
		public string Date { get; set; } = string.Empty;

		public int TotalOrders { get; set; }

		public decimal TotalRevenue { get; set; }

		public string BestSellerName { get; set; } = string.Empty;

		public int BestSellerQuantity { get; set; }

		public decimal BestSellerRevenue { get; set; }
	}
}
