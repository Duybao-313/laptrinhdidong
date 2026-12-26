using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
	public partial class FormLogin : Form
	{
		public FormLogin()
		{
			InitializeComponent();
		}

		// Sự kiện khi người dùng bấm nút Đăng nhập
		private async void btnLogin_Click(object sender, EventArgs e)
		{
			string username = txtUser.Text.Trim();
			string password = txtPass.Text.Trim();

			// Kiểm tra ràng buộc cơ bản phía Client
			if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
			{
				MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			// Tạm khóa nút để tránh bấm nhiều lần trong lúc chờ Server phản hồi
			btnLogin.Enabled = false;
			try
			{
				// Gửi yêu cầu POST /api/auth/login, Token và Role được lưu vào SessionManager
				bool success = await ApiClientService.LoginAsync(username, password);

				if (success)
				{
					MessageBox.Show($"Đăng nhập thành công với quyền: {SessionManager.CurrentRole}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

					// Mở khung điều khiển trung tâm (FormMainShell) tự thích ứng theo vai trò
					var shell = new FormMainShell();
					this.Hide();
					shell.ShowDialog();
					this.Close(); // Đóng hẳn ứng dụng khi form chính tắt
				}
				else
				{
					string errorMessage = string.IsNullOrEmpty(ApiClientService.LastLoginError)
						? "Sai tài khoản hoặc mật khẩu!"
						: ApiClientService.LastLoginError;
					MessageBox.Show(errorMessage, "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
					txtPass.Clear();
					txtPass.Focus();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi kết nối đến Server: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			finally
			{
				btnLogin.Enabled = true;
			}
		}
	}
}
