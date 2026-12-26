using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models
{
	// Lớp biểu diễn chi tiết từng mặt hàng trong hóa đơn
	[Table("OrderDetails")]
	public class OrderDetail
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int OrderDetailId { get; set; }

		public int OrderId { get; set; }

		[ForeignKey("OrderId")]
		[JsonIgnore]
		public virtual Order? Order { get; set; }

		public int ProductId { get; set; }

		[ForeignKey("ProductId")]
		[JsonIgnore]
		public virtual Product? Product { get; set; }

		[Range(1, 10000, ErrorMessage = "Số lượng mua phải từ 1 đến 10000")]
		public int Quantity { get; set; }

		// Đơn giá tại thời điểm bán
		[Column(TypeName = "decimal(18,2)")]
		public decimal UnitPrice { get; set; }
	}
}
