using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;              // Chứa DataTable
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;    // Thư viện làm việc với SQL Server
using System.Security.Cryptography;

namespace lab_08_StudentMS
{
    public partial class FrmSinhVien : Form
    {
        // ==========================================
        // 1. KHAI BÁO BIẾN TOÀN CỤC
        // ==========================================

        // Chuỗi kết nối đến SQL Server
        SqlConnection conn = new SqlConnection(
            @"Data Source=DESKTOP-SA2606\SQLEXPRESS;
              Initial Catalog=StudentDB;
              Integrated Security=True");

        // DataAdapter dùng để thao tác với bảng SinhVien
        SqlDataAdapter da;

        // DataTable lưu dữ liệu bảng SinhVien trong RAM
        DataTable dtSinhVien = new DataTable();

        // DataTable lưu dữ liệu bảng Khoa (dùng cho ComboBox)
        DataTable dtKhoa = new DataTable();

        // BindingSource trung gian giữa DataTable và Control
        BindingSource bs = new BindingSource();

        public FrmSinhVien()
        {
            InitializeComponent(); // Khởi tạo giao diện
        }

        // ==========================================
        // 2. FORM LOAD – TẢI DỮ LIỆU
        // ==========================================
        private void FrmSinhVien_Load(object sender, EventArgs e)
        {
            try
            {
                // -----------------------------
                // BƯỚC 1: LẤY DỮ LIỆU KHOA CHO COMBOBOX
                // -----------------------------

                // Lấy MaKhoa và TenKhoa
                SqlDataAdapter daKhoa =
                    new SqlDataAdapter("SELECT MaKhoa, TenKhoa FROM Khoa", conn);

                // Đổ dữ liệu vào dtKhoa
                daKhoa.Fill(dtKhoa);

                // Gán dữ liệu cho ComboBox
                cbbMaKhoa.DataSource = dtKhoa;

                // Tên hiển thị ra ngoài (TenKhoa)
                cbbMaKhoa.DisplayMember = "TenKhoa";

                // Giá trị thực sự lưu xuống CSDL (MaKhoa)
                cbbMaKhoa.ValueMember = "MaKhoa";

                // -----------------------------
                // BƯỚC 2: LẤY DỮ LIỆU SINH VIÊN
                // -----------------------------

                da = new SqlDataAdapter("SELECT * FROM SinhVien", conn);

                // Tự động tạo lệnh INSERT, UPDATE, DELETE
                SqlCommandBuilder builder = new SqlCommandBuilder(da);

                // Đổ dữ liệu SinhVien vào DataTable
                da.Fill(dtSinhVien);

                // -----------------------------
                // BƯỚC 3: THIẾT LẬP BINDINGSOURCE
                // -----------------------------

                bs.DataSource = dtSinhVien;

                // Hiển thị dữ liệu lên DataGridView
                dataGridViewSinhVien.DataSource = bs;

                // -----------------------------
                // BƯỚC 4: BINDING DỮ LIỆU
                // -----------------------------

                // Xóa binding cũ để tránh lỗi trùng
                txtMaSo.DataBindings.Clear();
                txtHoTen.DataBindings.Clear();
                dtpNgaySinh.DataBindings.Clear();
                txtDiaChi.DataBindings.Clear();
                txtDienThoai.DataBindings.Clear();
                cbbMaKhoa.DataBindings.Clear();
                rbtNam.DataBindings.Clear();

                // Binding từng control với cột tương ứng

                // Cột MaSo → TextBox
                txtMaSo.DataBindings.Add("Text", bs, "MaSo", true);

                // Cột HoTen → TextBox
                txtHoTen.DataBindings.Add("Text", bs, "HoTen", true);

                // Cột NgaySinh → DateTimePicker
                dtpNgaySinh.DataBindings.Add("Value", bs, "NgaySinh", true);

                // Cột DiaChi → TextBox
                txtDiaChi.DataBindings.Add("Text", bs, "DiaChi", true);

                // Cột DienThoai → TextBox
                txtDienThoai.DataBindings.Add("Text", bs, "DienThoai", true);

                // Binding ComboBox:
                // SelectedValue sẽ lưu MaKhoa
                cbbMaKhoa.DataBindings.Add(
                    "SelectedValue",
                    bs,
                    "MaKhoa",
                    true,
                    DataSourceUpdateMode.OnPropertyChanged);

                // Binding RadioButton:
                // Cột GioiTinh trong SQL là kiểu bit
                // True = Nam, False = Nữ
                rbtNam.DataBindings.Add(
                    "Checked",
                    bs,
                    "GioiTinh",
                    true,
                    DataSourceUpdateMode.OnPropertyChanged);

                // Khi Nam thay đổi → Nữ sẽ tự động ngược lại
                rbtNam.CheckedChanged +=
                    (s, args) => { rbtNu.Checked = !rbtNam.Checked; };
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        // ==========================================
        // 3. NÚT THÊM
        // ==========================================
        private void btnThem_Click(object sender, EventArgs e)
        {
            // Tạo dòng mới trong DataTable
            bs.AddNew();

            // Nếu có dòng hiện tại
            if (bs.Current != null)
            {
                DataRowView currentRow =
                    (DataRowView)bs.Current;

                // Mặc định giới tính là Nam
                currentRow["GioiTinh"] = true;

                // Mặc định ngày sinh là hôm nay
                currentRow["NgaySinh"] = DateTime.Now;

                // Nếu có dữ liệu khoa
                if (dtKhoa.Rows.Count > 0)
                    currentRow["MaKhoa"] =
                        dtKhoa.Rows[0]["MaKhoa"];
            }

            // Làm mới dòng hiện tại
            bs.ResetCurrentItem();

            // Đưa con trỏ về ô Mã số
            txtMaSo.Focus();
        }

        // ==========================================
        // 4. NÚT LƯU
        // ==========================================
        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // Xác nhận dữ liệu hợp lệ
                this.Validate();

                // Kết thúc chỉnh sửa
                bs.EndEdit();

                // Tạo lại CommandBuilder
                SqlCommandBuilder builder =
                    new SqlCommandBuilder(da);

                // Đẩy dữ liệu xuống SQL Server
                da.Update(dtSinhVien);

                MessageBox.Show("Đã lưu dữ liệu thành công!",
                                "Thông báo");
            }
            catch (Exception ex)
            {
                // Lỗi có thể do:
                // - Trùng MaSo
                // - Vi phạm khóa ngoại MaKhoa
                // - Sai kiểu dữ liệu

                MessageBox.Show("Lỗi CSDL: " + ex.Message);

                // Nạp lại dữ liệu để đồng bộ lại Grid
                dtSinhVien.Clear();
                da.Fill(dtSinhVien);
            }
        }

        // ==========================================
        // 5. NÚT XÓA
        // ==========================================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (bs.Count == 0 || bs.Current == null)
            {
                MessageBox.Show("Không có sinh viên nào để xóa.");
                return;
            }

            // Lấy dòng hiện tại
            DataRowView currentRow =
                (DataRowView)bs.Current;

            string tenSV =
                currentRow["HoTen"].ToString();

            // Hỏi xác nhận
            DialogResult result =
                MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa sinh viên {tenSV} không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // Xóa khỏi BindingSource (RAM)
                    bs.RemoveCurrent();

                    // Tạo lại CommandBuilder
                    SqlCommandBuilder builder =
                        new SqlCommandBuilder(da);

                    // Cập nhật xuống SQL Server
                    da.Update(dtSinhVien);

                    MessageBox.Show("Đã xóa sinh viên thành công!",
                                    "Thông báo");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message);

                    // Khôi phục dữ liệu nếu lỗi
                    dtSinhVien.Clear();
                    da.Fill(dtSinhVien);
                }
            }
        }
    }
}