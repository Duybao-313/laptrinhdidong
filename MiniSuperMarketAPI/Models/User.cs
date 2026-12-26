using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models
{
	// Lớp biểu diễn tài khoản nhân viên (Admin / Cashier) dùng để đăng nhập hệ thống
	[Table("Users")]
	public class User
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int UserId { get; set; }

		[Required(ErrorMessage = "Tên đăng nhập không được để trống")]
		[StringLength(50)]
		public string Username { get; set; } = string.Empty;

		// Mật khẩu được lưu dưới dạng mã băm SHA-256, không lưu văn bản thuần
		[Required]
		[StringLength(256)]
		public string PasswordHash { get; set; } = string.Empty;

		[Required(ErrorMessage = "Họ và tên nhân viên không được để trống")]
		[StringLength(100)]
		public string FullName { get; set; } = string.Empty;

		[Required]
		[StringLength(20)]
		public string Role { get; set; } = "Cashier";

		public bool IsActive { get; set; } = true;

		// Quan hệ 1 - N: Một nhân viên lập nhiều hóa đơn
		[JsonIgnore]
		public virtual ICollection<Order>? Orders { get; set; }
	}
}
