using System;
using System.IO; // Cần thêm thư viện này để Lưu/Tải file
using System.Windows.Forms;

namespace Lab_05_ListBox
{
    public partial class Form1 : Form
    {
        // 1. Định nghĩa bảng giá (Dễ dàng sửa đổi sau này)
        const double GIA_CAO_VOI = 150000;    // Giá cũ 100k -> Mới 150k
        const double GIA_TAY_TRANG = 1200000; // Giá cũ 500k -> Mới 1.2tr
        const double GIA_CHUP_HINH = 200000;  // Giá cũ 250k -> Mới 200k
        const double GIA_TRAM_RANG = 100000;  // Giá cũ 80k  -> Mới 100k/cái

        public Form1()
        {
            InitializeComponent();
        }

        // Hàm thoát chương trình
        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có muốn thoát chương trình không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                Close();
            }
        }

        // Hàm tính tiền riêng biệt (trả về số tiền)
        private double CalculateTotal()
        {
            double total = 0;
            if (ckbCaoVoi.Checked) total += GIA_CAO_VOI;
            if (ckbTayTrang.Checked) total += GIA_TAY_TRANG;
            if (ckbChupHinh.Checked) total += GIA_CHUP_HINH;

            // Lấy giá trị từ NumericUpDown
            total += (double)numericUpDown1.Value * GIA_TRAM_RANG;

            return total;
        }

        // Sự kiện nút Tính Tiền
        private void btnTinhTien_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKhachHang.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKhachHang.Focus();
                return;
            }

            double total = CalculateTotal();
            // Hiển thị tiền có định dạng (ví dụ: 1,500,000)
            txtTongTien.Text = total.ToString("N0");
        }

        // Sự kiện nút Thêm vào ListBox
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKhachHang.Text))
            {
                MessageBox.Show("Chưa nhập tên khách hàng!", "Thông báo");
                return;
            }

            // Tự động tính tiền lại để đảm bảo chính xác khi bấm Thêm
            double total = CalculateTotal();
            txtTongTien.Text = total.ToString("N0");

            // Định dạng dòng thông tin: Tên - Tổng tiền
            string info = txtKhachHang.Text + " - " + total.ToString("N0");

            ListBoxCustomer.Items.Add(info);

            // (Tuỳ chọn) Xóa trắng form sau khi thêm để nhập người mới
            ResetForm();
        }

        // Hàm phụ để xóa trắng form (UX tốt hơn)
        private void ResetForm()
        {
            txtKhachHang.Clear();
            ckbCaoVoi.Checked = false;
            ckbTayTrang.Checked = false;
            ckbChupHinh.Checked = false;
            numericUpDown1.Value = 0;
            txtTongTien.Text = "0";
            txtKhachHang.Focus();
        }

        // Sự kiện nút Xóa
        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem có dòng nào được chọn không
            if (ListBoxCustomer.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Thông báo");
                return;
            }

            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn xóa khách hàng này?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            // Logic xóa phải nằm trong khối kiểm tra Yes
            if (dr == DialogResult.Yes)
            {
                ListBoxCustomer.Items.RemoveAt(ListBoxCustomer.SelectedIndex);
            }
        }

        // Sự kiện nút Lưu danh sách (Ghi ra file text)
        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter("danhsachkhachhang.txt"))
                {
                    foreach (var item in ListBoxCustomer.Items)
                    {
                        sw.WriteLine(item.ToString());
                    }
                }
                MessageBox.Show("Đã lưu danh sách thành công!", "Thông báo");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu file: " + ex.Message);
            }
        }

        // Sự kiện nút Tải danh sách (Đọc từ file text)
        private void btnTai_Click(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists("danhsachkhachhang.txt"))
                {
                    MessageBox.Show("Chưa có file dữ liệu nào được lưu!", "Thông báo");
                    return;
                }

                ListBoxCustomer.Items.Clear(); // Xóa danh sách hiện tại trước khi tải

                using (StreamReader sr = new StreamReader("danhsachkhachhang.txt"))
                {
                    string line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        ListBoxCustomer.Items.Add(line);
                    }
                }
                MessageBox.Show("Đã tải danh sách thành công!", "Thông báo");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đọc file: " + ex.Message);
            }
        }
    }
}