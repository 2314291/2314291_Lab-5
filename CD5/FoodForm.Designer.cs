namespace CD5
{
    partial class FoodForm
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
			this.components = new System.ComponentModel.Container();
			this.cbbCategory = new System.Windows.Forms.ComboBox();
			this.label1 = new System.Windows.Forms.Label();
			this.dgvFoodList = new System.Windows.Forms.DataGridView();
			this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ctmFoodList = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.ctmTinhSL = new System.Windows.Forms.ToolStripMenuItem();
			this.ctmSeperator = new System.Windows.Forms.ToolStripMenuItem();
			this.tmsThem = new System.Windows.Forms.ToolStripMenuItem();
			this.ctmCapNhat = new System.Windows.Forms.ToolStripMenuItem();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.lblQuantity = new System.Windows.Forms.Label();
			this.lblCatName = new System.Windows.Forms.Label();
			this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.label4 = new System.Windows.Forms.Label();
			this.txtSearchByName = new System.Windows.Forms.TextBox();
			this.btnXem = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)(this.dgvFoodList)).BeginInit();
			this.ctmFoodList.SuspendLayout();
			this.SuspendLayout();
			// 
			// cbbCategory
			// 
			this.cbbCategory.FormattingEnabled = true;
			this.cbbCategory.Location = new System.Drawing.Point(244, 73);
			this.cbbCategory.Margin = new System.Windows.Forms.Padding(4);
			this.cbbCategory.Name = "cbbCategory";
			this.cbbCategory.Size = new System.Drawing.Size(155, 24);
			this.cbbCategory.TabIndex = 0;
			this.cbbCategory.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(16, 70);
			this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(200, 25);
			this.label1.TabIndex = 1;
			this.label1.Text = "Chọn nhóm thức ăn";
			// 
			// dgvFoodList
			// 
			this.dgvFoodList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvFoodList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5,
            this.Column6});
			this.dgvFoodList.ContextMenuStrip = this.ctmFoodList;
			this.dgvFoodList.Location = new System.Drawing.Point(4, 117);
			this.dgvFoodList.Margin = new System.Windows.Forms.Padding(4);
			this.dgvFoodList.Name = "dgvFoodList";
			this.dgvFoodList.RowHeadersWidth = 51;
			this.dgvFoodList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dgvFoodList.Size = new System.Drawing.Size(1050, 345);
			this.dgvFoodList.TabIndex = 2;
			// 
			// Column1
			// 
			this.Column1.DataPropertyName = "MaMon";
			this.Column1.HeaderText = "Mã món ăn";
			this.Column1.MinimumWidth = 6;
			this.Column1.Name = "Column1";
			this.Column1.Width = 125;
			// 
			// Column2
			// 
			this.Column2.DataPropertyName = "Ten";
			this.Column2.HeaderText = "Tên món ăn";
			this.Column2.MinimumWidth = 6;
			this.Column2.Name = "Column2";
			this.Column2.Width = 125;
			// 
			// Column3
			// 
			this.Column3.DataPropertyName = "DVT";
			this.Column3.HeaderText = "Đơn vị tính";
			this.Column3.MinimumWidth = 6;
			this.Column3.Name = "Column3";
			this.Column3.Width = 125;
			// 
			// Column4
			// 
			this.Column4.DataPropertyName = "ID";
			this.Column4.HeaderText = "Mã nhóm món ăn";
			this.Column4.MinimumWidth = 6;
			this.Column4.Name = "Column4";
			this.Column4.Width = 125;
			// 
			// Column5
			// 
			this.Column5.DataPropertyName = "DonGia";
			this.Column5.HeaderText = "Đơn giá";
			this.Column5.MinimumWidth = 6;
			this.Column5.Name = "Column5";
			this.Column5.Width = 125;
			// 
			// Column6
			// 
			this.Column6.DataPropertyName = "GhiChu";
			this.Column6.HeaderText = "Ghi chú";
			this.Column6.MinimumWidth = 6;
			this.Column6.Name = "Column6";
			this.Column6.Width = 125;
			// 
			// ctmFoodList
			// 
			this.ctmFoodList.ImageScalingSize = new System.Drawing.Size(20, 20);
			this.ctmFoodList.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ctmTinhSL,
            this.ctmSeperator,
            this.tmsThem,
            this.ctmCapNhat});
			this.ctmFoodList.Name = "contextMenuStrip2";
			this.ctmFoodList.Size = new System.Drawing.Size(219, 100);
			// 
			// ctmTinhSL
			// 
			this.ctmTinhSL.Name = "ctmTinhSL";
			this.ctmTinhSL.Size = new System.Drawing.Size(218, 24);
			this.ctmTinhSL.Text = "Tính số lượng đã bán";
			this.ctmTinhSL.Click += new System.EventHandler(this.ctmTinhSL_Click);
			// 
			// ctmSeperator
			// 
			this.ctmSeperator.Name = "ctmSeperator";
			this.ctmSeperator.Size = new System.Drawing.Size(218, 24);
			this.ctmSeperator.Text = "------------------";
			this.ctmSeperator.Click += new System.EventHandler(this.ctmSeperator_Click);
			// 
			// tmsThem
			// 
			this.tmsThem.Name = "tmsThem";
			this.tmsThem.Size = new System.Drawing.Size(218, 24);
			this.tmsThem.Text = "Thêm món ăn mới";
			this.tmsThem.Click += new System.EventHandler(this.tmsThem_Click);
			// 
			// ctmCapNhat
			// 
			this.ctmCapNhat.Name = "ctmCapNhat";
			this.ctmCapNhat.Size = new System.Drawing.Size(218, 24);
			this.ctmCapNhat.Text = "Cập nhật món ăn";
			this.ctmCapNhat.Click += new System.EventHandler(this.ctmCapNhat_Click);
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.Location = new System.Drawing.Point(-1, 501);
			this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(99, 25);
			this.label2.TabIndex = 1;
			this.label2.Text = "Có tất cả";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.Location = new System.Drawing.Point(307, 501);
			this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(202, 25);
			this.label3.TabIndex = 1;
			this.label3.Text = "Món ăn thuộc nhóm";
			// 
			// lblQuantity
			// 
			this.lblQuantity.AutoSize = true;
			this.lblQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblQuantity.Location = new System.Drawing.Point(127, 501);
			this.lblQuantity.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblQuantity.Name = "lblQuantity";
			this.lblQuantity.Size = new System.Drawing.Size(30, 25);
			this.lblQuantity.TabIndex = 1;
			this.lblQuantity.Text = "...";
			// 
			// lblCatName
			// 
			this.lblCatName.AutoSize = true;
			this.lblCatName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblCatName.Location = new System.Drawing.Point(537, 501);
			this.lblCatName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblCatName.Name = "lblCatName";
			this.lblCatName.Size = new System.Drawing.Size(30, 25);
			this.lblCatName.TabIndex = 1;
			this.lblCatName.Text = "...";
			// 
			// contextMenuStrip1
			// 
			this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.Location = new System.Drawing.Point(496, 69);
			this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(183, 25);
			this.label4.TabIndex = 1;
			this.label4.Text = "Tìm kiếm theo tên\r\n";
			// 
			// txtSearchByName
			// 
			this.txtSearchByName.Location = new System.Drawing.Point(717, 73);
			this.txtSearchByName.Name = "txtSearchByName";
			this.txtSearchByName.Size = new System.Drawing.Size(213, 22);
			this.txtSearchByName.TabIndex = 3;
			this.txtSearchByName.TextChanged += new System.EventHandler(this.txtSearchByName_TextChanged);
			// 
			// btnXem
			// 
			this.btnXem.Location = new System.Drawing.Point(883, 501);
			this.btnXem.Name = "btnXem";
			this.btnXem.Size = new System.Drawing.Size(108, 23);
			this.btnXem.TabIndex = 4;
			this.btnXem.Text = "XemOrderFood";
			this.btnXem.UseVisualStyleBackColor = true;
			this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
			// 
			// FoodForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1067, 554);
			this.ContextMenuStrip = this.ctmFoodList;
			this.Controls.Add(this.btnXem);
			this.Controls.Add(this.txtSearchByName);
			this.Controls.Add(this.dgvFoodList);
			this.Controls.Add(this.lblCatName);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.lblQuantity);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.cbbCategory);
			this.Margin = new System.Windows.Forms.Padding(4);
			this.Name = "FoodForm";
			this.Text = "Danh sách món ăn";
			this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FoodForm_FormClosed);
			this.Load += new System.EventHandler(this.FoodForm_Load);
			((System.ComponentModel.ISupportInitialize)(this.dgvFoodList)).EndInit();
			this.ctmFoodList.ResumeLayout(false);
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbbCategory;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvFoodList;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.Label lblCatName;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ContextMenuStrip ctmFoodList;
        private System.Windows.Forms.ToolStripMenuItem ctmTinhSL;
        private System.Windows.Forms.ToolStripMenuItem ctmSeperator;
        private System.Windows.Forms.ToolStripMenuItem tmsThem;
        private System.Windows.Forms.ToolStripMenuItem ctmCapNhat;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtSearchByName;
		private System.Windows.Forms.Button btnXem;
	}
}

