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
    public partial class FoodForm : Form
    {
        private DataTable foodtable;
        public FoodForm()
        {
            InitializeComponent();
        }

        private void FoodForm_Load(object sender, EventArgs e)
        {
            LoadCategory();
        }

        private void LoadCategory()
        {
            string connectionString = "server=DESKTOP-OSJLIEG; database=Restauranmanagement; Integrated Security=true;";

            // SỬ DỤNG 'USING' BLOCK cho kết nối và lệnh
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
                    MessageBox.Show("Lỗi tải danh mục: " + ex.Message);
                }

                // Tài nguyên tự động được giải phóng khi thoát khỏi khối using

                // Đưa dữ liệu vào Combo Box
                cbbCategory.DataSource = dt;
                cbbCategory.DisplayMember = "Name";
                cbbCategory.ValueMember = "ID";
            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbCategory.SelectedIndex == -1) return;

            string connectionString = "server=DESKTOP-OSJLIEG; database=Restauranmanagement; Integrated Security=true;";
            SqlConnection conn = new SqlConnection(connectionString);

            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Food WHERE ID = @categoryId";

            // Truyền tham số
            cmd.Parameters.Add("@categoryId", SqlDbType.Int);

            if (cbbCategory.SelectedValue is DataRowView)
            {
                DataRowView rowView = cbbCategory.SelectedValue as DataRowView;
                cmd.Parameters["@categoryId"].Value = rowView["ID"];
            }
            else
            {
                cmd.Parameters["@categoryId"].Value = cbbCategory.SelectedValue;
            }

            // Tạo bộ điều phối dữ liệu
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
             foodtable = new DataTable();

            // Mở kết nối
            conn.Open();

            // Lấy dữ liệu từ csdl đưa vào DataTable
            adapter.Fill(foodtable);

            // Đóng kết nối và giải phóng bộ nhớ
            conn.Close();
            conn.Dispose();

            // Đưa dữ liệu vào data gridview
            dgvFoodList.DataSource = foodtable;

            // Hiển thị số lượng món ăn
            lblQuantity.Text = foodtable.Rows.Count.ToString();

            // Hiển thị tên nhóm
            lblCatName.Text = cbbCategory.Text;
        }

        private void ctmTinhSL_Click(object sender, EventArgs e)
        {
            if (dgvFoodList.SelectedRows.Count == 0) return;

            string connectionString = "server=DESKTOP-OSJLIEG; database=Restauranmanagement; Integrated Security=true;";

            // Sử dụng USING blocks
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = conn.CreateCommand())
            {
                // Sử dụng ExecuteScalar để lấy tổng (tổng sẽ là NULL nếu không có dữ liệu)
                cmd.CommandText = "SELECT SUM(ISNULL(SoLuong, 0)) FROM CT_HoaDon WHERE MaMon = @foodId"; // Thêm ISNULL để đảm bảo trả về 0 thay vì NULL

                DataRowView rowView = dgvFoodList.SelectedRows[0].DataBoundItem as DataRowView;

                if (rowView != null)
                {
                    // Truyền tham số MaMon
                    cmd.Parameters.AddWithValue("@foodId", rowView["MaMon"]);

                    try
                    {
                        conn.Open();

                        // Lấy giá trị tổng (ExecuteScalar trả về object)
                        object resultValue = cmd.ExecuteScalar();

                        // Xử lý kết quả NULL/DBNull và chuyển sang chuỗi
                        // Nếu resultValue là NULL (DBNull), nó sẽ là "0" nhờ ISNULL trong SQL.
                        string result = (resultValue == DBNull.Value || resultValue == null) ? "0" : resultValue.ToString();

                        // Hiển thị kết quả, sử dụng .Trim() để loại bỏ khoảng trắng nchar
                        MessageBox.Show("Tổng số lượng món "
                            + rowView["Ten"].ToString().Trim()
                            + " đã bán là: "
                            + result
                            + " (" + rowView["GhiChu"].ToString().Trim() + ")");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi tính tổng số lượng bán: " + ex.Message);
                    }
                }
            }
        }

        private void ctmSeperator_Click(object sender, EventArgs e)
        {

        }

        private void FoodForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            int index = cbbCategory.SelectedIndex;
            cbbCategory.SelectedIndex = -1;
            cbbCategory.SelectedIndex = index;
        }
        private void tmsThem_Click(object sender, EventArgs e)
        {
            FoodInfoForm foodForm = new FoodInfoForm();
            foodForm.FormClosed += new FormClosedEventHandler(FoodForm_FormClosed);

            foodForm.Show(this);
        }

        private void ctmCapNhat_Click(object sender, EventArgs e)
        {
            if (dgvFoodList.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvFoodList.SelectedRows[0];
                DataRowView rowView = selectedRow.DataBoundItem as DataRowView;

                FoodInfoForm foodForm = new FoodInfoForm();
                foodForm.FormClosed += new FormClosedEventHandler(FoodForm_FormClosed);

                foodForm.Show(this);
                foodForm.DisplayFoodInfo(rowView);
            }
        }

        private void txtSearchByName_TextChanged(object sender, EventArgs e)
        {
            // Nếu bảng dữ liệu chưa có thì thoát
            if (foodtable == null) return;

            // Tạo biểu thức lọc (lọc theo tên món ăn)
            string filterExpression = string.Format("Ten LIKE '{0}%'", txtSearchByName.Text);

            // Tạo biểu thức sắp xếp (giá giảm dần)
            string sortExpression = "DonGia DESC";

            // Tạo đối tượng DataView để áp dụng filter và sort
            DataViewRowState rowStateFilter = DataViewRowState.OriginalRows;
            DataView foodView = new DataView(foodtable, filterExpression, sortExpression, rowStateFilter);

            // Gán DataView làm nguồn dữ liệu cho DataGridView
            dgvFoodList.DataSource = foodView;
        }

		private void btnXem_Click(object sender, EventArgs e)
		{
            OrderForm orderForm = new OrderForm();
            orderForm.ShowDialog();
		}
	}
}
