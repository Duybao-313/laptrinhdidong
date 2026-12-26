using System.Security.Cryptography;
using System.Text;

namespace MiniSupermarket.API.Helpers
{
	// Hàm băm mật khẩu dùng chung cho đăng nhập và quản trị tài khoản
	public static class PasswordHelper
	{
		public static string HashPassword(string password)
		{
			byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
			return Convert.ToHexString(bytes).ToLowerInvariant();
		}
	}
}
