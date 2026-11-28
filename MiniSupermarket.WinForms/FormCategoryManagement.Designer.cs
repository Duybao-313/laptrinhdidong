namespace MiniSupermarket.WinForms
{
	partial class FormCategoryManagement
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
			this.lblId = new System.Windows.Forms.Label();
			this.txtId = new System.Windows.Forms.TextBox();
			this.lblCategoryName = new System.Windows.Forms.Label();
			this.txtCategoryName = new System.Windows.Forms.TextBox();
			this.lblDescription = new System.Windows.Forms.Label();
			this.txtDescription = new System.Windows.Forms.TextBox();
			this.lblKeyword = new System.Windows.Forms.Label();
			this.txtKeyword = new System.Windows.Forms.TextBox();
			this.btnLoad = new System.Windows.Forms.Button();
			this.btnAdd = new System.Windows.Forms.Button();
			this.btnUpdate = new System.Windows.Forms.Button();
			this.btnDelete = new System.Windows.Forms.Button();
			this.btnCustomers = new System.Windows.Forms.Button();
			this.btnSearch = new System.Windows.Forms.Button();
			this.dgvCategories = new System.Windows.Forms.DataGridView();
			this.colCategoryId = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colCategoryName = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
			((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).BeginInit();
			this.SuspendLayout();
			// 
			// lblId
			// 
			this.lblId.AutoSize = true;
			this.lblId.Location = new System.Drawing.Point(20, 25);
			this.lblId.Name = "lblId";
			this.lblId.Size = new System.Drawing.Size(63, 15);
			this.lblId.TabIndex = 0;
			this.lblId.Text = "Mã nhóm:";
			// 
			// txtId
			// 
			this.txtId.Location = new System.Drawing.Point(130, 22);
			this.txtId.Name = "txtId";
			this.txtId.ReadOnly = true;
			this.txtId.Size = new System.Drawing.Size(120, 23);
			this.txtId.TabIndex = 1;
			// 
			// lblCategoryName
			// 
			this.lblCategoryName.AutoSize = true;
			this.lblCategoryName.Location = new System.Drawing.Point(20, 65);
			this.lblCategoryName.Name = "lblCategoryName";
			this.lblCategoryName.Size = new System.Drawing.Size(65, 15);
			this.lblCategoryName.TabIndex = 2;
			this.lblCategoryName.Text = "Tên nhóm:";
			// 
			// txtCategoryName
			// 
			this.txtCategoryName.Location = new System.Drawing.Point(130, 62);
			this.txtCategoryName.Name = "txtCategoryName";
			this.txtCategoryName.Size = new System.Drawing.Size(590, 23);
			this.txtCategoryName.TabIndex = 3;
			// 
			// lblDescription
			// 
			this.lblDescription.AutoSize = true;
			this.lblDescription.Location = new System.Drawing.Point(20, 105);
			this.lblDescription.Name = "lblDescription";
			this.lblDescription.Size = new System.Drawing.Size(46, 15);
			this.lblDescription.TabIndex = 4;
			this.lblDescription.Text = "Mô tả:";
			// 
			// txtDescription
			// 
			this.txtDescription.Location = new System.Drawing.Point(130, 102);
			this.txtDescription.Name = "txtDescription";
			this.txtDescription.Size = new System.Drawing.Size(590, 23);
			this.txtDescription.TabIndex = 5;
			// 
			// lblKeyword
			// 
			this.lblKeyword.AutoSize = true;
			this.lblKeyword.Location = new System.Drawing.Point(330, 25);
			this.lblKeyword.Name = "lblKeyword";
			this.lblKeyword.Size = new System.Drawing.Size(58, 15);
			this.lblKeyword.TabIndex = 6;
			this.lblKeyword.Text = "Từ khóa:";
			// 
			// txtKeyword
			// 
			this.txtKeyword.Location = new System.Drawing.Point(400, 22);
			this.txtKeyword.Name = "txtKeyword";
			this.txtKeyword.Size = new System.Drawing.Size(320, 23);
			this.txtKeyword.TabIndex = 7;
			// 
			// btnSearch
			// 
			this.btnSearch.Location = new System.Drawing.Point(730, 20);
			this.btnSearch.Name = "btnSearch";
			this.btnSearch.Size = new System.Drawing.Size(150, 30);
			this.btnSearch.TabIndex = 8;
			this.btnSearch.Text = "Tìm kiếm";
			this.btnSearch.UseVisualStyleBackColor = true;
			this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
			// 
			// btnLoad
			// 
			this.btnLoad.Location = new System.Drawing.Point(130, 145);
			this.btnLoad.Name = "btnLoad";
			this.btnLoad.Size = new System.Drawing.Size(110, 32);
			this.btnLoad.TabIndex = 9;
			this.btnLoad.Text = "Tải lại";
			this.btnLoad.UseVisualStyleBackColor = true;
			this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
			// 
			// btnAdd
			// 
			this.btnAdd.Location = new System.Drawing.Point(250, 145);
			this.btnAdd.Name = "btnAdd";
			this.btnAdd.Size = new System.Drawing.Size(110, 32);
			this.btnAdd.TabIndex = 10;
			this.btnAdd.Text = "Thêm mới";
			this.btnAdd.UseVisualStyleBackColor = true;
			this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
			// 
			// btnUpdate
			// 
			this.btnUpdate.Location = new System.Drawing.Point(370, 145);
			this.btnUpdate.Name = "btnUpdate";
			this.btnUpdate.Size = new System.Drawing.Size(110, 32);
			this.btnUpdate.TabIndex = 11;
			this.btnUpdate.Text = "Cập nhật";
			this.btnUpdate.UseVisualStyleBackColor = true;
			this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
			// 
			// btnDelete
			// 
			this.btnDelete.Location = new System.Drawing.Point(490, 145);
			this.btnDelete.Name = "btnDelete";
			this.btnDelete.Size = new System.Drawing.Size(110, 32);
			this.btnDelete.TabIndex = 12;
			this.btnDelete.Text = "Xóa";
			this.btnDelete.UseVisualStyleBackColor = true;
			this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
			// 
			// btnCustomers
			// 
			this.btnCustomers.Location = new System.Drawing.Point(610, 145);
			this.btnCustomers.Name = "btnCustomers";
			this.btnCustomers.Size = new System.Drawing.Size(160, 32);
			this.btnCustomers.TabIndex = 13;
			this.btnCustomers.Text = "Quản lý khách hàng";
			this.btnCustomers.UseVisualStyleBackColor = true;
			this.btnCustomers.Click += new System.EventHandler(this.btnCustomers_Click);
			// 
			// dgvCategories
			// 
			this.dgvCategories.AllowUserToAddRows = false;
			this.dgvCategories.AllowUserToDeleteRows = false;
			this.dgvCategories.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
			| System.Windows.Forms.AnchorStyles.Left)
			| System.Windows.Forms.AnchorStyles.Right)));
			this.dgvCategories.AutoGenerateColumns = false;
			this.dgvCategories.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dgvCategories.BackgroundColor = System.Drawing.SystemColors.Window;
			this.dgvCategories.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvCategories.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
			this.colCategoryId,
			this.colCategoryName,
			this.colDescription});
			this.dgvCategories.Location = new System.Drawing.Point(20, 195);
			this.dgvCategories.MultiSelect = false;
			this.dgvCategories.Name = "dgvCategories";
			this.dgvCategories.ReadOnly = true;
			this.dgvCategories.RowHeadersWidth = 51;
			this.dgvCategories.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dgvCategories.Size = new System.Drawing.Size(860, 370);
			this.dgvCategories.TabIndex = 14;
			this.dgvCategories.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCategories_CellClick);
			// 
			// colCategoryId
			// 
			this.colCategoryId.DataPropertyName = "CategoryId";
			this.colCategoryId.HeaderText = "Mã nhóm";
			this.colCategoryId.Name = "CategoryId";
			this.colCategoryId.ReadOnly = true;
			// 
			// colCategoryName
			// 
			this.colCategoryName.DataPropertyName = "CategoryName";
			this.colCategoryName.FillWeight = 150F;
			this.colCategoryName.HeaderText = "Tên nhóm hàng";
			this.colCategoryName.Name = "CategoryName";
			this.colCategoryName.ReadOnly = true;
			// 
			// colDescription
			// 
			this.colDescription.DataPropertyName = "Description";
			this.colDescription.FillWeight = 200F;
			this.colDescription.HeaderText = "Mô tả";
			this.colDescription.Name = "Description";
			this.colDescription.ReadOnly = true;
			// 
			// FormCategoryManagement
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(900, 580);
			this.Controls.Add(this.dgvCategories);
			this.Controls.Add(this.btnCustomers);
			this.Controls.Add(this.btnDelete);
			this.Controls.Add(this.btnUpdate);
			this.Controls.Add(this.btnAdd);
			this.Controls.Add(this.btnLoad);
			this.Controls.Add(this.btnSearch);
			this.Controls.Add(this.txtKeyword);
			this.Controls.Add(this.lblKeyword);
			this.Controls.Add(this.txtDescription);
			this.Controls.Add(this.lblDescription);
			this.Controls.Add(this.txtCategoryName);
			this.Controls.Add(this.lblCategoryName);
			this.Controls.Add(this.txtId);
			this.Controls.Add(this.lblId);
			this.Name = "FormCategoryManagement";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Quản Lý Nhóm Hàng - Mini Supermarket";
			this.Load += new System.EventHandler(this.FormCategoryManagement_Load);
			((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label lblId;
		private System.Windows.Forms.TextBox txtId;
		private System.Windows.Forms.Label lblCategoryName;
		private System.Windows.Forms.TextBox txtCategoryName;
		private System.Windows.Forms.Label lblDescription;
		private System.Windows.Forms.TextBox txtDescription;
		private System.Windows.Forms.Label lblKeyword;
		private System.Windows.Forms.TextBox txtKeyword;
		private System.Windows.Forms.Button btnLoad;
		private System.Windows.Forms.Button btnAdd;
		private System.Windows.Forms.Button btnUpdate;
		private System.Windows.Forms.Button btnDelete;
		private System.Windows.Forms.Button btnCustomers;
		private System.Windows.Forms.Button btnSearch;
		private System.Windows.Forms.DataGridView dgvCategories;
		private System.Windows.Forms.DataGridViewTextBoxColumn colCategoryId;
		private System.Windows.Forms.DataGridViewTextBoxColumn colCategoryName;
		private System.Windows.Forms.DataGridViewTextBoxColumn colDescription;
	}
}
