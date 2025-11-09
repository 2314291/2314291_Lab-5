using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CD5
{
    public partial class FoodInfoForm : Form
    {
        public FoodInfoForm()
        {
            InitializeComponent();
        }
       

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void FoodInfoForm_Load(object sender, EventArgs e)
        {
            this.InitValues();
        }
        private void InitValues()
        {
            string connectionString = "server=DESKTOP-OSJLIEG; database=Restauranmanagement; Integrated Security=true;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT ID, Name FROM Category";
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                try
                {
                    conn.Open();
                    adapter.Fill(dt);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải danh mục: " + ex.Message, "Lỗi");
                    return;
                }

                cbbCatName.DataSource = dt;
                cbbCatName.DisplayMember = "Name";
                cbbCatName.ValueMember = "ID";
            }
        }
        private void ResetText()
        {
            txtID.ResetText();
            txtName.ResetText();
            txtUnit.ResetText();
            txtNotes.ResetText();
            nudPrices.ResetText();
            cbbCatName.ResetText();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string connectionString = "server=DESKTOP-OSJLIEG; database=Restauranmanagement; Integrated Security=true;";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    // Tối ưu: Dùng CommandType.StoredProcedure
                    cmd.CommandText = "InsertFood";
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Khai báo tham số và gán giá trị
                    cmd.Parameters.Add("@id", SqlDbType.Int).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("@name", SqlDbType.NVarChar, 1000).Value = txtName.Text.Trim();
                    cmd.Parameters.Add("@unit", SqlDbType.NVarChar, 100).Value = txtUnit.Text.Trim();
                    cmd.Parameters.Add("@foodCategoryId", SqlDbType.Int).Value = cbbCatName.SelectedValue;

                    // SỬA LỖI KIỂU DỮ LIỆU: Dùng SqlDbType.Float/Decimal
                    cmd.Parameters.Add("@price", SqlDbType.Float).Value = (double)nudPrices.Value;

                    cmd.Parameters.Add("@notes", SqlDbType.NVarChar, 3000).Value = txtNotes.Text.Trim();

                    conn.Open();
                    int numRowAffected = cmd.ExecuteNonQuery();

                    if (numRowAffected > 0)
                    {
                        string foodID = cmd.Parameters["@id"].Value.ToString();
                        MessageBox.Show("Thêm món ăn thành công! Mã món: " + foodID, "Thông báo");
                        this.ResetText();
                        // Đóng form sau khi thêm thành công để kích hoạt FormClosed event
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Thêm món ăn thất bại.");
                    }
                } // Tài nguyên tự động giải phóng
            }
            catch (SqlException exception)
            {
                MessageBox.Show("Lỗi SQL: " + exception.Message, "Lỗi");
            }
            catch (Exception exception)
            {
                MessageBox.Show("Lỗi chung: " + exception.Message, "Lỗi");
            }
        }

        public void DisplayFoodInfo(DataRowView rowView)
        {
            try
            {
                // SỬA LỖI TÊN CỘT: Phải dùng tên cột SQL chính xác (MaMon, Ten, DonGia...)
                txtID.Text = rowView["MaMon"].ToString();
                txtName.Text = rowView["Ten"].ToString().Trim();
                txtUnit.Text = rowView["DVT"].ToString().Trim();
                txtNotes.Text = rowView["GhiChu"].ToString().Trim();

                // SỬA LỖI KIỂU DỮ LIỆU: Phải gán cho Value, tên cột là DonGia
                nudPrices.Value = Convert.ToDecimal(rowView["DonGia"]);

                // Lấy ID nhóm món ăn (Khóa ngoại)
                object catID = rowView["ID"];

                cbbCatName.SelectedIndex = -1;

                // Chọn nhóm món ăn tương ứng
                for (int index = 0; index < cbbCatName.Items.Count; index++)
                {
                    DataRowView cat = cbbCatName.Items[index] as DataRowView;
                    if (cat != null && cat["ID"].ToString() == catID.ToString())
                    {
                        cbbCatName.SelectedIndex = index;
                        break;
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show("Lỗi hiển thị dữ liệu: " + exception.Message, "Lỗi");
                this.Close();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                string connectionString = "server=DESKTOP-OSJLIEG; database=Restauranmanagement; Integrated Security=true;";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    // Tối ưu: Dùng CommandType.StoredProcedure
                    cmd.CommandText = "UpdateFood";
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Khai báo tham số và gán giá trị (SỬA LỖI KIỂU DỮ LIỆU PRICE)
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = int.Parse(txtID.Text);
                    cmd.Parameters.Add("@name", SqlDbType.NVarChar, 1000).Value = txtName.Text.Trim();
                    cmd.Parameters.Add("@unit", SqlDbType.NVarChar, 100).Value = txtUnit.Text.Trim();
                    cmd.Parameters.Add("@foodCategoryID", SqlDbType.Int).Value = cbbCatName.SelectedValue;

                    // SỬA LỖI KIỂU DỮ LIỆU: Dùng SqlDbType.Float
                    cmd.Parameters.Add("@price", SqlDbType.Float).Value = (double)nudPrices.Value;

                    cmd.Parameters.Add("@notes", SqlDbType.NVarChar, 3000).Value = txtNotes.Text.Trim();

                    conn.Open();
                    int numRowAffected = cmd.ExecuteNonQuery();

                    if (numRowAffected > 0)
                    {
                        MessageBox.Show("Cập nhật món ăn thành công!", "Thông báo");
                        this.Close(); // Đóng form sau khi cập nhật
                    }
                    else
                    {
                        MessageBox.Show("Cập nhật món ăn thất bại. Có thể không có thay đổi nào được thực hiện.");
                    }
                } // Tài nguyên tự động giải phóng
            }
            catch (SqlException exception)
            {
                MessageBox.Show("Lỗi SQL: " + exception.Message, "Lỗi");
            }
            catch (Exception exception)
            {
                MessageBox.Show("Lỗi chung: " + exception.Message, "Lỗi");
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

		private void btnAddNew_Click(object sender, EventArgs e)
		{
			FormAddGroup form = new FormAddGroup();
			form.ShowDialog();

			// Sau khi form đóng, load lại danh sách nhóm
			LoadCategoryList();
		}

		private void LoadCategoryList()
		{
			string connectionString = "server=DESKTOP-OSJLIEG; database=Restauranmanagement; Integrated Security=true;";
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				string query = "SELECT DISTINCT ID, Name FROM Category ORDER BY Name";
				SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
				DataTable dt = new DataTable();
				adapter.Fill(dt);

				cbbCatName.DataSource = null;
				cbbCatName.Items.Clear();

				cbbCatName.DataSource = dt;
				cbbCatName.DisplayMember = "Name";
				cbbCatName.ValueMember = "ID";
			}
		}
	}
}
