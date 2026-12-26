using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Windows.Forms;
using MiniSupermarket.WinForms.Models;

namespace MiniSupermarket.WinForms
{
	public partial class FormPOS : Form
	{
		private readonly List<CartItemDto> _cart = new();

		public FormPOS()
		{
			InitializeComponent();
		}

		private void FormPOS_Load(object sender, EventArgs e)
		{
			UpdateCartDisplay();
			txtBarcode.Focus();
		}

		private async void txtBarcode_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(txtBarcode.Text))
			{
				e.SuppressKeyPress = true;
				string barcode = txtBarcode.Text.Trim();
				txtBarcode.Clear();
				await AddProductToCartByBarcodeAsync(barcode);
			}
		}

		private async Task AddProductToCartByBarcodeAsync(string barcode)
		{
			try
			{
				// Gọi API tra cứu sản phẩm theo Barcode
				var product = await ApiClientService.Client.GetFromJsonAsync<ProductDto>($"products/barcode/{Uri.EscapeDataString(barcode)}");
				if (product == null)
				{
					MessageBox.Show("Không tìm thấy sản phẩm có mã vạch này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				if (product.StockQuantity <= 0)
				{
					MessageBox.Show($"Sản phẩm '{product.ProductName}' đã hết hàng trong kho!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				var existingItem = _cart.FirstOrDefault(c => c.ProductId == product.ProductId);
				if (existingItem != null)
				{
					if (existingItem.Quantity + 1 > product.StockQuantity)
					{
						MessageBox.Show($"Số lượng tồn kho của '{product.ProductName}' chỉ còn {product.StockQuantity}!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
						return;
					}

					existingItem.Quantity++;
				}
				else
				{
					_cart.Add(new CartItemDto
					{
						ProductId = product.ProductId,
						ProductName = product.ProductName,
						UnitPrice = product.Price,
						Quantity = 1
					});
				}

				UpdateCartDisplay();
			}
			catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
			{
				MessageBox.Show("Không tìm thấy sản phẩm có mã vạch này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
			catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized || ex.StatusCode == HttpStatusCode.Forbidden)
			{
				MessageBox.Show("Phiên đăng nhập hết hạn hoặc không đủ quyền truy cập!", "Lỗi quyền truy cập", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void UpdateCartDisplay()
		{
			dgvCart.DataSource = null;
			dgvCart.DataSource = _cart;
			decimal total = _cart.Sum(x => x.TotalPrice);
			lblTotalAmount.Text = $"{total:N0} đ";
			CalculateChange();
		}

		private void txtCashReceived_TextChanged(object sender, EventArgs e)
		{
			CalculateChange();
		}

		private void CalculateChange()
		{
			decimal total = _cart.Sum(x => x.TotalPrice);
			if (decimal.TryParse(txtCashReceived.Text.Trim(), out decimal cashReceived))
			{
				decimal change = cashReceived - total;
				lblChange.Text = change >= 0 ? $"{change:N0} đ" : "Chưa đủ tiền!";
				lblChange.ForeColor = change >= 0 ? Color.Black : Color.Red;
			}
			else
			{
				lblChange.Text = "0 đ";
				lblChange.ForeColor = Color.Black;
			}
		}

		private void txtCustomerPhone_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter)
			{
				e.SuppressKeyPress = true;
				LookupCustomerAsync();
			}
		}

		private void txtCustomerPhone_Leave(object sender, EventArgs e)
		{
			LookupCustomerAsync();
		}

		private async void LookupCustomerAsync()
		{
			string phone = txtCustomerPhone.Text.Trim();
			if (string.IsNullOrEmpty(phone))
			{
				lblCustomerName.Text = "Khách vãng lai";
				lblCustomerName.ForeColor = Color.FromArgb(41, 100, 180);
				return;
			}

			try
			{
				var customer = await ApiClientService.Client.GetFromJsonAsync<CustomerDto>($"customers/phone/{Uri.EscapeDataString(phone)}");
				if (customer != null)
				{
					lblCustomerName.Text = $"{customer.CustomerName} - Hạng: {customer.MembershipRank} ({customer.RewardPoints} điểm)";
					lblCustomerName.ForeColor = Color.FromArgb(22, 101, 52);
				}
			}
			catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
			{
				lblCustomerName.Text = "Không tìm thấy khách hàng - Khách vãng lai";
				lblCustomerName.ForeColor = Color.FromArgb(185, 28, 28);
			}
			catch (Exception)
			{
				lblCustomerName.Text = "Không thể tra cứu khách hàng";
				lblCustomerName.ForeColor = Color.FromArgb(185, 28, 28);
			}
		}

		private void FormPOS_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.F9)
			{
				e.SuppressKeyPress = true;
				CheckoutAsync();
			}
		}

		private void btnCheckout_Click(object sender, EventArgs e)
		{
			CheckoutAsync();
		}

		private async void CheckoutAsync()
		{
			if (_cart.Count == 0)
			{
				MessageBox.Show("Giỏ hàng đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			var orderRequest = new
			{
				CashierUsername = SessionManager.CurrentUsername,
				CustomerPhone = txtCustomerPhone.Text.Trim(),
				Items = _cart.Select(i => new { i.ProductId, i.Quantity, i.UnitPrice }).ToList()
			};

			btnCheckout.Enabled = false;
			try
			{
				var response = await ApiClientService.Client.PostAsJsonAsync("orders/checkout", orderRequest);
				if (response.IsSuccessStatusCode)
				{
					var result = await response.Content.ReadFromJsonAsync<ApiMessageDto>();
					string orderCode = string.IsNullOrWhiteSpace(result?.OrderCode) ? string.Empty : $" ({result.OrderCode})";
					MessageBox.Show($"Thanh toán thành công và đã in hóa đơn{orderCode}!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

					_cart.Clear();
					UpdateCartDisplay();
					txtCashReceived.Clear();
					txtCustomerPhone.Clear();
					lblCustomerName.Text = "Khách vãng lai";
					lblCustomerName.ForeColor = Color.FromArgb(41, 100, 180);
					txtBarcode.Focus();
				}
				else
				{
					string errorMessage = await ReadErrorMessageAsync(response, "Thanh toán thất bại từ máy chủ!");
					MessageBox.Show(errorMessage, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			finally
			{
				btnCheckout.Enabled = true;
			}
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
				// Bỏ qua và dùng thông báo mặc định
			}

			return fallback;
		}

		private void btnClearCart_Click(object sender, EventArgs e)
		{
			if (_cart.Count == 0)
			{
				return;
			}

			var confirm = MessageBox.Show("Bạn có chắc chắn muốn hủy toàn bộ giỏ hàng hiện tại?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (confirm == DialogResult.Yes)
			{
				_cart.Clear();
				txtCashReceived.Clear();
				UpdateCartDisplay();
				txtBarcode.Focus();
			}
		}
	}

	public class CartItemDto
	{
		public int ProductId { get; set; }

		public string ProductName { get; set; } = string.Empty;

		public decimal UnitPrice { get; set; }

		public int Quantity { get; set; }

		public decimal TotalPrice => UnitPrice * Quantity;
	}
}
