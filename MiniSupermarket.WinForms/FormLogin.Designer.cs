namespace MiniSupermarket.WinForms
{
	partial class FormLogin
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
			this.lblTitle = new System.Windows.Forms.Label();
			this.lblSubtitle = new System.Windows.Forms.Label();
			this.lblUser = new System.Windows.Forms.Label();
			this.txtUser = new System.Windows.Forms.TextBox();
			this.lblPass = new System.Windows.Forms.Label();
			this.txtPass = new System.Windows.Forms.TextBox();
			this.btnLogin = new System.Windows.Forms.Button();
			this.lblHint = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// lblTitle
			// 
			this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
			this.lblTitle.Location = new System.Drawing.Point(20, 20);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new System.Drawing.Size(400, 30);
			this.lblTitle.TabIndex = 0;
			this.lblTitle.Text = "ĐĂNG NHẬP HỆ THỐNG";
			this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// lblSubtitle
			// 
			this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
			this.lblSubtitle.ForeColor = System.Drawing.SystemColors.GrayText;
			this.lblSubtitle.Location = new System.Drawing.Point(20, 50);
			this.lblSubtitle.Name = "lblSubtitle";
			this.lblSubtitle.Size = new System.Drawing.Size(400, 20);
			this.lblSubtitle.TabIndex = 1;
			this.lblSubtitle.Text = "Mini Supermarket - Quản lý siêu thị mini";
			this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// lblUser
			// 
			this.lblUser.AutoSize = true;
			this.lblUser.Location = new System.Drawing.Point(40, 95);
			this.lblUser.Name = "lblUser";
			this.lblUser.Size = new System.Drawing.Size(60, 15);
			this.lblUser.TabIndex = 2;
			this.lblUser.Text = "Tài khoản:";
			// 
			// txtUser
			// 
			this.txtUser.Location = new System.Drawing.Point(40, 115);
			this.txtUser.Name = "txtUser";
			this.txtUser.Size = new System.Drawing.Size(360, 23);
			this.txtUser.TabIndex = 3;
			// 
			// lblPass
			// 
			this.lblPass.AutoSize = true;
			this.lblPass.Location = new System.Drawing.Point(40, 150);
			this.lblPass.Name = "lblPass";
			this.lblPass.Size = new System.Drawing.Size(60, 15);
			this.lblPass.TabIndex = 4;
			this.lblPass.Text = "Mật khẩu:";
			// 
			// txtPass
			// 
			this.txtPass.Location = new System.Drawing.Point(40, 170);
			this.txtPass.Name = "txtPass";
			this.txtPass.Size = new System.Drawing.Size(360, 23);
			this.txtPass.TabIndex = 5;
			this.txtPass.UseSystemPasswordChar = true;
			// 
			// btnLogin
			// 
			this.btnLogin.Location = new System.Drawing.Point(40, 210);
			this.btnLogin.Name = "btnLogin";
			this.btnLogin.Size = new System.Drawing.Size(360, 40);
			this.btnLogin.TabIndex = 6;
			this.btnLogin.Text = "Đăng nhập hệ thống";
			this.btnLogin.UseVisualStyleBackColor = true;
			this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
			// 
			// lblHint
			// 
			this.lblHint.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
			this.lblHint.ForeColor = System.Drawing.SystemColors.GrayText;
			this.lblHint.Location = new System.Drawing.Point(20, 260);
			this.lblHint.Name = "lblHint";
			this.lblHint.Size = new System.Drawing.Size(400, 20);
			this.lblHint.TabIndex = 7;
			this.lblHint.Text = "Tài khoản mẫu: admin01 | cashier01 | ware01 — mật khẩu: 123456";
			this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// FormLogin
			// 
			this.AcceptButton = this.btnLogin;
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(440, 295);
			this.Controls.Add(this.lblHint);
			this.Controls.Add(this.btnLogin);
			this.Controls.Add(this.txtPass);
			this.Controls.Add(this.lblPass);
			this.Controls.Add(this.txtUser);
			this.Controls.Add(this.lblUser);
			this.Controls.Add(this.lblSubtitle);
			this.Controls.Add(this.lblTitle);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "FormLogin";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Đăng Nhập - Mini Supermarket";
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label lblTitle;
		private System.Windows.Forms.Label lblSubtitle;
		private System.Windows.Forms.Label lblUser;
		private System.Windows.Forms.TextBox txtUser;
		private System.Windows.Forms.Label lblPass;
		private System.Windows.Forms.TextBox txtPass;
		private System.Windows.Forms.Button btnLogin;
		private System.Windows.Forms.Label lblHint;
	}
}
