using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models
{
	// Lớp biểu diễn thực thể Sản phẩm trong siêu thị mini
	[Table("Products")]
	public class Product
	{
		// Mã định danh sản phẩm (Khóa chính, tự động tăng)
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int ProductId { get; set; }

		[Required(ErrorMessage = "Mã vạch sản phẩm không được trống")]
		[StringLength(50)]
		public string Barcode { get; set; } = string.Empty;

		[Required(ErrorMessage = "Tên sản phẩm không được để trống")]
		[StringLength(150)]
		public string ProductName { get; set; } = string.Empty;

		// Giá bán
		[Column(TypeName = "decimal(18,2)")]
		public decimal Price { get; set; }

		// Số lượng tồn kho
		public int StockQuantity { get; set; }

		// Khóa ngoại liên kết tới bảng Categories
		public int CategoryId { get; set; }

		[ForeignKey("CategoryId")]
		[JsonIgnore]
		public virtual Category? Category { get; set; }

		// Quan hệ 1 - N: Một sản phẩm xuất hiện trong nhiều chi tiết hóa đơn
		[JsonIgnore]
		public virtual ICollection<OrderDetail>? OrderDetails { get; set; }
	}
}
