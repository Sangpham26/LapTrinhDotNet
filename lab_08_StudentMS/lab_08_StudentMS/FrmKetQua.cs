using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient; // Khai báo thư viện làm việc với SQL Server

namespace lab_08_StudentMS
{
    public partial class FrmKetQua : Form
    {
        // ==========================================
        // 1. KHAI BÁO BIẾN TOÀN CỤC
        // ==========================================
        SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-SA2606\SQLEXPRESS;Initial Catalog=StudentDB;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;");
        SqlDataAdapter da;
        DataTable dtKetQua = new DataTable();
        BindingSource bs = new BindingSource();

        public FrmKetQua()
        {
            InitializeComponent();
        }

        // ==========================================
        // 2. SỰ KIỆN FORM LOAD (TẢI DỮ LIỆU)
        // ==========================================
        private void FrmKetQua_Load(object sender, EventArgs e)
        {
            try
            {
                // Truy vấn lấy toàn bộ dữ liệu từ bảng KetQua
                string sql = "SELECT * FROM KetQua";
                da = new SqlDataAdapter(sql, conn);

                // Tự động sinh ra các câu lệnh INSERT, UPDATE, DELETE
                SqlCommandBuilder builder = new SqlCommandBuilder(da);

                // Đổ dữ liệu từ CSDL vào DataTable
                da.Fill(dtKetQua);

                // Gán DataTable vào BindingSource làm bộ đệm trung gian
                bs.DataSource = dtKetQua;

                // Hiển thị dữ liệu lên DataGridView
                dataGridViewKetQua.DataSource = bs;

                // Xóa các Binding cũ (để tránh lỗi trùng lặp nếu FormLoad chạy lại)
                txtMaSV.DataBindings.Clear();
                txtMaMH.DataBindings.Clear();
                txtDiem.DataBindings.Clear();

                // Binding dữ liệu vào Textbox (Lưu ý: "MaSo", "MaMH", "Diem" là tên cột trong SQL)
                txtMaSV.DataBindings.Add("Text", bs, "MaSo", true);
                txtMaMH.DataBindings.Add("Text", bs, "MaMH", true);
                txtDiem.DataBindings.Add("Text", bs, "Diem", true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu Kết quả: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // 3. SỰ KIỆN NÚT THÊM
        // ==========================================
        private void btnThem_Click(object sender, EventArgs e)
        {
            // Tạo một dòng trống mới trong bộ nhớ
            bs.AddNew();

            // Đưa con trỏ nháy chuột về ô Mã Sinh Viên để nhập liệu ngay
            txtMaSV.Focus();
        }

        // ==========================================
        // 4. SỰ KIỆN NÚT LƯU
        // ==========================================
        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // Xác nhận dữ liệu người dùng vừa nhập và kết thúc chế độ chỉnh sửa
                this.Validate();
                bs.EndEdit();

                // Tạo lại SqlCommandBuilder để đảm bảo các lệnh đồng bộ dữ liệu đã sẵn sàng
                SqlCommandBuilder builder = new SqlCommandBuilder(da);

                // Đẩy toàn bộ thay đổi từ DataTable xuống SQL Server
                da.Update(dtKetQua);

                MessageBox.Show("Lưu dữ liệu kết quả thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu (có thể sai kiểu dữ liệu hoặc vi phạm khóa ngoại): \n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Hoàn tác lại grid nếu lưu thất bại
                dtKetQua.Clear();
                da.Fill(dtKetQua);
            }
        }

        // ==========================================
        // 5. SỰ KIỆN NÚT XÓA
        // ==========================================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem có dòng dữ liệu nào để xóa hay không
            if (bs.Count == 0 || bs.Current == null)
            {
                MessageBox.Show("Không có dữ liệu để xóa.", "Thông báo");
                return;
            }

            // Lấy thông tin dòng đang chọn để đưa vào câu hỏi xác nhận
            DataRowView currentRow = (DataRowView)bs.Current;
            string maSo = currentRow["MaSo"].ToString();
            string maMH = currentRow["MaMH"].ToString();

            // Hiển thị hộp thoại xác nhận
            DialogResult result = MessageBox.Show($"Bạn có chắc chắn muốn xóa điểm môn '{maMH}' của sinh viên mã '{maSo}' không?",
                                                  "Xác nhận xóa",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // Xóa dòng hiện tại khỏi giao diện
                    bs.RemoveCurrent();

                    // Cập nhật lệnh xóa xuống CSDL
                    SqlCommandBuilder builder = new SqlCommandBuilder(da);
                    da.Update(dtKetQua);

                    MessageBox.Show("Đã xóa kết quả thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    // Khôi phục lại dữ liệu nếu xóa thất bại
                    dtKetQua.Clear();
                    da.Fill(dtKetQua);
                }
            }
        }

        private void FrmKetQua_Load_1(object sender, EventArgs e)
        {
            try
            {
                // Truy vấn lấy toàn bộ dữ liệu từ bảng KetQua
                string sql = "SELECT * FROM KetQua";
                da = new SqlDataAdapter(sql, conn);

                // Tự động sinh ra các câu lệnh INSERT, UPDATE, DELETE
                SqlCommandBuilder builder = new SqlCommandBuilder(da);

                // Đổ dữ liệu từ CSDL vào DataTable
                da.Fill(dtKetQua);

                // Gán DataTable vào BindingSource làm bộ đệm trung gian
                bs.DataSource = dtKetQua;

                // Hiển thị dữ liệu lên DataGridView
                dataGridViewKetQua.DataSource = bs;

                // Xóa các Binding cũ (để tránh lỗi trùng lặp nếu FormLoad chạy lại)
                txtMaSV.DataBindings.Clear();
                txtMaMH.DataBindings.Clear();
                txtDiem.DataBindings.Clear();

                // Binding dữ liệu vào Textbox (Lưu ý: "MaSo", "MaMH", "Diem" là tên cột trong SQL)
                txtMaSV.DataBindings.Add("Text", bs, "MaSo", true);
                txtMaMH.DataBindings.Add("Text", bs, "MaMH", true);
                txtDiem.DataBindings.Add("Text", bs, "Diem", true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu Kết quả: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}