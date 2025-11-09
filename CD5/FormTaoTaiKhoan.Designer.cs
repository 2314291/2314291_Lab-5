namespace CD5
{
	partial class FormTaoTaiKhoan
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.txtTenTaiKhoan = new System.Windows.Forms.TextBox();
			this.txtMatKhau = new System.Windows.Forms.TextBox();
			this.txtEmail = new System.Windows.Forms.TextBox();
			this.cbbVaiTro = new System.Windows.Forms.ComboBox();
			this.btnThemVaiTro = new System.Windows.Forms.Button();
			this.btnThem = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(56, 31);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(118, 16);
			this.label1.TabIndex = 0;
			this.label1.Text = "Nhập tên tài khoản";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(56, 76);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(97, 16);
			this.label2.TabIndex = 0;
			this.label2.Text = "Nhập mật khẩu";
			this.label2.Click += new System.EventHandler(this.label2_Click);
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(56, 120);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(77, 16);
			this.label3.TabIndex = 0;
			this.label3.Text = "Nhập Email";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(56, 170);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(82, 16);
			this.label4.TabIndex = 0;
			this.label4.Text = "Nhập vai trò ";
			// 
			// txtTenTaiKhoan
			// 
			this.txtTenTaiKhoan.Location = new System.Drawing.Point(215, 24);
			this.txtTenTaiKhoan.Name = "txtTenTaiKhoan";
			this.txtTenTaiKhoan.Size = new System.Drawing.Size(278, 22);
			this.txtTenTaiKhoan.TabIndex = 1;
			// 
			// txtMatKhau
			// 
			this.txtMatKhau.Location = new System.Drawing.Point(215, 70);
			this.txtMatKhau.Name = "txtMatKhau";
			this.txtMatKhau.Size = new System.Drawing.Size(278, 22);
			this.txtMatKhau.TabIndex = 1;
			// 
			// txtEmail
			// 
			this.txtEmail.Location = new System.Drawing.Point(215, 114);
			this.txtEmail.Name = "txtEmail";
			this.txtEmail.Size = new System.Drawing.Size(278, 22);
			this.txtEmail.TabIndex = 1;
			// 
			// cbbVaiTro
			// 
			this.cbbVaiTro.FormattingEnabled = true;
			this.cbbVaiTro.Items.AddRange(new object[] {
            "Quản lý",
            "Nhân viên"});
			this.cbbVaiTro.Location = new System.Drawing.Point(215, 161);
			this.cbbVaiTro.Name = "cbbVaiTro";
			this.cbbVaiTro.Size = new System.Drawing.Size(135, 24);
			this.cbbVaiTro.TabIndex = 2;
			// 
			// btnThemVaiTro
			// 
			this.btnThemVaiTro.Location = new System.Drawing.Point(361, 163);
			this.btnThemVaiTro.Name = "btnThemVaiTro";
			this.btnThemVaiTro.Size = new System.Drawing.Size(132, 23);
			this.btnThemVaiTro.TabIndex = 3;
			this.btnThemVaiTro.Text = "Thêm mới";
			this.btnThemVaiTro.UseVisualStyleBackColor = true;
			this.btnThemVaiTro.Click += new System.EventHandler(this.btnThemVaiTro_Click);
			// 
			// btnThem
			// 
			this.btnThem.Location = new System.Drawing.Point(215, 218);
			this.btnThem.Name = "btnThem";
			this.btnThem.Size = new System.Drawing.Size(75, 26);
			this.btnThem.TabIndex = 4;
			this.btnThem.Text = "Thêm";
			this.btnThem.UseVisualStyleBackColor = true;
			this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
			// 
			// FormTaoTaiKhoan
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.btnThem);
			this.Controls.Add(this.btnThemVaiTro);
			this.Controls.Add(this.cbbVaiTro);
			this.Controls.Add(this.txtEmail);
			this.Controls.Add(this.txtMatKhau);
			this.Controls.Add(this.txtTenTaiKhoan);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Name = "FormTaoTaiKhoan";
			this.Text = "FormTaoTaiKhoan";
			this.Load += new System.EventHandler(this.FormTaoTaiKhoan_Load);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.TextBox txtTenTaiKhoan;
		private System.Windows.Forms.TextBox txtMatKhau;
		private System.Windows.Forms.TextBox txtEmail;
		private System.Windows.Forms.ComboBox cbbVaiTro;
		private System.Windows.Forms.Button btnThemVaiTro;
		private System.Windows.Forms.Button btnThem;
	}
}