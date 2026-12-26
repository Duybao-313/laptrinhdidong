using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Windows.Forms;
using MiniSupermarket.WinForms.Models;

namespace MiniSupermarket.WinForms
{
	public partial class FormUserManagement : Form
	{
		private int _selectedUserId = 0;

		public FormUserManagement()
		{
			InitializeComponent();
			cboRole.SelectedIndex = 1;
		}

		private async void FormUserManagement_Load(object sender, EventArgs e)
		{
			await LoadUsersAsync();
		}

		private async Task LoadUsersAsync()
		{
			try
			{
				var users = await ApiClientService.Client.GetFromJsonAsync<List<UserDto>>("users");
				dgvUsers.DataSource = users;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi lấy danh sách tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0 && dgvUsers.Rows[e.RowIndex].DataBoundItem is UserDto user)
			{
				_selectedUserId = user.UserId;
				txtUsername.Text = user.Username;
				txtFullName.Text = user.FullName;
				txtPassword.Clear();
				cboRole.SelectedItem = user.Role;
				lblSelectedUser.Text = $"Đang chọn: {user.Username} ({user.FullName})";
			}
		}

		private async void btnAddUser_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text) || string.IsNullOrWhiteSpace(txtFullName.Text))
			{
				MessageBox.Show("Tên đăng nhập, mật khẩu và họ tên không được trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			var newUser = new
			{
				Username = txtUsername.Text.Trim(),
				Password = txtPassword.Text.Trim(),
				FullName = txtFullName.Text.Trim(),
				Role = cboRole.SelectedItem?.ToString() ?? "Cashier"
			};

			try
			{
				var response = await ApiClientService.Client.PostAsJsonAsync("users", newUser);
				if (response.IsSuccessStatusCode)
				{
					MessageBox.Show("Tạo tài khoản mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
					await LoadUsersAsync();
					ClearInputs();
				}
				else
				{
					string message = await ReadErrorMessageAsync(response, "Tạo tài khoản thất bại!");
					MessageBox.Show(message, "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private async void btnResetPassword_Click(object sender, EventArgs e)
		{
			if (_selectedUserId == 0)
			{
				MessageBox.Show("Vui lòng chọn tài khoản cần đặt lại mật khẩu trên danh sách!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			if (MessageBox.Show("Bạn có chắc muốn đặt lại mật khẩu tài khoản này về 123456?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
			{
				return;
			}

			try
			{
				var response = await ApiClientService.Client.PostAsync($"users/{_selectedUserId}/reset-password", null);
				if (response.IsSuccessStatusCode)
				{
					var result = await response.Content.ReadFromJsonAsync<ApiMessageDto>();
					MessageBox.Show(string.IsNullOrWhiteSpace(result?.Message) ? "Đặt lại mật khẩu thành công!" : result.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
				else
				{
					string message = await ReadErrorMessageAsync(response, "Đặt lại mật khẩu thất bại!");
					MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private async void btnToggleLock_Click(object sender, EventArgs e)
		{
			if (_selectedUserId == 0)
			{
				MessageBox.Show("Vui lòng chọn tài khoản cần khóa / mở khóa trên danh sách!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			if (MessageBox.Show("Bạn có chắc muốn thay đổi trạng thái khóa / mở khóa của tài khoản này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
			{
				return;
			}

			try
			{
				var response = await ApiClientService.Client.PutAsync($"users/{_selectedUserId}/toggle-lock", null);
				if (response.IsSuccessStatusCode)
				{
					var result = await response.Content.ReadFromJsonAsync<ApiMessageDto>();
					MessageBox.Show(string.IsNullOrWhiteSpace(result?.Message) ? "Đã cập nhật trạng thái tài khoản!" : result.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
					await LoadUsersAsync();
				}
				else
				{
					string message = await ReadErrorMessageAsync(response, "Không thể thay đổi trạng thái tài khoản!");
					MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private async void btnLoadUsers_Click(object sender, EventArgs e)
		{
			await LoadUsersAsync();
		}

		private void ClearInputs()
		{
			_selectedUserId = 0;
			txtUsername.Clear();
			txtFullName.Clear();
			txtPassword.Clear();
			cboRole.SelectedIndex = 1;
			lblSelectedUser.Text = "Chưa chọn tài khoản";
		}

		private static async Task<string> ReadErrorMessageAsync(HttpResponseMessage response, string fallback)
		{
			try
			{
				var error = await response.Content.ReadFromJsonAsync<ApiMessageDto>();
				if (!string.IsNullOrWhiteSpace(error?.Message))
				{
					return error.Message;
				}
			}
			catch (Exception)
			{
				// Dùng thông báo mặc định
			}

			return fallback;
		}
	}
}
