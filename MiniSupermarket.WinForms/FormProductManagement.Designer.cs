namespace MiniSupermarket.WinForms
{
	partial class FormProductManagement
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
			this.panelData = new System.Windows.Forms.Panel();
			this.dgvProducts = new System.Windows.Forms.DataGridView();
			this.colProductId = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colBarcode = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colCategoryName = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.panelRight = new System.Windows.Forms.Panel();
			this.lblId = new System.Windows.Forms.Label();
			this.txtId = new System.Windows.Forms.TextBox();
			this.lblBarcode = new System.Windows.Forms.Label();
			this.txtBarcode = new System.Windows.Forms.TextBox();
			this.lblProductName = new System.Windows.Forms.Label();
			this.txtProductName = new System.Windows.Forms.TextBox();
			this.lblPrice = new System.Windows.Forms.Label();
			this.nudPrice = new System.Windows.Forms.NumericUpDown();
			this.lblStock = new System.Windows.Forms.Label();
			this.nudStock = new System.Windows.Forms.NumericUpDown();
			this.lblCategory = new System.Windows.Forms.Label();
			this.cboCategory = new System.Windows.Forms.ComboBox();
			this.btnLoad = new System.Windows.Forms.Button();
			this.btnAdd = new System.Windows.Forms.Button();
			this.btnUpdate = new System.Windows.Forms.Button();
			this.btnDelete = new System.Windows.Forms.Button();
			this.panelTop = new System.Windows.Forms.Panel();
			this.lblSearchBarcode = new System.Windows.Forms.Label();
			this.txtSearchBarcode = new System.Windows.Forms.TextBox();
			this.lblFilterCategory = new System.Windows.Forms.Label();
			this.cboFilterCategory = new System.Windows.Forms.ComboBox();
			this.btnSearch = new System.Windows.Forms.Button();
			this.panelData.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
			this.panelRight.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.nudPrice)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.nudStock)).BeginInit();
			this.panelTop.SuspendLayout();
			this.SuspendLayout();
			// 
			// panelData
			// 
			this.panelData.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
			this.panelData.Controls.Add(this.dgvProducts);
			this.panelData.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelData.Location = new System.Drawing.Point(0, 70);
			this.panelData.Name = "panelData";
			this.panelData.Padding = new System.Windows.Forms.Padding(12);
			this.panelData.Size = new System.Drawing.Size(710, 570);
			this.panelData.TabIndex = 2;
			// 
			// dgvProducts
			// 
			this.dgvProducts.AllowUserToAddRows = false;
			this.dgvProducts.AllowUserToDeleteRows = false;
			this.dgvProducts.AutoGenerateColumns = false;
			this.dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dgvProducts.BackgroundColor = System.Drawing.Color.White;
			this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvProducts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
			this.colProductId,
			this.colBarcode,
			this.colProductName,
			this.colPrice,
			this.colStock,
			this.colCategoryName});
			this.dgvProducts.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvProducts.Location = new System.Drawing.Point(12, 12);
			this.dgvProducts.MultiSelect = false;
			this.dgvProducts.Name = "dgvProducts";
			this.dgvProducts.ReadOnly = true;
			this.dgvProducts.RowHeadersVisible = false;
			this.dgvProducts.RowHeadersWidth = 51;
			this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dgvProducts.Size = new System.Drawing.Size(686, 546);
			this.dgvProducts.TabIndex = 0;
			this.dgvProducts.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProducts_CellClick);
			// 
			// colProductId
			// 
			this.colProductId.DataPropertyName = "ProductId";
			this.colProductId.FillWeight = 50F;
			this.colProductId.HeaderText = "Mã SP";
			this.colProductId.Name = "colProductId";
			this.colProductId.ReadOnly = true;
			// 
			// colBarcode
			// 
			this.colBarcode.DataPropertyName = "Barcode";
			this.colBarcode.FillWeight = 95F;
			this.colBarcode.HeaderText = "Mã vạch";
			this.colBarcode.Name = "colBarcode";
			this.colBarcode.ReadOnly = true;
			// 
			// colProductName
			// 
			this.colProductName.DataPropertyName = "ProductName";
			this.colProductName.FillWeight = 165F;
			this.colProductName.HeaderText = "Tên sản phẩm";
			this.colProductName.Name = "colProductName";
			this.colProductName.ReadOnly = true;
			// 
			// colPrice
			// 
			this.colPrice.DataPropertyName = "Price";
			this.colPrice.DefaultCellStyle.Format = "N0";
			this.colPrice.FillWeight = 70F;
			this.colPrice.HeaderText = "Đơn giá";
			this.colPrice.Name = "colPrice";
			this.colPrice.ReadOnly = true;
			// 
			// colStock
			// 
			this.colStock.DataPropertyName = "StockQuantity";
			this.colStock.FillWeight = 55F;
			this.colStock.HeaderText = "Tồn kho";
			this.colStock.Name = "colStock";
			this.colStock.ReadOnly = true;
			// 
			// colCategoryName
			// 
			this.colCategoryName.DataPropertyName = "CategoryName";
			this.colCategoryName.FillWeight = 110F;
			this.colCategoryName.HeaderText = "Nhóm hàng";
			this.colCategoryName.Name = "colCategoryName";
			this.colCategoryName.ReadOnly = true;
			// 
			// panelRight
			// 
			this.panelRight.BackColor = System.Drawing.Color.White;
			this.panelRight.Controls.Add(this.lblId);
			this.panelRight.Controls.Add(this.txtId);
			this.panelRight.Controls.Add(this.lblBarcode);
			this.panelRight.Controls.Add(this.txtBarcode);
			this.panelRight.Controls.Add(this.lblProductName);
			this.panelRight.Controls.Add(this.txtProductName);
			this.panelRight.Controls.Add(this.lblPrice);
			this.panelRight.Controls.Add(this.nudPrice);
			this.panelRight.Controls.Add(this.lblStock);
			this.panelRight.Controls.Add(this.nudStock);
			this.panelRight.Controls.Add(this.lblCategory);
			this.panelRight.Controls.Add(this.cboCategory);
			this.panelRight.Controls.Add(this.btnLoad);
			this.panelRight.Controls.Add(this.btnAdd);
			this.panelRight.Controls.Add(this.btnUpdate);
			this.panelRight.Controls.Add(this.btnDelete);
			this.panelRight.Dock = System.Windows.Forms.DockStyle.Right;
			this.panelRight.Location = new System.Drawing.Point(710, 70);
			this.panelRight.Name = "panelRight";
			this.panelRight.Size = new System.Drawing.Size(330, 570);
			this.panelRight.TabIndex = 1;
			// 
			// lblId
			// 
			this.lblId.AutoSize = true;
			this.lblId.Location = new System.Drawing.Point(15, 15);
			this.lblId.Name = "lblId";
			this.lblId.Size = new System.Drawing.Size(47, 15);
			this.lblId.TabIndex = 0;
			this.lblId.Text = "Mã SP:";
			// 
			// txtId
			// 
			this.txtId.Location = new System.Drawing.Point(15, 38);
			this.txtId.Name = "txtId";
			this.txtId.ReadOnly = true;
			this.txtId.Size = new System.Drawing.Size(300, 23);
			this.txtId.TabIndex = 1;
			// 
			// lblBarcode
			// 
			this.lblBarcode.AutoSize = true;
			this.lblBarcode.Location = new System.Drawing.Point(15, 72);
			this.lblBarcode.Name = "lblBarcode";
			this.lblBarcode.Size = new System.Drawing.Size(52, 15);
			this.lblBarcode.TabIndex = 2;
			this.lblBarcode.Text = "Mã vạch:";
			// 
			// txtBarcode
			// 
			this.txtBarcode.Location = new System.Drawing.Point(15, 95);
			this.txtBarcode.Name = "txtBarcode";
			this.txtBarcode.Size = new System.Drawing.Size(300, 23);
			this.txtBarcode.TabIndex = 3;
			// 
			// lblProductName
			// 
			this.lblProductName.AutoSize = true;
			this.lblProductName.Location = new System.Drawing.Point(15, 129);
			this.lblProductName.Name = "lblProductName";
			this.lblProductName.Size = new System.Drawing.Size(83, 15);
			this.lblProductName.TabIndex = 4;
			this.lblProductName.Text = "Tên sản phẩm:";
			// 
			// txtProductName
			// 
			this.txtProductName.Location = new System.Drawing.Point(15, 152);
			this.txtProductName.Name = "txtProductName";
			this.txtProductName.Size = new System.Drawing.Size(300, 23);
			this.txtProductName.TabIndex = 5;
			// 
			// lblPrice
			// 
			this.lblPrice.AutoSize = true;
			this.lblPrice.Location = new System.Drawing.Point(15, 186);
			this.lblPrice.Name = "lblPrice";
			this.lblPrice.Size = new System.Drawing.Size(74, 15);
			this.lblPrice.TabIndex = 6;
			this.lblPrice.Text = "Đơn giá (đ):";
			// 
			// nudPrice
			// 
			this.nudPrice.DecimalPlaces = 0;
			this.nudPrice.Location = new System.Drawing.Point(15, 209);
			this.nudPrice.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
			this.nudPrice.Name = "nudPrice";
			this.nudPrice.Size = new System.Drawing.Size(300, 23);
			this.nudPrice.TabIndex = 7;
			this.nudPrice.ThousandsSeparator = true;
			// 
			// lblStock
			// 
			this.lblStock.AutoSize = true;
			this.lblStock.Location = new System.Drawing.Point(15, 243);
			this.lblStock.Name = "lblStock";
			this.lblStock.Size = new System.Drawing.Size(100, 15);
			this.lblStock.TabIndex = 8;
			this.lblStock.Text = "Số lượng tồn kho:";
			// 
			// nudStock
			// 
			this.nudStock.Location = new System.Drawing.Point(15, 266);
			this.nudStock.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
			this.nudStock.Name = "nudStock";
			this.nudStock.Size = new System.Drawing.Size(300, 23);
			this.nudStock.TabIndex = 9;
			this.nudStock.ThousandsSeparator = true;
			// 
			// lblCategory
			// 
			this.lblCategory.AutoSize = true;
			this.lblCategory.Location = new System.Drawing.Point(15, 300);
			this.lblCategory.Name = "lblCategory";
			this.lblCategory.Size = new System.Drawing.Size(65, 15);
			this.lblCategory.TabIndex = 10;
			this.lblCategory.Text = "Nhóm hàng:";
			// 
			// cboCategory
			// 
			this.cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboCategory.FormattingEnabled = true;
			this.cboCategory.Location = new System.Drawing.Point(15, 323);
			this.cboCategory.Name = "cboCategory";
			this.cboCategory.Size = new System.Drawing.Size(300, 23);
			this.cboCategory.TabIndex = 11;
			// 
			// btnLoad
			// 
			this.btnLoad.Location = new System.Drawing.Point(15, 372);
			this.btnLoad.Name = "btnLoad";
			this.btnLoad.Size = new System.Drawing.Size(145, 38);
			this.btnLoad.TabIndex = 12;
			this.btnLoad.Text = "Tải lại";
			this.btnLoad.UseVisualStyleBackColor = true;
			this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
			// 
			// btnAdd
			// 
			this.btnAdd.Location = new System.Drawing.Point(170, 372);
			this.btnAdd.Name = "btnAdd";
			this.btnAdd.Size = new System.Drawing.Size(145, 38);
			this.btnAdd.TabIndex = 13;
			this.btnAdd.Text = "Thêm mới";
			this.btnAdd.UseVisualStyleBackColor = true;
			this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
			// 
			// btnUpdate
			// 
			this.btnUpdate.Location = new System.Drawing.Point(15, 420);
			this.btnUpdate.Name = "btnUpdate";
			this.btnUpdate.Size = new System.Drawing.Size(145, 38);
			this.btnUpdate.TabIndex = 14;
			this.btnUpdate.Text = "Cập nhật";
			this.btnUpdate.UseVisualStyleBackColor = true;
			this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
			// 
			// btnDelete
			// 
			this.btnDelete.Location = new System.Drawing.Point(170, 420);
			this.btnDelete.Name = "btnDelete";
			this.btnDelete.Size = new System.Drawing.Size(145, 38);
			this.btnDelete.TabIndex = 15;
			this.btnDelete.Text = "Xóa";
			this.btnDelete.UseVisualStyleBackColor = true;
			this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
			// 
			// panelTop
			// 
			this.panelTop.BackColor = System.Drawing.Color.White;
			this.panelTop.Controls.Add(this.lblSearchBarcode);
			this.panelTop.Controls.Add(this.txtSearchBarcode);
			this.panelTop.Controls.Add(this.lblFilterCategory);
			this.panelTop.Controls.Add(this.cboFilterCategory);
			this.panelTop.Controls.Add(this.btnSearch);
			this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelTop.Location = new System.Drawing.Point(0, 0);
			this.panelTop.Name = "panelTop";
			this.panelTop.Size = new System.Drawing.Size(1040, 70);
			this.panelTop.TabIndex = 0;
			// 
			// lblSearchBarcode
			// 
			this.lblSearchBarcode.AutoSize = true;
			this.lblSearchBarcode.Location = new System.Drawing.Point(15, 25);
			this.lblSearchBarcode.Name = "lblSearchBarcode";
			this.lblSearchBarcode.Size = new System.Drawing.Size(52, 15);
			this.lblSearchBarcode.TabIndex = 0;
			this.lblSearchBarcode.Text = "Mã vạch:";
			// 
			// txtSearchBarcode
			// 
			this.txtSearchBarcode.Location = new System.Drawing.Point(85, 22);
			this.txtSearchBarcode.Name = "txtSearchBarcode";
			this.txtSearchBarcode.Size = new System.Drawing.Size(200, 23);
			this.txtSearchBarcode.TabIndex = 1;
			this.txtSearchBarcode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearchBarcode_KeyDown);
			// 
			// lblFilterCategory
			// 
			this.lblFilterCategory.AutoSize = true;
			this.lblFilterCategory.Location = new System.Drawing.Point(305, 25);
			this.lblFilterCategory.Name = "lblFilterCategory";
			this.lblFilterCategory.Size = new System.Drawing.Size(65, 15);
			this.lblFilterCategory.TabIndex = 2;
			this.lblFilterCategory.Text = "Nhóm hàng:";
			// 
			// cboFilterCategory
			// 
			this.cboFilterCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboFilterCategory.FormattingEnabled = true;
			this.cboFilterCategory.Location = new System.Drawing.Point(385, 22);
			this.cboFilterCategory.Name = "cboFilterCategory";
			this.cboFilterCategory.Size = new System.Drawing.Size(220, 23);
			this.cboFilterCategory.TabIndex = 3;
			this.cboFilterCategory.SelectedIndexChanged += new System.EventHandler(this.cboFilterCategory_SelectedIndexChanged);
			// 
			// btnSearch
			// 
			this.btnSearch.Location = new System.Drawing.Point(625, 18);
			this.btnSearch.Name = "btnSearch";
			this.btnSearch.Size = new System.Drawing.Size(110, 32);
			this.btnSearch.TabIndex = 4;
			this.btnSearch.Text = "Tìm kiếm";
			this.btnSearch.UseVisualStyleBackColor = true;
			this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
			// 
			// FormProductManagement
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
			this.ClientSize = new System.Drawing.Size(1040, 640);
			this.Controls.Add(this.panelData);
			this.Controls.Add(this.panelRight);
			this.Controls.Add(this.panelTop);
			this.Name = "FormProductManagement";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Quản Lý Sản Phẩm & Kho Hàng";
			this.Load += new System.EventHandler(this.FormProductManagement_Load);
			this.panelData.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
			this.panelRight.ResumeLayout(false);
			this.panelRight.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.nudPrice)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.nudStock)).EndInit();
			this.panelTop.ResumeLayout(false);
			this.panelTop.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Panel panelData;
		private System.Windows.Forms.DataGridView dgvProducts;
		private System.Windows.Forms.DataGridViewTextBoxColumn colProductId;
		private System.Windows.Forms.DataGridViewTextBoxColumn colBarcode;
		private System.Windows.Forms.DataGridViewTextBoxColumn colProductName;
		private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
		private System.Windows.Forms.DataGridViewTextBoxColumn colStock;
		private System.Windows.Forms.DataGridViewTextBoxColumn colCategoryName;
		private System.Windows.Forms.Panel panelRight;
		private System.Windows.Forms.Label lblId;
		private System.Windows.Forms.TextBox txtId;
		private System.Windows.Forms.Label lblBarcode;
		private System.Windows.Forms.TextBox txtBarcode;
		private System.Windows.Forms.Label lblProductName;
		private System.Windows.Forms.TextBox txtProductName;
		private System.Windows.Forms.Label lblPrice;
		private System.Windows.Forms.NumericUpDown nudPrice;
		private System.Windows.Forms.Label lblStock;
		private System.Windows.Forms.NumericUpDown nudStock;
		private System.Windows.Forms.Label lblCategory;
		private System.Windows.Forms.ComboBox cboCategory;
		private System.Windows.Forms.Button btnLoad;
		private System.Windows.Forms.Button btnAdd;
		private System.Windows.Forms.Button btnUpdate;
		private System.Windows.Forms.Button btnDelete;
		private System.Windows.Forms.Panel panelTop;
		private System.Windows.Forms.Label lblSearchBarcode;
		private System.Windows.Forms.TextBox txtSearchBarcode;
		private System.Windows.Forms.Label lblFilterCategory;
		private System.Windows.Forms.ComboBox cboFilterCategory;
		private System.Windows.Forms.Button btnSearch;
	}
}
