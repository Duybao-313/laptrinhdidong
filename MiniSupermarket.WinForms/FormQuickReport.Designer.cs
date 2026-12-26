namespace MiniSupermarket.WinForms
{
	partial class FormQuickReport
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.panelTop = new System.Windows.Forms.Panel();
			this.lblReportDate = new System.Windows.Forms.Label();
			this.dtpReportDate = new System.Windows.Forms.DateTimePicker();
			this.btnRunReport = new System.Windows.Forms.Button();
			this.cardOrders = new System.Windows.Forms.Panel();
			this.lblOrdersTitle = new System.Windows.Forms.Label();
			this.lblTotalOrders = new System.Windows.Forms.Label();
			this.cardRevenue = new System.Windows.Forms.Panel();
			this.lblRevenueTitle = new System.Windows.Forms.Label();
			this.lblTotalRevenue = new System.Windows.Forms.Label();
			this.cardBestSeller = new System.Windows.Forms.Panel();
			this.lblBestSellerTitle = new System.Windows.Forms.Label();
			this.lblBestSeller = new System.Windows.Forms.Label();
			this.lblReportNote = new System.Windows.Forms.Label();
			this.panelTop.SuspendLayout();
			this.cardOrders.SuspendLayout();
			this.cardRevenue.SuspendLayout();
			this.cardBestSeller.SuspendLayout();
			this.SuspendLayout();
			// 
			// panelTop
			// 
			this.panelTop.BackColor = System.Drawing.Color.White;
			this.panelTop.Controls.Add(this.lblReportDate);
			this.panelTop.Controls.Add(this.dtpReportDate);
			this.panelTop.Controls.Add(this.btnRunReport);
			this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelTop.Location = new System.Drawing.Point(0, 0);
			this.panelTop.Name = "panelTop";
			this.panelTop.Size = new System.Drawing.Size(1000, 80);
			this.panelTop.TabIndex = 0;
			// 
			// lblReportDate
			// 
			this.lblReportDate.AutoSize = true;
			this.lblReportDate.Font = new System.Drawing.Font("Segoe UI", 11F);
			this.lblReportDate.Location = new System.Drawing.Point(20, 28);
			this.lblReportDate.Name = "lblReportDate";
			this.lblReportDate.Size = new System.Drawing.Size(133, 20);
			this.lblReportDate.TabIndex = 0;
			this.lblReportDate.Text = "Ngày xem báo cáo:";
			// 
			// dtpReportDate
			// 
			this.dtpReportDate.Font = new System.Drawing.Font("Segoe UI", 11F);
			this.dtpReportDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpReportDate.CustomFormat = "dd/MM/yyyy";
			this.dtpReportDate.Location = new System.Drawing.Point(165, 24);
			this.dtpReportDate.Name = "dtpReportDate";
			this.dtpReportDate.Size = new System.Drawing.Size(190, 27);
			this.dtpReportDate.TabIndex = 1;
			// 
			// btnRunReport
			// 
			this.btnRunReport.BackColor = System.Drawing.Color.FromArgb(41, 100, 180);
			this.btnRunReport.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btnRunReport.FlatAppearance.BorderSize = 0;
			this.btnRunReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnRunReport.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
			this.btnRunReport.ForeColor = System.Drawing.Color.White;
			this.btnRunReport.Location = new System.Drawing.Point(375, 21);
			this.btnRunReport.Name = "btnRunReport";
			this.btnRunReport.Size = new System.Drawing.Size(150, 38);
			this.btnRunReport.TabIndex = 2;
			this.btnRunReport.Text = "Xem báo cáo";
			this.btnRunReport.UseVisualStyleBackColor = false;
			this.btnRunReport.Click += new System.EventHandler(this.btnRunReport_Click);
			// 
			// cardOrders
			// 
			this.cardOrders.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
			this.cardOrders.Controls.Add(this.lblOrdersTitle);
			this.cardOrders.Controls.Add(this.lblTotalOrders);
			this.cardOrders.Location = new System.Drawing.Point(20, 110);
			this.cardOrders.Name = "cardOrders";
			this.cardOrders.Size = new System.Drawing.Size(300, 170);
			this.cardOrders.TabIndex = 1;
			// 
			// lblOrdersTitle
			// 
			this.lblOrdersTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
			this.lblOrdersTitle.ForeColor = System.Drawing.Color.White;
			this.lblOrdersTitle.Location = new System.Drawing.Point(18, 15);
			this.lblOrdersTitle.Name = "lblOrdersTitle";
			this.lblOrdersTitle.Size = new System.Drawing.Size(264, 22);
			this.lblOrdersTitle.TabIndex = 0;
			this.lblOrdersTitle.Text = "TỔNG SỐ HÓA ĐƠN";
			// 
			// lblTotalOrders
			// 
			this.lblTotalOrders.Font = new System.Drawing.Font("Segoe UI", 30F, System.Drawing.FontStyle.Bold);
			this.lblTotalOrders.ForeColor = System.Drawing.Color.White;
			this.lblTotalOrders.Location = new System.Drawing.Point(18, 55);
			this.lblTotalOrders.Name = "lblTotalOrders";
			this.lblTotalOrders.Size = new System.Drawing.Size(264, 80);
			this.lblTotalOrders.TabIndex = 1;
			this.lblTotalOrders.Text = "0";
			this.lblTotalOrders.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// cardRevenue
			// 
			this.cardRevenue.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
			this.cardRevenue.Controls.Add(this.lblRevenueTitle);
			this.cardRevenue.Controls.Add(this.lblTotalRevenue);
			this.cardRevenue.Location = new System.Drawing.Point(350, 110);
			this.cardRevenue.Name = "cardRevenue";
			this.cardRevenue.Size = new System.Drawing.Size(300, 170);
			this.cardRevenue.TabIndex = 2;
			// 
			// lblRevenueTitle
			// 
			this.lblRevenueTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
			this.lblRevenueTitle.ForeColor = System.Drawing.Color.White;
			this.lblRevenueTitle.Location = new System.Drawing.Point(18, 15);
			this.lblRevenueTitle.Name = "lblRevenueTitle";
			this.lblRevenueTitle.Size = new System.Drawing.Size(264, 22);
			this.lblRevenueTitle.TabIndex = 0;
			this.lblRevenueTitle.Text = "TỔNG DOANH THU";
			// 
			// lblTotalRevenue
			// 
			this.lblTotalRevenue.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
			this.lblTotalRevenue.ForeColor = System.Drawing.Color.White;
			this.lblTotalRevenue.Location = new System.Drawing.Point(18, 55);
			this.lblTotalRevenue.Name = "lblTotalRevenue";
			this.lblTotalRevenue.Size = new System.Drawing.Size(264, 80);
			this.lblTotalRevenue.TabIndex = 1;
			this.lblTotalRevenue.Text = "0 đ";
			this.lblTotalRevenue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// cardBestSeller
			// 
			this.cardBestSeller.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
			this.cardBestSeller.Controls.Add(this.lblBestSellerTitle);
			this.cardBestSeller.Controls.Add(this.lblBestSeller);
			this.cardBestSeller.Location = new System.Drawing.Point(680, 110);
			this.cardBestSeller.Name = "cardBestSeller";
			this.cardBestSeller.Size = new System.Drawing.Size(300, 170);
			this.cardBestSeller.TabIndex = 3;
			// 
			// lblBestSellerTitle
			// 
			this.lblBestSellerTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
			this.lblBestSellerTitle.ForeColor = System.Drawing.Color.White;
			this.lblBestSellerTitle.Location = new System.Drawing.Point(18, 15);
			this.lblBestSellerTitle.Name = "lblBestSellerTitle";
			this.lblBestSellerTitle.Size = new System.Drawing.Size(264, 22);
			this.lblBestSellerTitle.TabIndex = 0;
			this.lblBestSellerTitle.Text = "MẶT HÀNG BÁN CHẠY NHẤT";
			// 
			// lblBestSeller
			// 
			this.lblBestSeller.AutoEllipsis = true;
			this.lblBestSeller.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
			this.lblBestSeller.ForeColor = System.Drawing.Color.White;
			this.lblBestSeller.Location = new System.Drawing.Point(18, 50);
			this.lblBestSeller.Name = "lblBestSeller";
			this.lblBestSeller.Size = new System.Drawing.Size(264, 95);
			this.lblBestSeller.TabIndex = 1;
			this.lblBestSeller.Text = "Chưa có dữ liệu";
			// 
			// lblReportNote
			// 
			this.lblReportNote.AutoSize = true;
			this.lblReportNote.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
			this.lblReportNote.ForeColor = System.Drawing.SystemColors.GrayText;
			this.lblReportNote.Location = new System.Drawing.Point(20, 310);
			this.lblReportNote.Name = "lblReportNote";
			this.lblReportNote.Size = new System.Drawing.Size(387, 15);
			this.lblReportNote.TabIndex = 4;
			this.lblReportNote.Text = "Báo cáo tổng hợp các hóa đơn hoàn thành trong ngày (không gồm hóa đơn đã hủy).";
			// 
			// FormQuickReport
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
			this.ClientSize = new System.Drawing.Size(1000, 600);
			this.Controls.Add(this.lblReportNote);
			this.Controls.Add(this.cardBestSeller);
			this.Controls.Add(this.cardRevenue);
			this.Controls.Add(this.cardOrders);
			this.Controls.Add(this.panelTop);
			this.Name = "FormQuickReport";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Báo Cáo Doanh Thu Nhanh";
			this.Load += new System.EventHandler(this.FormQuickReport_Load);
			this.panelTop.ResumeLayout(false);
			this.panelTop.PerformLayout();
			this.cardOrders.ResumeLayout(false);
			this.cardRevenue.ResumeLayout(false);
			this.cardBestSeller.ResumeLayout(false);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Panel panelTop;
		private System.Windows.Forms.Label lblReportDate;
		private System.Windows.Forms.DateTimePicker dtpReportDate;
		private System.Windows.Forms.Button btnRunReport;
		private System.Windows.Forms.Panel cardOrders;
		private System.Windows.Forms.Label lblOrdersTitle;
		private System.Windows.Forms.Label lblTotalOrders;
		private System.Windows.Forms.Panel cardRevenue;
		private System.Windows.Forms.Label lblRevenueTitle;
		private System.Windows.Forms.Label lblTotalRevenue;
		private System.Windows.Forms.Panel cardBestSeller;
		private System.Windows.Forms.Label lblBestSellerTitle;
		private System.Windows.Forms.Label lblBestSeller;
		private System.Windows.Forms.Label lblReportNote;
	}
}
