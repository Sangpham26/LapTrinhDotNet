using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient; // 1. Nhớ thêm thư viện này

namespace lab_08_StudentMS
{
    public partial class FrmMonHoc : Form
    {
        // 2. Khai báo kết nối (Copy y nguyên từ các form trước sang)
        SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-SA2606\SQLEXPRESS;Initial Catalog=StudentDB;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;");
        SqlDataAdapter da;
        DataTable dtMonHoc = new DataTable();
        BindingSource bs = new BindingSource();

        public FrmMonHoc()
        {
            InitializeComponent();
        }

        private void FrmMonHoc_Load(object sender, EventArgs e)
        {
            try
            {
                // 3. Lấy dữ liệu từ bảng MonHoc
                string sql = "SELECT * FROM Mon";
                da = new SqlDataAdapter(sql, conn);

                // Tự động tạo lệnh Insert/Update/Delete
                SqlCommandBuilder builder = new SqlCommandBuilder(da);

                // Đổ dữ liệu vào DataTable
                da.Fill(dtMonHoc);

                // Gán vào BindingSource
                bs.DataSource = dtMonHoc;

                // 4. Hiển thị lên lưới (Lưu ý tên DataGridView của bạn)
                // Nếu tên trên thiết kế của bạn khác, hãy sửa 'dataGridViewMonHoc' thành tên đó
                dataGridViewMonHoc.DataSource = bs;

                // 5. Binding dữ liệu vào các ô TextBox
                txtMaMH.DataBindings.Clear();
                txtTenMH.DataBindings.Clear();
                txtSoTiet.DataBindings.Clear();

                // Lưu ý: "MaMH", "TenMH", "SoTiet" phải trùng khít với tên cột trong SQL
                txtMaMH.DataBindings.Add("Text", bs, "MaMH", true);
                txtTenMH.DataBindings.Add("Text", bs, "TenMH", true);
                txtSoTiet.DataBindings.Add("Text", bs, "SoTiet", true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu Môn học: " + ex.Message);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // Thêm dòng mới vào bộ nhớ
            bs.AddNew();
            // Đưa con trỏ về ô Mã Môn Học
            txtMaMH.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // Kết thúc chỉnh sửa trên form
                this.Validate();
                bs.EndEdit();

                // Cập nhật xuống CSDL
                SqlCommandBuilder builder = new SqlCommandBuilder(da);
                da.Update(dtMonHoc);

                MessageBox.Show("Lưu dữ liệu thành công!", "Thông báo");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu: " + ex.Message, "Lỗi");

                // Nếu lỗi, tải lại dữ liệu để hoàn tác
                dtMonHoc.Clear();
                da.Fill(dtMonHoc);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (bs.Count == 0 || bs.Current == null)
            {
                MessageBox.Show("Không có dữ liệu để xóa.");
                return;
            }

            // Lấy tên môn học để hỏi xác nhận
            DataRowView currentRow = (DataRowView)bs.Current;
            string tenMH = currentRow["TenMH"].ToString();

            DialogResult result = MessageBox.Show($"Bạn có chắc chắn muốn xóa môn '{tenMH}' không?",
                                                  "Xác nhận xóa",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // Xóa trên giao diện
                    bs.RemoveCurrent();

                    // Cập nhật xuống SQL ngay lập tức
                    SqlCommandBuilder builder = new SqlCommandBuilder(da);
                    da.Update(dtMonHoc);

                    MessageBox.Show("Xóa thành công!", "Thông báo");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa (có thể môn này đã có điểm): " + ex.Message);
                    // Tải lại dữ liệu
                    dtMonHoc.Clear();
                    da.Fill(dtMonHoc);
                }
            }
        }

        // Sự kiện này thường không cần dùng khi đã dùng BindingSource, có thể để trống
        private void dataGridViewKhoa_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}