using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models
{
	// Lớp biểu diễn hóa đơn bán hàng tại quầy POS
	[Table("Orders")]
	public class Order
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int OrderId { get; set; }

		[Required(ErrorMessage = "Mã hóa đơn không được để trống")]
		[StringLength(20)]
		public string OrderCode { get; set; } = string.Empty;

		// Khóa ngoại liên kết tới khách hàng mua hàng
		public int CustomerId { get; set; }

		[ForeignKey("CustomerId")]
		[JsonIgnore]
		public virtual Customer? Customer { get; set; }

		// Khóa ngoại liên kết tới nhân viên thu ngân lập hóa đơn
		public int UserId { get; set; }

		[ForeignKey("UserId")]
		[JsonIgnore]
		public virtual User? User { get; set; }

		public DateTime OrderDate { get; set; }

		[Column(TypeName = "decimal(18,2)")]
		public decimal TotalAmount { get; set; }

		[StringLength(30)]
		public string PaymentMethod { get; set; } = "Tiền mặt";

		[StringLength(30)]
		public string Status { get; set; } = "Hoàn thành";

		// Quan hệ 1 - N: Một hóa đơn gồm nhiều dòng chi tiết
		[JsonIgnore]
		public virtual ICollection<OrderDetail>? OrderDetails { get; set; }
	}
}
