using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;              // Chứa DataTable
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;    // Thư viện làm việc với SQL Server

namespace lab_08_StudentMS
{
    public partial class FrmKhoa : Form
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

        // DataAdapter dùng để lấy và cập nhật dữ liệu
        SqlDataAdapter da;

        // DataTable lưu dữ liệu bảng Khoa trong RAM
        DataTable dtKhoa = new DataTable();

        // BindingSource làm trung gian giữa DataTable và Control
        BindingSource bs = new BindingSource();

        public FrmKhoa()
        {
            InitializeComponent(); // Khởi tạo giao diện
        }

        // ==========================================
        // 2. FORM LOAD – TẢI DỮ LIỆU
        // ==========================================
        private void FrmKhoa_Load(object sender, EventArgs e)
        {
            try
            {
                // Câu lệnh SQL lấy toàn bộ dữ liệu bảng Khoa
                string sql = "SELECT * FROM Khoa";

                // Tạo DataAdapter để thực thi SELECT
                da = new SqlDataAdapter(sql, conn);

                // Tự động sinh lệnh INSERT, UPDATE, DELETE
                SqlCommandBuilder builder = new SqlCommandBuilder(da);

                // Xóa dữ liệu cũ trong DataTable (nếu có)
                dtKhoa.Clear();

                // Đổ dữ liệu từ SQL vào DataTable
                da.Fill(dtKhoa);

                // Gán DataTable vào BindingSource
                bs.DataSource = dtKhoa;

                // Hiển thị dữ liệu lên DataGridView
                dataGridViewKhoa.DataSource = bs;

                // Xóa binding cũ trước khi binding mới
                txtMaKhoa.DataBindings.Clear();
                txtTenKhoa.DataBindings.Clear();

                // Binding cột MaKhoa vào TextBox txtMaKhoa
                txtMaKhoa.DataBindings.Add("Text", bs, "MaKhoa", true);

                // Binding cột TenKhoa vào TextBox txtTenKhoa
                txtTenKhoa.DataBindings.Add("Text", bs, "TenKhoa", true);
            }
            catch (Exception ex)
            {
                // Thông báo lỗi nếu load dữ liệu thất bại
                MessageBox.Show("Lỗi tải dữ liệu Khoa: " + ex.Message);
            }
        }

        // ==========================================
        // 3. NÚT THÊM
        // ==========================================
        private void btnThem_Click(object sender, EventArgs e)
        {
            // Tạo một dòng mới trong DataTable (chỉ trong RAM)
            bs.AddNew();

            // Đưa con trỏ về ô nhập Mã Khoa
            txtMaKhoa.Focus();
        }

        // ==========================================
        // 4. NÚT LƯU
        // ==========================================
        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra hợp lệ dữ liệu trên form
                this.Validate();

                // Kết thúc chỉnh sửa và cập nhật vào DataTable
                bs.EndEdit();

                // Tạo lại CommandBuilder để đảm bảo có lệnh SQL
                SqlCommandBuilder builder = new SqlCommandBuilder(da);

                // Đẩy toàn bộ thay đổi từ DataTable xuống SQL Server
                da.Update(dtKhoa);

                MessageBox.Show("Lưu dữ liệu thành công!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Lỗi có thể do:
                // - Trùng khóa chính MaKhoa
                // - Sai kiểu dữ liệu
                // - Vi phạm ràng buộc

                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message,
                                "Lỗi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

                // Nếu lỗi → nạp lại dữ liệu từ SQL
                dtKhoa.Clear();
                da.Fill(dtKhoa);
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

            // Lấy tên khoa để hiển thị xác nhận
            string tenKhoa = currentRow["TenKhoa"].ToString();

            // Hộp thoại xác nhận xóa
            DialogResult result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa khoa '{tenKhoa}' không?",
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
                    da.Update(dtKhoa);

                    MessageBox.Show("Xóa thành công!", "Thông báo");
                }
                catch (Exception ex)
                {
                    // Lỗi thường do:
                    // - Khoa đang có sinh viên (vi phạm khóa ngoại)

                    MessageBox.Show("Không thể xóa (có thể khoa này đang có sinh viên): "
                                    + ex.Message,
                                    "Lỗi");

                    // Nạp lại dữ liệu nếu xóa thất bại
                    dtKhoa.Clear();
                    da.Fill(dtKhoa);
                }
            }
        }
    }
}