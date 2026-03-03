using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient; // Đừng quên thư viện này

namespace lab_08_StudentMS
{
    public partial class FrmKhoa : Form
    {
        // 1. Khai báo các biến kết nối (Giống hệt bên form SinhVien)
        SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-SA2606\SQLEXPRESS;Initial Catalog=StudentDB;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;");
        SqlDataAdapter da;
        DataTable dtKhoa = new DataTable();
        BindingSource bs = new BindingSource();

        public FrmKhoa()
        {
            InitializeComponent();
        }

        private void FrmKhoa_Load(object sender, EventArgs e)
        {
            try
            {
                // 2. Viết câu lệnh SQL lấy tất cả dữ liệu bảng Khoa
                string sql = "SELECT * FROM Khoa";
                da = new SqlDataAdapter(sql, conn);

                // Dòng này giúp tự động tạo lệnh Insert/Update/Delete để sau này bạn làm nút Lưu/Xóa dễ dàng
                SqlCommandBuilder builder = new SqlCommandBuilder(da);

                // 3. Đổ dữ liệu vào DataTable
                dtKhoa.Clear();
                da.Fill(dtKhoa);

                // 4. Đưa dữ liệu vào BindingSource
                bs.DataSource = dtKhoa;

                // 5. Gán BindingSource vào DataGridView
                dataGridViewKhoa.DataSource = bs;

                // 6. Binding dữ liệu vào 2 ô TextBox
                // (Mỗi khi chọn dòng trên lưới, text hay nhảy theo)
                txtMaKhoa.DataBindings.Clear();
                txtTenKhoa.DataBindings.Clear();

                // Tham số: "Thuộc tính Text", nguồn dữ liệu, "Tên cột trong SQL", ...
                txtMaKhoa.DataBindings.Add("Text", bs, "MaKhoa", true);
                txtTenKhoa.DataBindings.Add("Text", bs, "TenKhoa", true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu Khoa: " + ex.Message);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // 1. Tạo một dòng dữ liệu mới trong bộ nhớ
            bs.AddNew();

            // 2. Đưa con trỏ về ô Mã Khoa để nhập liệu ngay
            txtMaKhoa.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Xác nhận dữ liệu trên form (kết thúc việc chỉnh sửa)
                this.Validate();
                bs.EndEdit();

                // 2. Tạo lệnh SQL tự động (Insert/Update/Delete)
                SqlCommandBuilder builder = new SqlCommandBuilder(da);

                // 3. Cập nhật thay đổi từ DataTable xuống SQL Server
                da.Update(dtKhoa);

                MessageBox.Show("Lưu dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Nếu lỗi (ví dụ trùng Mã Khoa), nạp lại dữ liệu để hoàn tác dòng lỗi trên lưới
                dtKhoa.Clear();
                da.Fill(dtKhoa);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // 0. Kiểm tra xem có dòng nào để xóa không
            if (bs.Count == 0 || bs.Current == null)
            {
                MessageBox.Show("Không có dữ liệu để xóa.");
                return;
            }

            // 1. Lấy tên khoa đang chọn để hiển thị thông báo hỏi
            DataRowView currentRow = (DataRowView)bs.Current;
            string tenKhoa = currentRow["TenKhoa"].ToString();

            DialogResult result = MessageBox.Show($"Bạn có chắc chắn muốn xóa khoa '{tenKhoa}' không?",
                                                  "Xác nhận xóa",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // 2. Xóa dòng hiện tại khỏi BindingSource (trên giao diện)
                    bs.RemoveCurrent();

                    // 3. Cập nhật ngay xuống CSDL
                    SqlCommandBuilder builder = new SqlCommandBuilder(da);
                    da.Update(dtKhoa);

                    MessageBox.Show("Xóa thành công!", "Thông báo");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể xóa (có thể khoa này đang có sinh viên): " + ex.Message, "Lỗi");

                    // Nạp lại dữ liệu nếu xóa thất bại
                    dtKhoa.Clear();
                    da.Fill(dtKhoa);
                }
            }
        }
    }
}