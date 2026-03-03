using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;              // Chứa DataTable
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;    // Thư viện làm việc với SQL Server

namespace lab_08_StudentMS
{
    public partial class FrmMonHoc : Form
    {
        // ==========================================
        // 1. KHAI BÁO BIẾN TOÀN CỤC
        // ==========================================

        // Chuỗi kết nối đến SQL Server
        SqlConnection conn = new SqlConnection(
            @"Data Source=DESKTOP-SA2606\SQLEXPRESS;
              Initial Catalog=StudentDB;
              Integrated Security=True;
              TrustServerCertificate=True;
              Encrypt=False;");

        // DataAdapter dùng để SELECT và cập nhật dữ liệu
        SqlDataAdapter da;

        // DataTable lưu dữ liệu bảng Mon trong RAM
        DataTable dtMonHoc = new DataTable();

        // BindingSource làm trung gian giữa DataTable và Control
        BindingSource bs = new BindingSource();

        public FrmMonHoc()
        {
            InitializeComponent(); // Khởi tạo giao diện
        }

        // ==========================================
        // 2. FORM LOAD – TẢI DỮ LIỆU
        // ==========================================
        private void FrmMonHoc_Load(object sender, EventArgs e)
        {
            try
            {
                // Câu lệnh SQL lấy toàn bộ dữ liệu bảng Mon
                string sql = "SELECT * FROM Mon";

                // Tạo DataAdapter thực thi SELECT
                da = new SqlDataAdapter(sql, conn);

                // Tự động sinh lệnh INSERT, UPDATE, DELETE
                SqlCommandBuilder builder = new SqlCommandBuilder(da);

                // Đổ dữ liệu từ SQL Server vào DataTable
                da.Fill(dtMonHoc);

                // Gán DataTable cho BindingSource
                bs.DataSource = dtMonHoc;

                // Hiển thị dữ liệu lên DataGridView
                dataGridViewMonHoc.DataSource = bs;

                // Xóa binding cũ trước khi binding mới
                txtMaMH.DataBindings.Clear();
                txtTenMH.DataBindings.Clear();
                txtSoTiet.DataBindings.Clear();

                // Binding dữ liệu từ DataTable vào TextBox

                // Cột MaMH → TextBox txtMaMH
                txtMaMH.DataBindings.Add("Text", bs, "MaMH", true);

                // Cột TenMH → TextBox txtTenMH
                txtTenMH.DataBindings.Add("Text", bs, "TenMH", true);

                // Cột SoTiet → TextBox txtSoTiet
                // Lưu ý: SoTiet thường là kiểu int trong SQL
                txtSoTiet.DataBindings.Add("Text", bs, "SoTiet", true);
            }
            catch (Exception ex)
            {
                // Hiển thị lỗi nếu load dữ liệu thất bại
                MessageBox.Show("Lỗi tải dữ liệu Môn học: " + ex.Message);
            }
        }

        // ==========================================
        // 3. NÚT THÊM
        // ==========================================
        private void btnThem_Click(object sender, EventArgs e)
        {
            // Tạo dòng mới trong DataTable (chỉ trong RAM)
            bs.AddNew();

            // Đưa con trỏ về ô Mã Môn Học
            txtMaMH.Focus();
        }

        // ==========================================
        // 4. NÚT LƯU
        // ==========================================
        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra dữ liệu hợp lệ
                this.Validate();

                // Kết thúc chỉnh sửa và cập nhật vào DataTable
                bs.EndEdit();

                // Tạo lại CommandBuilder
                SqlCommandBuilder builder = new SqlCommandBuilder(da);

                // Đẩy thay đổi từ DataTable xuống SQL Server
                da.Update(dtMonHoc);

                MessageBox.Show("Lưu dữ liệu thành công!", "Thông báo");
            }
            catch (Exception ex)
            {
                // Lỗi có thể do:
                // - Trùng MaMH (khóa chính)
                // - Nhập chữ vào SoTiet (kiểu số)
                // - Vi phạm ràng buộc

                MessageBox.Show("Lỗi khi lưu: " + ex.Message, "Lỗi");

                // Nếu lỗi → nạp lại dữ liệu gốc từ SQL
                dtMonHoc.Clear();
                da.Fill(dtMonHoc);
            }
        }

        // ==========================================
        // 5. NÚT XÓA
        // ==========================================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Kiểm tra có dữ liệu hay không
            if (bs.Count == 0 || bs.Current == null)
            {
                MessageBox.Show("Không có dữ liệu để xóa.");
                return;
            }

            // Lấy dòng hiện tại
            DataRowView currentRow = (DataRowView)bs.Current;

            // Lấy tên môn để hiển thị xác nhận
            string tenMH = currentRow["TenMH"].ToString();

            // Hộp thoại xác nhận
            DialogResult result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa môn '{tenMH}' không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // Xóa dòng khỏi BindingSource (RAM)
                    bs.RemoveCurrent();

                    // Tạo lại CommandBuilder
                    SqlCommandBuilder builder = new SqlCommandBuilder(da);

                    // Cập nhật lệnh xóa xuống SQL Server
                    da.Update(dtMonHoc);

                    MessageBox.Show("Xóa thành công!", "Thông báo");
                }
                catch (Exception ex)
                {
                    // Lỗi thường do:
                    // - Môn này đã có điểm trong bảng KetQua (khóa ngoại)

                    MessageBox.Show("Lỗi khi xóa (có thể môn này đã có điểm): "
                                    + ex.Message);

                    // Nạp lại dữ liệu nếu xóa thất bại
                    dtMonHoc.Clear();
                    da.Fill(dtMonHoc);
                }
            }
        }

        private void dataGridViewKhoa_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}