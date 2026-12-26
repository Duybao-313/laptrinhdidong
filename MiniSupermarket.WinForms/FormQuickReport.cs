using System;
using System.Net;
using System.Net.Http.Json;
using System.Windows.Forms;
using MiniSupermarket.WinForms.Models;

namespace MiniSupermarket.WinForms
{
	public partial class FormQuickReport : Form
	{
		public FormQuickReport()
		{
			InitializeComponent();
		}

		private void FormQuickReport_Load(object sender, EventArgs e)
		{
			dtpReportDate.Value = DateTime.Today;
			RunReportAsync();
		}

		private void btnRunReport_Click(object sender, EventArgs e)
		{
			RunReportAsync();
		}

		private async void RunReportAsync()
		{
			btnRunReport.Enabled = false;
			try
			{
				string date = dtpReportDate.Value.ToString("yyyy-MM-dd");
				var report = await ApiClientService.Client.GetFromJsonAsync<QuickReportDto>($"orders/report?date={date}");
				if (report == null)
				{
					lblTotalOrders.Text = "0";
					lblTotalRevenue.Text = "0 đ";
					lblBestSeller.Text = "Chưa có dữ liệu";
					return;
				}

				lblTotalOrders.Text = report.TotalOrders.ToString("N0");
				lblTotalRevenue.Text = $"{report.TotalRevenue:N0} đ";
				lblBestSeller.Text = report.BestSellerQuantity > 0 && !string.IsNullOrWhiteSpace(report.BestSellerName)
					? $"{report.BestSellerName} ({report.BestSellerQuantity:N0} SP)"
					: "Chưa có dữ liệu";
			}
			catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Forbidden || ex.StatusCode == HttpStatusCode.Unauthorized)
			{
				lblTotalOrders.Text = "—";
				lblTotalRevenue.Text = "—";
				lblBestSeller.Text = "—";
				MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			finally
			{
				btnRunReport.Enabled = true;
			}
		}
	}
}
