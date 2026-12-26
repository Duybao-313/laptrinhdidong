namespace MiniSupermarket.WinForms
{
	partial class FormPOS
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
			this.panelRight = new System.Windows.Forms.Panel();
			this.lblCustomerPhone = new System.Windows.Forms.Label();
			this.txtCustomerPhone = new System.Windows.Forms.TextBox();
			this.lblCustomerName = new System.Windows.Forms.Label();
			this.lblTotalCaption = new System.Windows.Forms.Label();
			this.lblTotalAmount = new System.Windows.Forms.Label();
			this.lblCashReceived = new System.Windows.Forms.Label();
			this.txtCashReceived = new System.Windows.Forms.TextBox();
			this.lblChangeCaption = new System.Windows.Forms.Label();
			this.lblChange = new System.Windows.Forms.Label();
			this.btnCheckout = new System.Windows.Forms.Button();
			this.btnClearCart = new System.Windows.Forms.Button();
			this.panelLeft = new System.Windows.Forms.Panel();
			this.lblBarcode = new System.Windows.Forms.Label();
			this.txtBarcode = new System.Windows.Forms.TextBox();
			this.lblSearchName = new System.Windows.Forms.Label();
			this.txtSearchProductName = new System.Windows.Forms.TextBox();
			this.lblCategoryFilter = new System.Windows.Forms.Label();
			this.cboCategoryFilter = new System.Windows.Forms.ComboBox();
			this.btnSearchProduct = new System.Windows.Forms.Button();
			this.dgvProductLookup = new System.Windows.Forms.DataGridView();
			this.colLookupBarcode = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colLookupProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colLookupPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colLookupStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colLookupCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.btnAddToCart = new System.Windows.Forms.Button();
			this.lblLookupHint = new System.Windows.Forms.Label();
			this.dgvCart = new System.Windows.Forms.DataGridView();
			this.colProductId = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colUnitPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colTotalPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.panelRight.SuspendLayout();
			this.panelLeft.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvProductLookup)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
			this.SuspendLayout();
			// 
			// panelRight
			// 
			this.panelRight.BackColor = System.Drawing.Color.White;
			this.panelRight.Controls.Add(this.lblCustomerPhone);
			this.panelRight.Controls.Add(this.txtCustomerPhone);
			this.panelRight.Controls.Add(this.lblCustomerName);
			this.panelRight.Controls.Add(this.lblTotalCaption);
			this.panelRight.Controls.Add(this.lblTotalAmount);
			this.panelRight.Controls.Add(this.lblCashReceived);
			this.panelRight.Controls.Add(this.txtCashReceived);
			this.panelRight.Controls.Add(this.lblChangeCaption);
			this.panelRight.Controls.Add(this.lblChange);
			this.panelRight.Controls.Add(this.btnCheckout);
			this.panelRight.Controls.Add(this.btnClearCart);
			this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelRight.Location = new System.Drawing.Point(680, 0);
			this.panelRight.Name = "panelRight";
			this.panelRight.Size = new System.Drawing.Size(360, 640);
			this.panelRight.TabIndex = 1;
			// 
			// lblCustomerPhone
			// 
			this.lblCustomerPhone.AutoSize = true;
			this.lblCustomerPhone.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.lblCustomerPhone.Location = new System.Drawing.Point(15, 20);
			this.lblCustomerPhone.Name = "lblCustomerPhone";
			this.lblCustomerPhone.Size = new System.Drawing.Size(193, 19);
			this.lblCustomerPhone.TabIndex = 0;
			this.lblCustomerPhone.Text = "SĐT khách hàng thân thiết:";
			// 
			// txtCustomerPhone
			// 
			this.txtCustomerPhone.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
			| System.Windows.Forms.AnchorStyles.Right)));
			this.txtCustomerPhone.Font = new System.Drawing.Font("Segoe UI", 11F);
			this.txtCustomerPhone.Location = new System.Drawing.Point(15, 46);
			this.txtCustomerPhone.Name = "txtCustomerPhone";
			this.txtCustomerPhone.Size = new System.Drawing.Size(325, 27);
			this.txtCustomerPhone.TabIndex = 1;
			this.txtCustomerPhone.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCustomerPhone_KeyDown);
			this.txtCustomerPhone.Leave += new System.EventHandler(this.txtCustomerPhone_Leave);
			// 
			// lblCustomerName
			// 
			this.lblCustomerName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
			| System.Windows.Forms.AnchorStyles.Right)));
			this.lblCustomerName.AutoEllipsis = true;
			this.lblCustomerName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
			this.lblCustomerName.ForeColor = System.Drawing.Color.FromArgb(41, 100, 180);
			this.lblCustomerName.Location = new System.Drawing.Point(15, 80);
			this.lblCustomerName.Name = "lblCustomerName";
			this.lblCustomerName.Size = new System.Drawing.Size(325, 24);
			this.lblCustomerName.TabIndex = 2;
			this.lblCustomerName.Text = "Khách vãng lai";
			// 
			// lblTotalCaption
			// 
			this.lblTotalCaption.AutoSize = true;
			this.lblTotalCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
			this.lblTotalCaption.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
			this.lblTotalCaption.Location = new System.Drawing.Point(15, 130);
			this.lblTotalCaption.Name = "lblTotalCaption";
			this.lblTotalCaption.Size = new System.Drawing.Size(185, 19);
			this.lblTotalCaption.TabIndex = 3;
			this.lblTotalCaption.Text = "TỔNG TIỀN THANH TOÁN:";
			// 
			// lblTotalAmount
			// 
			this.lblTotalAmount.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
			| System.Windows.Forms.AnchorStyles.Right)));
			this.lblTotalAmount.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
			this.lblTotalAmount.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
			this.lblTotalAmount.Location = new System.Drawing.Point(15, 155);
			this.lblTotalAmount.Name = "lblTotalAmount";
			this.lblTotalAmount.Size = new System.Drawing.Size(325, 56);
			this.lblTotalAmount.TabIndex = 4;
			this.lblTotalAmount.Text = "0 đ";
			this.lblTotalAmount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			// 
			// lblCashReceived
			// 
			this.lblCashReceived.AutoSize = true;
			this.lblCashReceived.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.lblCashReceived.Location = new System.Drawing.Point(15, 235);
			this.lblCashReceived.Name = "lblCashReceived";
			this.lblCashReceived.Size = new System.Drawing.Size(121, 19);
			this.lblCashReceived.TabIndex = 5;
			this.lblCashReceived.Text = "Tiền khách đưa:";
			// 
			// txtCashReceived
			// 
			this.txtCashReceived.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
			| System.Windows.Forms.AnchorStyles.Right)));
			this.txtCashReceived.Font = new System.Drawing.Font("Segoe UI", 12F);
			this.txtCashReceived.Location = new System.Drawing.Point(15, 260);
			this.txtCashReceived.Name = "txtCashReceived";
			this.txtCashReceived.Size = new System.Drawing.Size(325, 29);
			this.txtCashReceived.TabIndex = 6;
			this.txtCashReceived.TextChanged += new System.EventHandler(this.txtCashReceived_TextChanged);
			// 
			// lblChangeCaption
			// 
			this.lblChangeCaption.AutoSize = true;
			this.lblChangeCaption.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.lblChangeCaption.Location = new System.Drawing.Point(15, 310);
			this.lblChangeCaption.Name = "lblChangeCaption";
			this.lblChangeCaption.Size = new System.Drawing.Size(121, 19);
			this.lblChangeCaption.TabIndex = 7;
			this.lblChangeCaption.Text = "Tiền thừa trả lại:";
			// 
			// lblChange
			// 
			this.lblChange.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
			| System.Windows.Forms.AnchorStyles.Right)));
			this.lblChange.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
			this.lblChange.Location = new System.Drawing.Point(15, 335);
			this.lblChange.Name = "lblChange";
			this.lblChange.Size = new System.Drawing.Size(325, 36);
			this.lblChange.TabIndex = 8;
			this.lblChange.Text = "0 đ";
			this.lblChange.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			// 
			// btnCheckout
			// 
			this.btnCheckout.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
			| System.Windows.Forms.AnchorStyles.Right)));
			this.btnCheckout.BackColor = System.Drawing.Color.FromArgb(22, 101, 52);
			this.btnCheckout.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btnCheckout.FlatAppearance.BorderSize = 0;
			this.btnCheckout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnCheckout.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
			this.btnCheckout.ForeColor = System.Drawing.Color.White;
			this.btnCheckout.Location = new System.Drawing.Point(15, 410);
			this.btnCheckout.Name = "btnCheckout";
			this.btnCheckout.Size = new System.Drawing.Size(325, 55);
			this.btnCheckout.TabIndex = 9;
			this.btnCheckout.Text = "THANH TOÁN (F9)";
			this.btnCheckout.UseVisualStyleBackColor = false;
			this.btnCheckout.Click += new System.EventHandler(this.btnCheckout_Click);
			// 
			// btnClearCart
			// 
			this.btnClearCart.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
			| System.Windows.Forms.AnchorStyles.Right)));
			this.btnClearCart.BackColor = System.Drawing.Color.FromArgb(185, 28, 28);
			this.btnClearCart.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btnClearCart.FlatAppearance.BorderSize = 0;
			this.btnClearCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnClearCart.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
			this.btnClearCart.ForeColor = System.Drawing.Color.White;
			this.btnClearCart.Location = new System.Drawing.Point(15, 480);
			this.btnClearCart.Name = "btnClearCart";
			this.btnClearCart.Size = new System.Drawing.Size(325, 45);
			this.btnClearCart.TabIndex = 10;
			this.btnClearCart.Text = "HỦY GIỎ HÀNG";
			this.btnClearCart.UseVisualStyleBackColor = false;
			this.btnClearCart.Click += new System.EventHandler(this.btnClearCart_Click);
			// 
			// panelLeft
			// 
			this.panelLeft.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
			this.panelLeft.Controls.Add(this.lblBarcode);
			this.panelLeft.Controls.Add(this.txtBarcode);
			this.panelLeft.Controls.Add(this.lblSearchName);
			this.panelLeft.Controls.Add(this.txtSearchProductName);
			this.panelLeft.Controls.Add(this.lblCategoryFilter);
			this.panelLeft.Controls.Add(this.cboCategoryFilter);
			this.panelLeft.Controls.Add(this.btnSearchProduct);
			this.panelLeft.Controls.Add(this.dgvProductLookup);
			this.panelLeft.Controls.Add(this.btnAddToCart);
			this.panelLeft.Controls.Add(this.lblLookupHint);
			this.panelLeft.Controls.Add(this.dgvCart);
			this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
			this.panelLeft.Location = new System.Drawing.Point(0, 0);
			this.panelLeft.Name = "panelLeft";
			this.panelLeft.Size = new System.Drawing.Size(680, 640);
			this.panelLeft.TabIndex = 0;
			// 
			// lblBarcode
			// 
			this.lblBarcode.AutoSize = true;
			this.lblBarcode.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
			this.lblBarcode.Location = new System.Drawing.Point(15, 18);
			this.lblBarcode.Name = "lblBarcode";
			this.lblBarcode.Size = new System.Drawing.Size(254, 19);
			this.lblBarcode.TabIndex = 0;
			this.lblBarcode.Text = "Mã vạch sản phẩm (quét mã + Enter):";
			// 
			// txtBarcode
			// 
			this.txtBarcode.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
			| System.Windows.Forms.AnchorStyles.Right)));
			this.txtBarcode.Font = new System.Drawing.Font("Segoe UI", 13F);
			this.txtBarcode.Location = new System.Drawing.Point(15, 44);
			this.txtBarcode.Name = "txtBarcode";
			this.txtBarcode.Size = new System.Drawing.Size(650, 31);
			this.txtBarcode.TabIndex = 1;
			this.txtBarcode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBarcode_KeyDown);
			// 
			// dgvCart
			// 
			this.dgvCart.AllowUserToAddRows = false;
			this.dgvCart.AllowUserToDeleteRows = false;
			this.dgvCart.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
			| System.Windows.Forms.AnchorStyles.Left)
			| System.Windows.Forms.AnchorStyles.Right)));
			this.dgvCart.AutoGenerateColumns = false;
			this.dgvCart.BackgroundColor = System.Drawing.Color.White;
			this.dgvCart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvCart.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
			this.colProductId,
			this.colProductName,
			this.colUnitPrice,
			this.colQuantity,
			this.colTotalPrice});
			this.dgvCart.Location = new System.Drawing.Point(15, 288);
			this.dgvCart.MultiSelect = false;
			this.dgvCart.Name = "dgvCart";
			this.dgvCart.ReadOnly = true;
			this.dgvCart.RowHeadersVisible = false;
			this.dgvCart.RowHeadersWidth = 51;
			this.dgvCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dgvCart.Size = new System.Drawing.Size(650, 337);
			this.dgvCart.TabIndex = 10;
			// 
			// colProductId
			// 
			this.colProductId.DataPropertyName = "ProductId";
			this.colProductId.HeaderText = "Mã SP";
			this.colProductId.Name = "colProductId";
			this.colProductId.ReadOnly = true;
			this.colProductId.Width = 80;
			// 
			// colProductName
			// 
			this.colProductName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
			this.colProductName.DataPropertyName = "ProductName";
			this.colProductName.HeaderText = "Tên Sản Phẩm";
			this.colProductName.Name = "colProductName";
			this.colProductName.ReadOnly = true;
			// 
			// colUnitPrice
			// 
			this.colUnitPrice.DataPropertyName = "UnitPrice";
			this.colUnitPrice.DefaultCellStyle.Format = "N0";
			this.colUnitPrice.HeaderText = "Đơn Giá";
			this.colUnitPrice.Name = "colUnitPrice";
			this.colUnitPrice.ReadOnly = true;
			this.colUnitPrice.Width = 110;
			// 
			// colQuantity
			// 
			this.colQuantity.DataPropertyName = "Quantity";
			this.colQuantity.HeaderText = "SL";
			this.colQuantity.Name = "colQuantity";
			this.colQuantity.ReadOnly = true;
			this.colQuantity.Width = 70;
			// 
			// colTotalPrice
			// 
			this.colTotalPrice.DataPropertyName = "TotalPrice";
			this.colTotalPrice.DefaultCellStyle.Format = "N0";
			this.colTotalPrice.HeaderText = "Thành Tiền";
			this.colTotalPrice.Name = "colTotalPrice";
			this.colTotalPrice.ReadOnly = true;
			this.colTotalPrice.Width = 120;
			// 
			// lblSearchName
			// 
			this.lblSearchName.AutoSize = true;
			this.lblSearchName.Location = new System.Drawing.Point(15, 85);
			this.lblSearchName.Name = "lblSearchName";
			this.lblSearchName.Size = new System.Drawing.Size(80, 15);
			this.lblSearchName.TabIndex = 2;
			this.lblSearchName.Text = "Tên sản phẩm:";
			// 
			// txtSearchProductName
			// 
			this.txtSearchProductName.Location = new System.Drawing.Point(105, 82);
			this.txtSearchProductName.Name = "txtSearchProductName";
			this.txtSearchProductName.Size = new System.Drawing.Size(200, 23);
			this.txtSearchProductName.TabIndex = 3;
			this.txtSearchProductName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearchProductName_KeyDown);
			// 
			// lblCategoryFilter
			// 
			this.lblCategoryFilter.AutoSize = true;
			this.lblCategoryFilter.Location = new System.Drawing.Point(315, 85);
			this.lblCategoryFilter.Name = "lblCategoryFilter";
			this.lblCategoryFilter.Size = new System.Drawing.Size(62, 15);
			this.lblCategoryFilter.TabIndex = 4;
			this.lblCategoryFilter.Text = "Loại hàng:";
			// 
			// cboCategoryFilter
			// 
			this.cboCategoryFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboCategoryFilter.FormattingEnabled = true;
			this.cboCategoryFilter.Location = new System.Drawing.Point(385, 82);
			this.cboCategoryFilter.Name = "cboCategoryFilter";
			this.cboCategoryFilter.Size = new System.Drawing.Size(170, 23);
			this.cboCategoryFilter.TabIndex = 5;
			this.cboCategoryFilter.SelectedIndexChanged += new System.EventHandler(this.cboCategoryFilter_SelectedIndexChanged);
			// 
			// btnSearchProduct
			// 
			this.btnSearchProduct.BackColor = System.Drawing.Color.FromArgb(41, 100, 180);
			this.btnSearchProduct.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btnSearchProduct.FlatAppearance.BorderSize = 0;
			this.btnSearchProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnSearchProduct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
			this.btnSearchProduct.ForeColor = System.Drawing.Color.White;
			this.btnSearchProduct.Location = new System.Drawing.Point(565, 80);
			this.btnSearchProduct.Name = "btnSearchProduct";
			this.btnSearchProduct.Size = new System.Drawing.Size(100, 28);
			this.btnSearchProduct.TabIndex = 6;
			this.btnSearchProduct.Text = "🔍 Tìm hàng";
			this.btnSearchProduct.UseVisualStyleBackColor = false;
			this.btnSearchProduct.Click += new System.EventHandler(this.btnSearchProduct_Click);
			// 
			// dgvProductLookup
			// 
			this.dgvProductLookup.AllowUserToAddRows = false;
			this.dgvProductLookup.AllowUserToDeleteRows = false;
			this.dgvProductLookup.AutoGenerateColumns = false;
			this.dgvProductLookup.BackgroundColor = System.Drawing.Color.White;
			this.dgvProductLookup.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvProductLookup.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
			this.colLookupBarcode,
			this.colLookupProductName,
			this.colLookupPrice,
			this.colLookupStock,
			this.colLookupCategory});
			this.dgvProductLookup.Location = new System.Drawing.Point(15, 116);
			this.dgvProductLookup.MultiSelect = false;
			this.dgvProductLookup.Name = "dgvProductLookup";
			this.dgvProductLookup.ReadOnly = true;
			this.dgvProductLookup.RowHeadersVisible = false;
			this.dgvProductLookup.RowHeadersWidth = 51;
			this.dgvProductLookup.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dgvProductLookup.Size = new System.Drawing.Size(550, 143);
			this.dgvProductLookup.TabIndex = 7;
			this.dgvProductLookup.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProductLookup_CellDoubleClick);
			// 
			// colLookupBarcode
			// 
			this.colLookupBarcode.DataPropertyName = "Barcode";
			this.colLookupBarcode.HeaderText = "Mã vạch";
			this.colLookupBarcode.Name = "colLookupBarcode";
			this.colLookupBarcode.ReadOnly = true;
			this.colLookupBarcode.Width = 95;
			// 
			// colLookupProductName
			// 
			this.colLookupProductName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
			this.colLookupProductName.DataPropertyName = "ProductName";
			this.colLookupProductName.HeaderText = "Tên sản phẩm";
			this.colLookupProductName.Name = "colLookupProductName";
			this.colLookupProductName.ReadOnly = true;
			// 
			// colLookupPrice
			// 
			this.colLookupPrice.DataPropertyName = "Price";
			this.colLookupPrice.DefaultCellStyle.Format = "N0";
			this.colLookupPrice.HeaderText = "Đơn giá";
			this.colLookupPrice.Name = "colLookupPrice";
			this.colLookupPrice.ReadOnly = true;
			this.colLookupPrice.Width = 80;
			// 
			// colLookupStock
			// 
			this.colLookupStock.DataPropertyName = "StockQuantity";
			this.colLookupStock.HeaderText = "Tồn";
			this.colLookupStock.Name = "colLookupStock";
			this.colLookupStock.ReadOnly = true;
			this.colLookupStock.Width = 55;
			// 
			// colLookupCategory
			// 
			this.colLookupCategory.DataPropertyName = "CategoryName";
			this.colLookupCategory.HeaderText = "Loại hàng";
			this.colLookupCategory.Name = "colLookupCategory";
			this.colLookupCategory.ReadOnly = true;
			this.colLookupCategory.Width = 110;
			// 
			// btnAddToCart
			// 
			this.btnAddToCart.BackColor = System.Drawing.Color.FromArgb(22, 101, 52);
			this.btnAddToCart.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btnAddToCart.FlatAppearance.BorderSize = 0;
			this.btnAddToCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnAddToCart.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
			this.btnAddToCart.ForeColor = System.Drawing.Color.White;
			this.btnAddToCart.Location = new System.Drawing.Point(575, 116);
			this.btnAddToCart.Name = "btnAddToCart";
			this.btnAddToCart.Size = new System.Drawing.Size(90, 143);
			this.btnAddToCart.TabIndex = 8;
			this.btnAddToCart.Text = "THÊM VÀO GIỎ";
			this.btnAddToCart.UseVisualStyleBackColor = false;
			this.btnAddToCart.Click += new System.EventHandler(this.btnAddToCart_Click);
			// 
			// lblLookupHint
			// 
			this.lblLookupHint.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
			this.lblLookupHint.ForeColor = System.Drawing.SystemColors.GrayText;
			this.lblLookupHint.Location = new System.Drawing.Point(15, 264);
			this.lblLookupHint.Name = "lblLookupHint";
			this.lblLookupHint.Size = new System.Drawing.Size(650, 17);
			this.lblLookupHint.TabIndex = 9;
			this.lblLookupHint.Text = "Không quét được mã vạch? Nhập tên hoặc chọn loại hàng rồi bấm Tìm hàng — nhấn đúp vào sản phẩm để thêm vào giỏ.";
			// 
			// FormPOS
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
			this.ClientSize = new System.Drawing.Size(1040, 640);
			this.Controls.Add(this.panelRight);
			this.Controls.Add(this.panelLeft);
			this.KeyPreview = true;
			this.Name = "FormPOS";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Quầy Bán Hàng & Thu Ngân (POS)";
			this.Load += new System.EventHandler(this.FormPOS_Load);
			this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormPOS_KeyDown);
			this.panelRight.ResumeLayout(false);
			this.panelRight.PerformLayout();
			this.panelLeft.ResumeLayout(false);
			this.panelLeft.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvProductLookup)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Panel panelRight;
		private System.Windows.Forms.Label lblCustomerPhone;
		private System.Windows.Forms.TextBox txtCustomerPhone;
		private System.Windows.Forms.Label lblCustomerName;
		private System.Windows.Forms.Label lblTotalCaption;
		private System.Windows.Forms.Label lblTotalAmount;
		private System.Windows.Forms.Label lblCashReceived;
		private System.Windows.Forms.TextBox txtCashReceived;
		private System.Windows.Forms.Label lblChangeCaption;
		private System.Windows.Forms.Label lblChange;
		private System.Windows.Forms.Button btnCheckout;
		private System.Windows.Forms.Button btnClearCart;
		private System.Windows.Forms.Panel panelLeft;
		private System.Windows.Forms.Label lblBarcode;
		private System.Windows.Forms.TextBox txtBarcode;
		private System.Windows.Forms.Label lblSearchName;
		private System.Windows.Forms.TextBox txtSearchProductName;
		private System.Windows.Forms.Label lblCategoryFilter;
		private System.Windows.Forms.ComboBox cboCategoryFilter;
		private System.Windows.Forms.Button btnSearchProduct;
		private System.Windows.Forms.DataGridView dgvProductLookup;
		private System.Windows.Forms.DataGridViewTextBoxColumn colLookupBarcode;
		private System.Windows.Forms.DataGridViewTextBoxColumn colLookupProductName;
		private System.Windows.Forms.DataGridViewTextBoxColumn colLookupPrice;
		private System.Windows.Forms.DataGridViewTextBoxColumn colLookupStock;
		private System.Windows.Forms.DataGridViewTextBoxColumn colLookupCategory;
		private System.Windows.Forms.Button btnAddToCart;
		private System.Windows.Forms.Label lblLookupHint;
		private System.Windows.Forms.DataGridView dgvCart;
		private System.Windows.Forms.DataGridViewTextBoxColumn colProductId;
		private System.Windows.Forms.DataGridViewTextBoxColumn colProductName;
		private System.Windows.Forms.DataGridViewTextBoxColumn colUnitPrice;
		private System.Windows.Forms.DataGridViewTextBoxColumn colQuantity;
		private System.Windows.Forms.DataGridViewTextBoxColumn colTotalPrice;
	}
}
