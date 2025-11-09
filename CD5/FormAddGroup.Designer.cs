namespace CD5
{
	partial class FormAddGroup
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
			this.txtMaNhom = new System.Windows.Forms.TextBox();
			this.txtTenNhom = new System.Windows.Forms.TextBox();
			this.txtLoai = new System.Windows.Forms.TextBox();
			this.btnThem = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(87, 27);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(62, 16);
			this.label1.TabIndex = 0;
			this.label1.Text = "Mã nhóm";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(87, 97);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(67, 16);
			this.label2.TabIndex = 0;
			this.label2.Text = "Tên nhóm";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(87, 159);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(33, 16);
			this.label3.TabIndex = 0;
			this.label3.Text = "Loại";
			this.label3.Click += new System.EventHandler(this.label3_Click);
			// 
			// txtMaNhom
			// 
			this.txtMaNhom.Location = new System.Drawing.Point(188, 20);
			this.txtMaNhom.Name = "txtMaNhom";
			this.txtMaNhom.ReadOnly = true;
			this.txtMaNhom.Size = new System.Drawing.Size(307, 22);
			this.txtMaNhom.TabIndex = 1;
			this.txtMaNhom.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
			// 
			// txtTenNhom
			// 
			this.txtTenNhom.Location = new System.Drawing.Point(188, 91);
			this.txtTenNhom.Name = "txtTenNhom";
			this.txtTenNhom.Size = new System.Drawing.Size(307, 22);
			this.txtTenNhom.TabIndex = 0;
			this.txtTenNhom.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
			// 
			// txtLoai
			// 
			this.txtLoai.Location = new System.Drawing.Point(188, 159);
			this.txtLoai.Name = "txtLoai";
			this.txtLoai.Size = new System.Drawing.Size(307, 22);
			this.txtLoai.TabIndex = 1;
			this.txtLoai.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
			// 
			// btnThem
			// 
			this.btnThem.Location = new System.Drawing.Point(325, 230);
			this.btnThem.Name = "btnThem";
			this.btnThem.Size = new System.Drawing.Size(170, 23);
			this.btnThem.TabIndex = 2;
			this.btnThem.Text = "Thêm nhóm món ăn";
			this.btnThem.UseVisualStyleBackColor = true;
			this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
			// 
			// FormAddGroup
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.btnThem);
			this.Controls.Add(this.txtLoai);
			this.Controls.Add(this.txtTenNhom);
			this.Controls.Add(this.txtMaNhom);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Name = "FormAddGroup";
			this.Text = "FormAddGroup";
			this.Load += new System.EventHandler(this.FormAddGroup_Load);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.TextBox txtMaNhom;
		private System.Windows.Forms.TextBox txtTenNhom;
		private System.Windows.Forms.TextBox txtLoai;
		private System.Windows.Forms.Button btnThem;
	}
}