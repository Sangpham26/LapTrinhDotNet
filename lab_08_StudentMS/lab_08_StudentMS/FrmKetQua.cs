using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;              // Chứa DataTable, DataSet
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;    // Thư viện làm việc với SQL Server (ADO.NET)

namespace lab_08_StudentMS
{
    public partial class FrmKetQua : Form
    {
        // ==========================================
        // 1. KHAI BÁO BIẾN TOÀN CỤC
        // ==========================================

        // Chuỗi kết nối đến SQL Server
        // Data Source = tên Server
        // Initial Catalog = tên Database
        // Integrated Security=True = dùng Windows Authentication
        SqlConnection conn = new SqlConnection(
            @"Data Source=DESKTOP-SA2606\SQLEXPRESS;
              Initial Catalog=StudentDB;
              Integrated Security=True;
              TrustServerCertificate=True;
              Encrypt=False;");

        // SqlDataAdapter: trung gian giữa CSDL và DataTable
        // Dùng để SELECT và cập nhật INSERT/UPDATE/DELETE
        SqlDataAdapter da;

        // DataTable: lưu toàn bộ dữ liệu bảng KetQua trong RAM
        DataTable dtKetQua = new DataTable();

        // BindingSource: lớp trung gian giữa DataTable và Control
        // Giúp điều hướng, thêm, xóa, chỉnh sửa dễ dàng
        BindingSource bs = new BindingSource();

        public FrmKetQua()
        {
            InitializeComponent(); // Hàm khởi tạo giao diện (do Designer sinh ra)
        }

        // ==========================================
        // 2. SỰ KIỆN FORM LOAD (TẢI DỮ LIỆU)
        // ==========================================
        private void FrmKetQua_Load_1(object sender, EventArgs e)
        {
            try
            {
                // Câu lệnh SQL lấy toàn bộ dữ liệu từ bảng KetQua
                string sql = "SELECT * FROM KetQua";

                // Tạo DataAdapter thực thi câu lệnh SELECT
                da = new SqlDataAdapter(sql, conn);

                // SqlCommandBuilder tự động sinh ra lệnh:
                // INSERT, UPDATE, DELETE dựa trên câu SELECT
                SqlCommandBuilder builder = new SqlCommandBuilder(da);

                // Đổ dữ liệu từ SQL Server vào DataTable (trong RAM)
                da.Fill(dtKetQua);

                // Gán DataTable cho BindingSource
                // Từ đây mọi thao tác sẽ thông qua bs
                bs.DataSource = dtKetQua;

                // Gán BindingSource cho DataGridView để hiển thị dữ liệu
                dataGridViewKetQua.DataSource = bs;

                // Xóa binding cũ (phòng trường hợp Load lại Form)
                txtMaSV.DataBindings.Clear();
                txtMaMH.DataBindings.Clear();
                txtDiem.DataBindings.Clear();

                // Binding dữ liệu:
                // Khi chọn dòng trên Grid → TextBox tự nhảy theo
                // Khi sửa TextBox → DataTable tự cập nhật

                txtMaSV.DataBindings.Add("Text", bs, "MaSo", true); // Cột MaSo
                txtMaMH.DataBindings.Add("Text", bs, "MaMH", true); // Cột MaMH
                txtDiem.DataBindings.Add("Text", bs, "Diem", true); // Cột Diem
            }
            catch (Exception ex)
            {
                // Hiển thị lỗi nếu truy vấn thất bại
                MessageBox.Show("Lỗi tải dữ liệu Kết quả: " + ex.Message,
                                "Lỗi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // 3. SỰ KIỆN NÚT THÊM
        // ==========================================
        private void btnThem_Click(object sender, EventArgs e)
        {
            // Tạo một dòng mới trong DataTable (chỉ trong RAM)
            bs.AddNew();

            // Đưa con trỏ chuột về ô Mã Sinh Viên để nhập nhanh
            txtMaSV.Focus();
        }

        // ==========================================
        // 4. SỰ KIỆN NÚT LƯU
        // ==========================================
        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate kiểm tra dữ liệu trên Form hợp lệ chưa
                this.Validate();

                // Kết thúc chế độ chỉnh sửa của BindingSource
                // Đẩy dữ liệu từ TextBox vào DataTable
                bs.EndEdit();

                // Tạo lại CommandBuilder để đảm bảo có đủ lệnh SQL
                SqlCommandBuilder builder = new SqlCommandBuilder(da);

                // Đẩy toàn bộ thay đổi từ DataTable xuống SQL Server
                da.Update(dtKetQua);

                MessageBox.Show("Lưu dữ liệu kết quả thành công!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Lỗi có thể do:
                // - Sai kiểu dữ liệu (vd nhập chữ vào cột điểm)
                // - Vi phạm khóa ngoại (MaSo hoặc MaMH không tồn tại)
                // - Trùng khóa chính

                MessageBox.Show("Lỗi khi lưu dữ liệu (có thể sai kiểu dữ liệu hoặc vi phạm khóa ngoại): \n"
                                + ex.Message,
                                "Lỗi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

                // Nếu lỗi → xóa dữ liệu trong RAM
                dtKetQua.Clear();

                // Nạp lại dữ liệu gốc từ SQL để đồng bộ lại Grid
                da.Fill(dtKetQua);
            }
        }

        // ==========================================
        // 5. SỰ KIỆN NÚT XÓA
        // ==========================================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Kiểm tra có dữ liệu để xóa hay không
            if (bs.Count == 0 || bs.Current == null)
            {
                MessageBox.Show("Không có dữ liệu để xóa.", "Thông báo");
                return;
            }

            // Lấy dòng hiện tại đang chọn
            DataRowView currentRow = (DataRowView)bs.Current;

            // Lấy thông tin để hiển thị xác nhận
            string maSo = currentRow["MaSo"].ToString();
            string maMH = currentRow["MaMH"].ToString();

            // Hộp thoại xác nhận trước khi xóa
            DialogResult result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa điểm môn '{maMH}' của sinh viên mã '{maSo}' không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // Xóa dòng khỏi BindingSource (xóa trong RAM trước)
                    bs.RemoveCurrent();

                    // Tạo lại CommandBuilder
                    SqlCommandBuilder builder = new SqlCommandBuilder(da);

                    // Cập nhật thay đổi xuống SQL Server
                    da.Update(dtKetQua);

                    MessageBox.Show("Đã xóa kết quả thành công!",
                                    "Thông báo",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    // Lỗi có thể do ràng buộc CSDL
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message,
                                    "Lỗi",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);

                    // Khôi phục dữ liệu nếu xóa thất bại
                    dtKetQua.Clear();
                    da.Fill(dtKetQua);
                }
            }
        }
    }
}