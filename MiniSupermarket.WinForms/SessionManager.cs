using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
	// Lớp tĩnh lưu trữ phiên làm việc (Token & Vai trò) dùng chung cho toàn bộ các Form
	public static class SessionManager
	{
		// Lưu trữ JWT Token nhận từ Server sau khi đăng nhập thành công
		public static string JwtToken { get; set; } = string.Empty;

		// Lưu trữ tên đăng nhập của nhân viên đang làm việc
		public static string CurrentUsername { get; set; } = string.Empty;

		// Lưu trữ họ tên nhân viên đang làm việc
		public static string CurrentFullName { get; set; } = string.Empty;

		// Lưu trữ vai trò người dùng (Admin / Cashier / Warehouse) để phân quyền giao diện
		public static string CurrentRole { get; set; } = string.Empty;

		// Địa chỉ gốc của Web API Backend (dùng chung cho mọi Form)
		public const string ApiBaseAddress = "https://localhost:7102/api/";
	}

	// Lớp dịch vụ hỗ trợ gọi API đăng nhập và gọi dữ liệu có gắn kèm Bearer Token
	public static class ApiClientService
	{
		private static readonly HttpClient _client = new HttpClient
		{
			BaseAddress = new Uri(SessionManager.ApiBaseAddress)
		};

		// HttpClient dùng chung đã được gắn Bearer Token sau khi đăng nhập
		public static HttpClient Client => _client;

		// Thông báo lỗi gần nhất khi đăng nhập thất bại (ví dụ tài khoản bị khóa)
		public static string LastLoginError { get; private set; } = string.Empty;

		// Hàm gọi API đăng nhập lấy Token
		public static async Task<bool> LoginAsync(string username, string password)
		{
			LastLoginError = string.Empty;
			var loginObj = new { Username = username, Password = password };
			var response = await _client.PostAsJsonAsync("auth/login", loginObj);

			if (response.IsSuccessStatusCode)
			{
				var jsonString = await response.Content.ReadAsStringAsync();
				using var doc = JsonDocument.Parse(jsonString);
				var root = doc.RootElement;

				SessionManager.JwtToken = GetJsonString(root, "token");
				SessionManager.CurrentRole = GetJsonString(root, "role");
				SessionManager.CurrentUsername = GetJsonString(root, "username");
				SessionManager.CurrentFullName = GetJsonString(root, "fullName");

				if (string.IsNullOrEmpty(SessionManager.CurrentUsername))
				{
					SessionManager.CurrentUsername = username;
				}

				// Gắn Token vào HttpClient dùng chung để các Form con gọi API được bảo vệ
				_client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
				return true;
			}

			try
			{
				var errorBody = await response.Content.ReadAsStringAsync();
				using var errorDoc = JsonDocument.Parse(errorBody);
				LastLoginError = GetJsonString(errorDoc.RootElement, "message");
			}
			catch (Exception)
			{
				LastLoginError = string.Empty;
			}

			return false;
		}

		// Xóa sạch phiên làm việc hiện tại khi đăng xuất
		public static void ClearSession()
		{
			SessionManager.JwtToken = string.Empty;
			SessionManager.CurrentUsername = string.Empty;
			SessionManager.CurrentFullName = string.Empty;
			SessionManager.CurrentRole = string.Empty;
			LastLoginError = string.Empty;
			_client.DefaultRequestHeaders.Authorization = null;
		}

		private static string GetJsonString(JsonElement element, string propertyName)
		{
			if (element.TryGetProperty(propertyName, out var value) && value.ValueKind == JsonValueKind.String)
			{
				return value.GetString() ?? string.Empty;
			}

			return string.Empty;
		}

		// Tạo HttpClient đã đính kèm Bearer Token để gọi các API được bảo vệ bằng [Authorize]
		public static HttpClient CreateAuthenticatedClient()
		{
			var client = new HttpClient
			{
				BaseAddress = new Uri(SessionManager.ApiBaseAddress)
			};

			if (!string.IsNullOrEmpty(SessionManager.JwtToken))
			{
				client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
			}

			return client;
		}

		// Hàm gọi API lấy dữ liệu có gắn kèm Bearer Token bảo mật
		public static async Task<string> GetDataWithTokenAsync(string endpoint)
		{
			using var client = CreateAuthenticatedClient();
			var response = await client.GetAsync(endpoint);

			if (response.IsSuccessStatusCode)
			{
				return await response.Content.ReadAsStringAsync();
			}
			else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
			{
				throw new Exception("Phiên làm việc hết hạn hoặc chưa đăng nhập!");
			}
			else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
			{
				throw new Exception("Bạn không có quyền truy cập chức năng này!");
			}

			throw new Exception("Lỗi khi gọi dữ liệu từ Server.");
		}
	}
}
