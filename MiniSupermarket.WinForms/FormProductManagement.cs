using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Windows.Forms;
using MiniSupermarket.WinForms.Models;

namespace MiniSupermarket.WinForms
{
	public partial class FormProductManagement : Form
	{
		private bool _categoriesLoaded = false;

		public FormProductManagement()
		{
			InitializeComponent();
		}

		private async void FormProductManagement_Load(object sender, EventArgs e)
		{
			await LoadCategoriesAsync();
			_categoriesLoaded = true;
			await LoadProductsAsync();
		}

		private async Task LoadCategoriesAsync()
		{
			try
			{
				var categories = await ApiClientService.Client.GetFromJsonAsync<List<CategoryDto>>("categories") ?? new List<CategoryDto>();

				// ComboBox lọc: thêm lựa chọn "Tất cả nhóm hàng" ở đầu danh sách
				var filterList = new List<CategoryDto>
				{
					new CategoryDto { CategoryId = 0, CategoryName = "Tất cả nhóm hàng" }
				};
				filterList.AddRange(categories);

				cboFilterCategory.DisplayMember = "CategoryName";
				cboFilterCategory.ValueMember = "CategoryId";
				cboFilterCategory.DataSource = filterList;

				// ComboBox chi tiết: chỉ gồm các nhóm hàng thật trong CSDL
				cboCategory.DisplayMember = "CategoryName";
				cboCategory.ValueMember = "CategoryId";
				cboCategory.DataSource = categories.ToList();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi nạp danh mục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private async Task LoadProductsAsync()
		{
			try
			{
				string keyword = txtSearchBarcode.Text.Trim();
				var queryParts = new List<string>();

				if (!string.IsNullOrWhiteSpace(keyword))
				{
					queryParts.Add("keyword=" + Uri.EscapeDataString(keyword));
				}

				if (cboFilterCategory.SelectedValue is int categoryId && categoryId > 0)
				{
					queryParts.Add("categoryId=" + categoryId);
				}

				string endpoint = queryParts.Count > 0
					? "products/search?" + string.Join("&", queryParts)
					: "products";

				var products = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>(endpoint);
				dgvProducts.DataSource = products;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi nạp sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private async void btnSearch_Click(object sender, EventArgs e)
		{
			await LoadProductsAsync();
		}

		private async void cboFilterCategory_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!_categoriesLoaded)
			{
				return;
			}

			await LoadProductsAsync();
		}

		private async void txtSearchBarcode_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter)
			{
				e.SuppressKeyPress = true;
				await LoadProductsAsync();
			}
		}

		private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0 && dgvProducts.Rows[e.RowIndex].DataBoundItem is ProductDto product)
			{
				txtId.Text = product.ProductId.ToString();
				txtBarcode.Text = product.Barcode;
				txtProductName.Text = product.ProductName;
				nudPrice.Value = Math.Min(Math.Max(product.Price, nudPrice.Minimum), nudPrice.Maximum);
				nudStock.Value = Math.Min(Math.Max(product.StockQuantity, nudStock.Minimum), nudStock.Maximum);

				if (cboCategory.Items.Count > 0)
				{
					cboCategory.SelectedValue = product.CategoryId;
				}
			}
		}

		private async void btnLoad_Click(object sender, EventArgs e)
		{
			await LoadProductsAsync();
		}

		private async void btnAdd_Click(object sender, EventArgs e)
		{
			if (!ValidateInputs(out int categoryId))
			{
				return;
			}

			var newProduct = new
			{
				Barcode = txtBarcode.Text.Trim(),
				ProductName = txtProductName.Text.Trim(),
				Price = nudPrice.Value,
				StockQuantity = (int)nudStock.Value,
				CategoryId = categoryId
			};

			try
			{
				var response = await ApiClientService.Client.PostAsJsonAsync("products", newProduct);
				if (response.IsSuccessStatusCode)
				{
					MessageBox.Show("Thêm mới sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
					await LoadProductsAsync();
					ClearInputs();
				}
				else
				{
					string message = await ReadErrorMessageAsync(response, "Thêm mới sản phẩm thất bại!");
					MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private async void btnUpdate_Click(object sender, EventArgs e)
		{
			if (!int.TryParse(txtId.Text, out int id))
			{
				MessageBox.Show("Vui lòng chọn sản phẩm cần sửa trên danh sách!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			if (!ValidateInputs(out int categoryId))
			{
				return;
			}

			var updateProduct = new
			{
				ProductId = id,
				Barcode = txtBarcode.Text.Trim(),
				ProductName = txtProductName.Text.Trim(),
				Price = nudPrice.Value,
				StockQuantity = (int)nudStock.Value,
				CategoryId = categoryId
			};

			try
			{
				var response = await ApiClientService.Client.PutAsJsonAsync($"products/{id}", updateProduct);
				if (response.IsSuccessStatusCode)
				{
					MessageBox.Show("Cập nhật sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
					await LoadProductsAsync();
				}
				else
				{
					string message = await ReadErrorMessageAsync(response, "Cập nhật sản phẩm thất bại!");
					MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private async void btnDelete_Click(object sender, EventArgs e)
		{
			if (!int.TryParse(txtId.Text, out int id))
			{
				MessageBox.Show("Vui lòng chọn sản phẩm cần xóa trên danh sách!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			if (MessageBox.Show($"Xác nhận xóa sản phẩm ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
			{
				return;
			}

			try
			{
				var response = await ApiClientService.Client.DeleteAsync($"products/{id}");
				if (response.IsSuccessStatusCode)
				{
					MessageBox.Show("Đã xóa sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
					await LoadProductsAsync();
					ClearInputs();
				}
				else
				{
					string message = await ReadErrorMessageAsync(response, "Xóa sản phẩm thất bại!");
					MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private bool ValidateInputs(out int categoryId)
		{
			categoryId = 0;

			if (string.IsNullOrWhiteSpace(txtBarcode.Text) || string.IsNullOrWhiteSpace(txtProductName.Text))
			{
				MessageBox.Show("Mã vạch và tên sản phẩm không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return false;
			}

			if (cboCategory.SelectedValue is not int selectedCategoryId)
			{
				MessageBox.Show("Vui lòng chọn nhóm hàng cho sản phẩm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return false;
			}

			categoryId = selectedCategoryId;
			return true;
		}

		private void ClearInputs()
		{
			txtId.Clear();
			txtBarcode.Clear();
			txtProductName.Clear();
			nudPrice.Value = 0;
			nudStock.Value = 0;

			if (cboCategory.Items.Count > 0)
			{
				cboCategory.SelectedIndex = 0;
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
				// Dùng thông báo mặc định
			}

			return fallback;
		}
	}
}
