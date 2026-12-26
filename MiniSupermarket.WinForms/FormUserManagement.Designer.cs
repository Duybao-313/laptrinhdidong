namespace MiniSupermarket.WinForms
{
	partial class FormUserManagement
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
			this.panelInputs = new System.Windows.Forms.Panel();
			this.lblUsername = new System.Windows.Forms.Label();
			this.txtUsername = new System.Windows.Forms.TextBox();
			this.lblFullName = new System.Windows.Forms.Label();
			this.txtFullName = new System.Windows.Forms.TextBox();
			this.lblPassword = new System.Windows.Forms.Label();
			this.txtPassword = new System.Windows.Forms.TextBox();
			this.lblRole = new System.Windows.Forms.Label();
			this.cboRole = new System.Windows.Forms.ComboBox();
			this.lblSelectedUser = new System.Windows.Forms.Label();
			this.btnAddUser = new System.Windows.Forms.Button();
			this.btnResetPassword = new System.Windows.Forms.Button();
			this.btnToggleLock = new System.Windows.Forms.Button();
			this.btnLoadUsers = new System.Windows.Forms.Button();
			this.lblNote = new System.Windows.Forms.Label();
			this.dgvUsers = new System.Windows.Forms.DataGridView();
			this.colUserId = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colUsername = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colRole = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.panelInputs.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
			this.SuspendLayout();
			// 
			// panelInputs
			// 
			this.panelInputs.BackColor = System.Drawing.Color.White;
			this.panelInputs.Controls.Add(this.lblUsername);
			this.panelInputs.Controls.Add(this.txtUsername);
			this.panelInputs.Controls.Add(this.lblFullName);
			this.panelInputs.Controls.Add(this.txtFullName);
			this.panelInputs.Controls.Add(this.lblPassword);
			this.panelInputs.Controls.Add(this.txtPassword);
			this.panelInputs.Controls.Add(this.lblRole);
			this.panelInputs.Controls.Add(this.cboRole);
			this.panelInputs.Controls.Add(this.lblSelectedUser);
			this.panelInputs.Controls.Add(this.btnAddUser);
			this.panelInputs.Controls.Add(this.btnResetPassword);
			this.panelInputs.Controls.Add(this.btnToggleLock);
			this.panelInputs.Controls.Add(this.btnLoadUsers);
			this.panelInputs.Controls.Add(this.lblNote);
			this.panelInputs.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelInputs.Location = new System.Drawing.Point(0, 0);
			this.panelInputs.Name = "panelInputs";
			this.panelInputs.Size = new System.Drawing.Size(1000, 180);
			this.panelInputs.TabIndex = 0;
			// 
			// lblUsername
			// 
			this.lblUsername.AutoSize = true;
			this.lblUsername.Location = new System.Drawing.Point(20, 25);
			this.lblUsername.Name = "lblUsername";
			this.lblUsername.Size = new System.Drawing.Size(84, 15);
			this.lblUsername.TabIndex = 0;
			this.lblUsername.Text = "Tên đăng nhập:";
			// 
			// txtUsername
			// 
			this.txtUsername.Location = new System.Drawing.Point(125, 22);
			this.txtUsername.Name = "txtUsername";
			this.txtUsername.Size = new System.Drawing.Size(190, 23);
			this.txtUsername.TabIndex = 1;
			// 
			// lblFullName
			// 
			this.lblFullName.AutoSize = true;
			this.lblFullName.Location = new System.Drawing.Point(335, 25);
			this.lblFullName.Name = "lblFullName";
			this.lblFullName.Size = new System.Drawing.Size(59, 15);
			this.lblFullName.TabIndex = 2;
			this.lblFullName.Text = "Họ và tên:";
			// 
			// txtFullName
			// 
			this.txtFullName.Location = new System.Drawing.Point(405, 22);
			this.txtFullName.Name = "txtFullName";
			this.txtFullName.Size = new System.Drawing.Size(280, 23);
			this.txtFullName.TabIndex = 3;
			// 
			// lblPassword
			// 
			this.lblPassword.AutoSize = true;
			this.lblPassword.Location = new System.Drawing.Point(705, 25);
			this.lblPassword.Name = "lblPassword";
			this.lblPassword.Size = new System.Drawing.Size(60, 15);
			this.lblPassword.TabIndex = 4;
			this.lblPassword.Text = "Mật khẩu:";
			// 
			// txtPassword
			// 
			this.txtPassword.Location = new System.Drawing.Point(780, 22);
			this.txtPassword.Name = "txtPassword";
			this.txtPassword.Size = new System.Drawing.Size(190, 23);
			this.txtPassword.TabIndex = 5;
			this.txtPassword.UseSystemPasswordChar = true;
			// 
			// lblRole
			// 
			this.lblRole.AutoSize = true;
			this.lblRole.Location = new System.Drawing.Point(20, 70);
			this.lblRole.Name = "lblRole";
			this.lblRole.Size = new System.Drawing.Size(42, 15);
			this.lblRole.TabIndex = 6;
			this.lblRole.Text = "Vai trò:";
			// 
			// cboRole
			// 
			this.cboRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboRole.FormattingEnabled = true;
			this.cboRole.Items.AddRange(new object[] {
			"Admin",
			"Cashier",
			"Warehouse"});
			this.cboRole.Location = new System.Drawing.Point(125, 67);
			this.cboRole.Name = "cboRole";
			this.cboRole.Size = new System.Drawing.Size(190, 23);
			this.cboRole.TabIndex = 7;
			// 
			// lblSelectedUser
			// 
			this.lblSelectedUser.AutoSize = true;
			this.lblSelectedUser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
			this.lblSelectedUser.ForeColor = System.Drawing.Color.FromArgb(41, 100, 180);
			this.lblSelectedUser.Location = new System.Drawing.Point(335, 70);
			this.lblSelectedUser.Name = "lblSelectedUser";
			this.lblSelectedUser.Size = new System.Drawing.Size(138, 17);
			this.lblSelectedUser.TabIndex = 8;
			this.lblSelectedUser.Text = "Chưa chọn tài khoản";
			// 
			// btnAddUser
			// 
			this.btnAddUser.Location = new System.Drawing.Point(20, 112);
			this.btnAddUser.Name = "btnAddUser";
			this.btnAddUser.Size = new System.Drawing.Size(165, 42);
			this.btnAddUser.TabIndex = 9;
			this.btnAddUser.Text = "Thêm tài khoản";
			this.btnAddUser.UseVisualStyleBackColor = true;
			this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
			// 
			// btnResetPassword
			// 
			this.btnResetPassword.Location = new System.Drawing.Point(200, 112);
			this.btnResetPassword.Name = "btnResetPassword";
			this.btnResetPassword.Size = new System.Drawing.Size(190, 42);
			this.btnResetPassword.TabIndex = 10;
			this.btnResetPassword.Text = "Đặt lại mật khẩu";
			this.btnResetPassword.UseVisualStyleBackColor = true;
			this.btnResetPassword.Click += new System.EventHandler(this.btnResetPassword_Click);
			// 
			// btnToggleLock
			// 
			this.btnToggleLock.Location = new System.Drawing.Point(405, 112);
			this.btnToggleLock.Name = "btnToggleLock";
			this.btnToggleLock.Size = new System.Drawing.Size(175, 42);
			this.btnToggleLock.TabIndex = 11;
			this.btnToggleLock.Text = "Khóa / Mở khóa";
			this.btnToggleLock.UseVisualStyleBackColor = true;
			this.btnToggleLock.Click += new System.EventHandler(this.btnToggleLock_Click);
			// 
			// btnLoadUsers
			// 
			this.btnLoadUsers.Location = new System.Drawing.Point(595, 112);
			this.btnLoadUsers.Name = "btnLoadUsers";
			this.btnLoadUsers.Size = new System.Drawing.Size(130, 42);
			this.btnLoadUsers.TabIndex = 12;
			this.btnLoadUsers.Text = "Tải lại";
			this.btnLoadUsers.UseVisualStyleBackColor = true;
			this.btnLoadUsers.Click += new System.EventHandler(this.btnLoadUsers_Click);
			// 
			// lblNote
			// 
			this.lblNote.AutoSize = true;
			this.lblNote.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
			this.lblNote.ForeColor = System.Drawing.SystemColors.GrayText;
			this.lblNote.Location = new System.Drawing.Point(742, 126);
			this.lblNote.Name = "lblNote";
			this.lblNote.Size = new System.Drawing.Size(222, 14);
			this.lblNote.TabIndex = 13;
			this.lblNote.Text = "Mật khẩu mặc định khi đặt lại: 123456";
			// 
			// dgvUsers
			// 
			this.dgvUsers.AllowUserToAddRows = false;
			this.dgvUsers.AllowUserToDeleteRows = false;
			this.dgvUsers.AutoGenerateColumns = false;
			this.dgvUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dgvUsers.BackgroundColor = System.Drawing.Color.White;
			this.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvUsers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
			this.colUserId,
			this.colUsername,
			this.colFullName,
			this.colRole,
			this.colStatus});
			this.dgvUsers.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvUsers.Location = new System.Drawing.Point(0, 180);
			this.dgvUsers.MultiSelect = false;
			this.dgvUsers.Name = "dgvUsers";
			this.dgvUsers.ReadOnly = true;
			this.dgvUsers.RowHeadersVisible = false;
			this.dgvUsers.RowHeadersWidth = 51;
			this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dgvUsers.Size = new System.Drawing.Size(1000, 440);
			this.dgvUsers.TabIndex = 1;
			this.dgvUsers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUsers_CellClick);
			// 
			// colUserId
			// 
			this.colUserId.DataPropertyName = "UserId";
			this.colUserId.FillWeight = 45F;
			this.colUserId.HeaderText = "Mã NV";
			this.colUserId.Name = "colUserId";
			this.colUserId.ReadOnly = true;
			// 
			// colUsername
			// 
			this.colUsername.DataPropertyName = "Username";
			this.colUsername.FillWeight = 90F;
			this.colUsername.HeaderText = "Tài khoản";
			this.colUsername.Name = "colUsername";
			this.colUsername.ReadOnly = true;
			// 
			// colFullName
			// 
			this.colFullName.DataPropertyName = "FullName";
			this.colFullName.FillWeight = 150F;
			this.colFullName.HeaderText = "Họ và tên";
			this.colFullName.Name = "colFullName";
			this.colFullName.ReadOnly = true;
			// 
			// colRole
			// 
			this.colRole.DataPropertyName = "Role";
			this.colRole.FillWeight = 70F;
			this.colRole.HeaderText = "Vai trò";
			this.colRole.Name = "colRole";
			this.colRole.ReadOnly = true;
			// 
			// colStatus
			// 
			this.colStatus.DataPropertyName = "StatusText";
			this.colStatus.FillWeight = 100F;
			this.colStatus.HeaderText = "Trạng thái hoạt động";
			this.colStatus.Name = "colStatus";
			this.colStatus.ReadOnly = true;
			// 
			// FormUserManagement
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
			this.ClientSize = new System.Drawing.Size(1000, 620);
			this.Controls.Add(this.dgvUsers);
			this.Controls.Add(this.panelInputs);
			this.Name = "FormUserManagement";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Quản Trị Tài Khoản & Phân Quyền";
			this.Load += new System.EventHandler(this.FormUserManagement_Load);
			this.panelInputs.ResumeLayout(false);
			this.panelInputs.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Panel panelInputs;
		private System.Windows.Forms.Label lblUsername;
		private System.Windows.Forms.TextBox txtUsername;
		private System.Windows.Forms.Label lblFullName;
		private System.Windows.Forms.TextBox txtFullName;
		private System.Windows.Forms.Label lblPassword;
		private System.Windows.Forms.TextBox txtPassword;
		private System.Windows.Forms.Label lblRole;
		private System.Windows.Forms.ComboBox cboRole;
		private System.Windows.Forms.Label lblSelectedUser;
		private System.Windows.Forms.Button btnAddUser;
		private System.Windows.Forms.Button btnResetPassword;
		private System.Windows.Forms.Button btnToggleLock;
		private System.Windows.Forms.Button btnLoadUsers;
		private System.Windows.Forms.Label lblNote;
		private System.Windows.Forms.DataGridView dgvUsers;
		private System.Windows.Forms.DataGridViewTextBoxColumn colUserId;
		private System.Windows.Forms.DataGridViewTextBoxColumn colUsername;
		private System.Windows.Forms.DataGridViewTextBoxColumn colFullName;
		private System.Windows.Forms.DataGridViewTextBoxColumn colRole;
		private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
	}
}
