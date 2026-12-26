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
		private bool _categoryFilterLoaded = false;
		private bool _productLookupLoaded = false;

		public FormPOS()
		{
			InitializeComponent();
		}

		private async void FormPOS_Load(object sender, EventArgs e)
		{
			UpdateCartDisplay();
			await LoadCategoryFilterAsync();
			txtBarcode.Focus();
		}

		private async Task LoadCategoryFilterAsync()
		{
			try
			{
				var categories = await ApiClientService.Client.GetFromJsonAsync<List<CategoryDto>>("categories") ?? new List<CategoryDto>();

				var filterList = new List<CategoryDto>
				{
					new CategoryDto { CategoryId = 0, CategoryName = "Tất cả loại hàng" }
				};
				filterList.AddRange(categories);

				_categoryFilterLoaded = false;
				cboCategoryFilter.DisplayMember = "CategoryName";
				cboCategoryFilter.ValueMember = "CategoryId";
				cboCategoryFilter.DataSource = filterList;
				cboCategoryFilter.SelectedIndex = 0;
				_categoryFilterLoaded = true;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi nạp loại hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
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
					MessageBox.Show("Không tìm thấy sản phẩm có mã vạch này! Hãy dùng ô Tên sản phẩm hoặc Loại hàng để tra cứu.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				AddProductToCart(product);
			}
			catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
			{
				MessageBox.Show("Không tìm thấy sản phẩm có mã vạch này! Hãy dùng ô Tên sản phẩm hoặc Loại hàng để tra cứu.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

		// Thêm một sản phẩm (từ quét mã vạch hoặc từ danh sách tra cứu) vào giỏ hàng
		private bool AddProductToCart(ProductDto product)
		{
			if (product.StockQuantity <= 0)
			{
				MessageBox.Show($"Sản phẩm '{product.ProductName}' đã hết hàng trong kho!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return false;
			}

			var existingItem = _cart.FirstOrDefault(c => c.ProductId == product.ProductId);
			if (existingItem != null)
			{
				if (existingItem.Quantity + 1 > product.StockQuantity)
				{
					MessageBox.Show($"Số lượng tồn kho của '{product.ProductName}' chỉ còn {product.StockQuantity}!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return false;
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
			return true;
		}

		// Tra cứu sản phẩm theo tên hoặc lọc theo loại hàng khi mã vạch bị mất
		private async void txtSearchProductName_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter)
			{
				e.SuppressKeyPress = true;
				await SearchProductsAsync();
			}
		}

		private async void cboCategoryFilter_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!_categoryFilterLoaded)
			{
				return;
			}

			await SearchProductsAsync();
		}

		private async void btnSearchProduct_Click(object sender, EventArgs e)
		{
			await SearchProductsAsync();
		}

		private async Task SearchProductsAsync()
		{
			try
			{
				string keyword = txtSearchProductName.Text.Trim();
				var queryParts = new List<string>();

				if (!string.IsNullOrWhiteSpace(keyword))
				{
					queryParts.Add("keyword=" + Uri.EscapeDataString(keyword));
				}

				if (cboCategoryFilter.SelectedValue is int categoryId && categoryId > 0)
				{
					queryParts.Add("categoryId=" + categoryId);
				}

				string endpoint = queryParts.Count > 0
					? "products/search?" + string.Join("&", queryParts)
					: "products";

				var products = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>(endpoint) ?? new List<ProductDto>();

				dgvProductLookup.DataSource = null;
				dgvProductLookup.DataSource = products;
				_productLookupLoaded = true;

				lblLookupHint.Text = products.Count == 0
					? "Không tìm thấy sản phẩm phù hợp. Hãy thử tên khác hoặc chọn 'Tất cả loại hàng'."
					: $"Tìm thấy {products.Count} sản phẩm — nhấn đúp vào sản phẩm hoặc bấm THÊM VÀO GIỎ để thêm nhanh khi mã vạch bị mất.";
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

		private void dgvProductLookup_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				AddProductFromLookupRow(e.RowIndex);
			}
		}

		private void btnAddToCart_Click(object sender, EventArgs e)
		{
			if (dgvProductLookup.CurrentRow == null)
			{
				MessageBox.Show("Vui lòng chọn sản phẩm trong danh sách tra cứu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			AddProductFromLookupRow(dgvProductLookup.CurrentRow.Index);
		}

		private void AddProductFromLookupRow(int rowIndex)
		{
			if (rowIndex < 0 || rowIndex >= dgvProductLookup.Rows.Count)
			{
				return;
			}

			if (dgvProductLookup.Rows[rowIndex].DataBoundItem is ProductDto product)
			{
				AddProductToCart(product);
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

					// Làm mới danh sách tra cứu để cập nhật tồn kho sau khi bán
					if (_productLookupLoaded)
					{
						await SearchProductsAsync();
					}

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
