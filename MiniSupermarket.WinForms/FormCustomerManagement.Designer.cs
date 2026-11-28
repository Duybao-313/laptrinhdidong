namespace MiniSupermarket.WinForms
{
	partial class FormCustomerManagement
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
			this.lblCustomerId = new System.Windows.Forms.Label();
			this.txtCustomerId = new System.Windows.Forms.TextBox();
			this.lblCustomerName = new System.Windows.Forms.Label();
			this.txtCustomerName = new System.Windows.Forms.TextBox();
			this.lblPhoneNumber = new System.Windows.Forms.Label();
			this.txtPhoneNumber = new System.Windows.Forms.TextBox();
			this.lblAddress = new System.Windows.Forms.Label();
			this.txtAddress = new System.Windows.Forms.TextBox();
			this.lblRewardPoints = new System.Windows.Forms.Label();
			this.txtRewardPoints = new System.Windows.Forms.TextBox();
			this.lblMembershipRank = new System.Windows.Forms.Label();
			this.cboMembershipRank = new System.Windows.Forms.ComboBox();
			this.lblKeyword = new System.Windows.Forms.Label();
			this.txtKeyword = new System.Windows.Forms.TextBox();
			this.btnLoad = new System.Windows.Forms.Button();
			this.btnAdd = new System.Windows.Forms.Button();
			this.btnUpdate = new System.Windows.Forms.Button();
			this.btnDelete = new System.Windows.Forms.Button();
			this.btnSearch = new System.Windows.Forms.Button();
			this.dgvCustomers = new System.Windows.Forms.DataGridView();
			this.colCustomerId = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colCustomerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colPhoneNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colRewardPoints = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colMembershipRank = new System.Windows.Forms.DataGridViewTextBoxColumn();
			((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).BeginInit();
			this.SuspendLayout();
			// 
			// lblCustomerId
			// 
			this.lblCustomerId.AutoSize = true;
			this.lblCustomerId.Location = new System.Drawing.Point(20, 27);
			this.lblCustomerId.Name = "lblCustomerId";
			this.lblCustomerId.Size = new System.Drawing.Size(47, 15);
			this.lblCustomerId.TabIndex = 0;
			this.lblCustomerId.Text = "Mã KH:";
			// 
			// txtCustomerId
			// 
			this.txtCustomerId.Location = new System.Drawing.Point(130, 24);
			this.txtCustomerId.Name = "txtCustomerId";
			this.txtCustomerId.ReadOnly = true;
			this.txtCustomerId.Size = new System.Drawing.Size(100, 23);
			this.txtCustomerId.TabIndex = 1;
			// 
			// lblKeyword
			// 
			this.lblKeyword.AutoSize = true;
			this.lblKeyword.Location = new System.Drawing.Point(250, 27);
			this.lblKeyword.Name = "lblKeyword";
			this.lblKeyword.Size = new System.Drawing.Size(58, 15);
			this.lblKeyword.TabIndex = 2;
			this.lblKeyword.Text = "Từ khóa:";
			// 
			// txtKeyword
			// 
			this.txtKeyword.Location = new System.Drawing.Point(330, 24);
			this.txtKeyword.Name = "txtKeyword";
			this.txtKeyword.Size = new System.Drawing.Size(400, 23);
			this.txtKeyword.TabIndex = 3;
			// 
			// btnSearch
			// 
			this.btnSearch.Location = new System.Drawing.Point(750, 22);
			this.btnSearch.Name = "btnSearch";
			this.btnSearch.Size = new System.Drawing.Size(160, 30);
			this.btnSearch.TabIndex = 4;
			this.btnSearch.Text = "Tìm kiếm";
			this.btnSearch.UseVisualStyleBackColor = true;
			this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
			// 
			// lblCustomerName
			// 
			this.lblCustomerName.AutoSize = true;
			this.lblCustomerName.Location = new System.Drawing.Point(20, 67);
			this.lblCustomerName.Name = "lblCustomerName";
			this.lblCustomerName.Size = new System.Drawing.Size(61, 15);
			this.lblCustomerName.TabIndex = 5;
			this.lblCustomerName.Text = "Họ và tên:";
			// 
			// txtCustomerName
			// 
			this.txtCustomerName.Location = new System.Drawing.Point(130, 64);
			this.txtCustomerName.Name = "txtCustomerName";
			this.txtCustomerName.Size = new System.Drawing.Size(780, 23);
			this.txtCustomerName.TabIndex = 6;
			// 
			// lblPhoneNumber
			// 
			this.lblPhoneNumber.AutoSize = true;
			this.lblPhoneNumber.Location = new System.Drawing.Point(20, 107);
			this.lblPhoneNumber.Name = "lblPhoneNumber";
			this.lblPhoneNumber.Size = new System.Drawing.Size(65, 15);
			this.lblPhoneNumber.TabIndex = 7;
			this.lblPhoneNumber.Text = "Điện thoại:";
			// 
			// txtPhoneNumber
			// 
			this.txtPhoneNumber.Location = new System.Drawing.Point(130, 104);
			this.txtPhoneNumber.Name = "txtPhoneNumber";
			this.txtPhoneNumber.Size = new System.Drawing.Size(300, 23);
			this.txtPhoneNumber.TabIndex = 8;
			// 
			// lblAddress
			// 
			this.lblAddress.AutoSize = true;
			this.lblAddress.Location = new System.Drawing.Point(20, 147);
			this.lblAddress.Name = "lblAddress";
			this.lblAddress.Size = new System.Drawing.Size(46, 15);
			this.lblAddress.TabIndex = 9;
			this.lblAddress.Text = "Địa chỉ:";
			// 
			// txtAddress
			// 
			this.txtAddress.Location = new System.Drawing.Point(130, 144);
			this.txtAddress.Name = "txtAddress";
			this.txtAddress.Size = new System.Drawing.Size(780, 23);
			this.txtAddress.TabIndex = 10;
			// 
			// lblRewardPoints
			// 
			this.lblRewardPoints.AutoSize = true;
			this.lblRewardPoints.Location = new System.Drawing.Point(20, 187);
			this.lblRewardPoints.Name = "lblRewardPoints";
			this.lblRewardPoints.Size = new System.Drawing.Size(80, 15);
			this.lblRewardPoints.TabIndex = 11;
			this.lblRewardPoints.Text = "Điểm tích lũy:";
			// 
			// txtRewardPoints
			// 
			this.txtRewardPoints.Location = new System.Drawing.Point(130, 184);
			this.txtRewardPoints.Name = "txtRewardPoints";
			this.txtRewardPoints.Size = new System.Drawing.Size(120, 23);
			this.txtRewardPoints.TabIndex = 12;
			this.txtRewardPoints.Text = "0";
			// 
			// lblMembershipRank
			// 
			this.lblMembershipRank.AutoSize = true;
			this.lblMembershipRank.Location = new System.Drawing.Point(290, 187);
			this.lblMembershipRank.Name = "lblMembershipRank";
			this.lblMembershipRank.Size = new System.Drawing.Size(54, 15);
			this.lblMembershipRank.TabIndex = 13;
			this.lblMembershipRank.Text = "Hạng thẻ:";
			// 
			// cboMembershipRank
			// 
			this.cboMembershipRank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboMembershipRank.FormattingEnabled = true;
			this.cboMembershipRank.Items.AddRange(new object[] {
			"Chuẩn",
			"Bạc",
			"Vàng",
			"Bạch Kim"});
			this.cboMembershipRank.Location = new System.Drawing.Point(360, 184);
			this.cboMembershipRank.Name = "cboMembershipRank";
			this.cboMembershipRank.Size = new System.Drawing.Size(160, 23);
			this.cboMembershipRank.TabIndex = 14;
			// 
			// btnLoad
			// 
			this.btnLoad.Location = new System.Drawing.Point(130, 222);
			this.btnLoad.Name = "btnLoad";
			this.btnLoad.Size = new System.Drawing.Size(110, 32);
			this.btnLoad.TabIndex = 15;
			this.btnLoad.Text = "Tải lại";
			this.btnLoad.UseVisualStyleBackColor = true;
			this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
			// 
			// btnAdd
			// 
			this.btnAdd.Location = new System.Drawing.Point(250, 222);
			this.btnAdd.Name = "btnAdd";
			this.btnAdd.Size = new System.Drawing.Size(110, 32);
			this.btnAdd.TabIndex = 16;
			this.btnAdd.Text = "Thêm mới";
			this.btnAdd.UseVisualStyleBackColor = true;
			this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
			// 
			// btnUpdate
			// 
			this.btnUpdate.Location = new System.Drawing.Point(370, 222);
			this.btnUpdate.Name = "btnUpdate";
			this.btnUpdate.Size = new System.Drawing.Size(110, 32);
			this.btnUpdate.TabIndex = 17;
			this.btnUpdate.Text = "Cập nhật";
			this.btnUpdate.UseVisualStyleBackColor = true;
			this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
			// 
			// btnDelete
			// 
			this.btnDelete.Location = new System.Drawing.Point(490, 222);
			this.btnDelete.Name = "btnDelete";
			this.btnDelete.Size = new System.Drawing.Size(110, 32);
			this.btnDelete.TabIndex = 18;
			this.btnDelete.Text = "Xóa";
			this.btnDelete.UseVisualStyleBackColor = true;
			this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
			// 
			// dgvCustomers
			// 
			this.dgvCustomers.AllowUserToAddRows = false;
			this.dgvCustomers.AllowUserToDeleteRows = false;
			this.dgvCustomers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
			| System.Windows.Forms.AnchorStyles.Left)
			| System.Windows.Forms.AnchorStyles.Right)));
			this.dgvCustomers.AutoGenerateColumns = false;
			this.dgvCustomers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dgvCustomers.BackgroundColor = System.Drawing.SystemColors.Window;
			this.dgvCustomers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvCustomers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
			this.colCustomerId,
			this.colCustomerName,
			this.colPhoneNumber,
			this.colAddress,
			this.colRewardPoints,
			this.colMembershipRank});
			this.dgvCustomers.Location = new System.Drawing.Point(20, 272);
			this.dgvCustomers.MultiSelect = false;
			this.dgvCustomers.Name = "dgvCustomers";
			this.dgvCustomers.ReadOnly = true;
			this.dgvCustomers.RowHeadersWidth = 51;
			this.dgvCustomers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dgvCustomers.Size = new System.Drawing.Size(890, 330);
			this.dgvCustomers.TabIndex = 19;
			this.dgvCustomers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCustomers_CellClick);
			// 
			// colCustomerId
			// 
			this.colCustomerId.DataPropertyName = "CustomerId";
			this.colCustomerId.FillWeight = 55F;
			this.colCustomerId.HeaderText = "Mã KH";
			this.colCustomerId.Name = "CustomerId";
			this.colCustomerId.ReadOnly = true;
			// 
			// colCustomerName
			// 
			this.colCustomerName.DataPropertyName = "CustomerName";
			this.colCustomerName.FillWeight = 140F;
			this.colCustomerName.HeaderText = "Họ và tên";
			this.colCustomerName.Name = "CustomerName";
			this.colCustomerName.ReadOnly = true;
			// 
			// colPhoneNumber
			// 
			this.colPhoneNumber.DataPropertyName = "PhoneNumber";
			this.colPhoneNumber.FillWeight = 100F;
			this.colPhoneNumber.HeaderText = "Điện thoại";
			this.colPhoneNumber.Name = "PhoneNumber";
			this.colPhoneNumber.ReadOnly = true;
			// 
			// colAddress
			// 
			this.colAddress.DataPropertyName = "Address";
			this.colAddress.FillWeight = 180F;
			this.colAddress.HeaderText = "Địa chỉ";
			this.colAddress.Name = "Address";
			this.colAddress.ReadOnly = true;
			// 
			// colRewardPoints
			// 
			this.colRewardPoints.DataPropertyName = "RewardPoints";
			this.colRewardPoints.FillWeight = 60F;
			this.colRewardPoints.HeaderText = "Điểm tích lũy";
			this.colRewardPoints.Name = "RewardPoints";
			this.colRewardPoints.ReadOnly = true;
			// 
			// colMembershipRank
			// 
			this.colMembershipRank.DataPropertyName = "MembershipRank";
			this.colMembershipRank.FillWeight = 85F;
			this.colMembershipRank.HeaderText = "Hạng thẻ";
			this.colMembershipRank.Name = "MembershipRank";
			this.colMembershipRank.ReadOnly = true;
			// 
			// FormCustomerManagement
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(930, 630);
			this.Controls.Add(this.dgvCustomers);
			this.Controls.Add(this.btnDelete);
			this.Controls.Add(this.btnUpdate);
			this.Controls.Add(this.btnAdd);
			this.Controls.Add(this.btnLoad);
			this.Controls.Add(this.cboMembershipRank);
			this.Controls.Add(this.lblMembershipRank);
			this.Controls.Add(this.txtRewardPoints);
			this.Controls.Add(this.lblRewardPoints);
			this.Controls.Add(this.txtAddress);
			this.Controls.Add(this.lblAddress);
			this.Controls.Add(this.txtPhoneNumber);
			this.Controls.Add(this.lblPhoneNumber);
			this.Controls.Add(this.txtCustomerName);
			this.Controls.Add(this.lblCustomerName);
			this.Controls.Add(this.btnSearch);
			this.Controls.Add(this.txtKeyword);
			this.Controls.Add(this.lblKeyword);
			this.Controls.Add(this.txtCustomerId);
			this.Controls.Add(this.lblCustomerId);
			this.Name = "FormCustomerManagement";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Quản Lý Khách Hàng - Mini Supermarket";
			this.Load += new System.EventHandler(this.FormCustomerManagement_Load);
			((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label lblCustomerId;
		private System.Windows.Forms.TextBox txtCustomerId;
		private System.Windows.Forms.Label lblCustomerName;
		private System.Windows.Forms.TextBox txtCustomerName;
		private System.Windows.Forms.Label lblPhoneNumber;
		private System.Windows.Forms.TextBox txtPhoneNumber;
		private System.Windows.Forms.Label lblAddress;
		private System.Windows.Forms.TextBox txtAddress;
		private System.Windows.Forms.Label lblRewardPoints;
		private System.Windows.Forms.TextBox txtRewardPoints;
		private System.Windows.Forms.Label lblMembershipRank;
		private System.Windows.Forms.ComboBox cboMembershipRank;
		private System.Windows.Forms.Label lblKeyword;
		private System.Windows.Forms.TextBox txtKeyword;
		private System.Windows.Forms.Button btnLoad;
		private System.Windows.Forms.Button btnAdd;
		private System.Windows.Forms.Button btnUpdate;
		private System.Windows.Forms.Button btnDelete;
		private System.Windows.Forms.Button btnSearch;
		private System.Windows.Forms.DataGridView dgvCustomers;
		private System.Windows.Forms.DataGridViewTextBoxColumn colCustomerId;
		private System.Windows.Forms.DataGridViewTextBoxColumn colCustomerName;
		private System.Windows.Forms.DataGridViewTextBoxColumn colPhoneNumber;
		private System.Windows.Forms.DataGridViewTextBoxColumn colAddress;
		private System.Windows.Forms.DataGridViewTextBoxColumn colRewardPoints;
		private System.Windows.Forms.DataGridViewTextBoxColumn colMembershipRank;
	}
}
