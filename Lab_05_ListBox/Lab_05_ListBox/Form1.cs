using System;
using System.IO; // Thư viện dùng để thao tác với file (lưu / đọc file)
using System.Windows.Forms;

namespace Lab_05_ListBox
{
    public partial class Form1 : Form
    {

        // ===== KHAI BÁO HẰNG SỐ GIÁ TIỀN DỊCH VỤ =====
        const double GIA_CAO_VOI = 150000;    // Giá cạo vôi
        const double GIA_TAY_TRANG = 1200000; // Giá tẩy trắng
        const double GIA_CHUP_HINH = 200000;  // Giá chụp hình
        const double GIA_TRAM_RANG = 100000;  // Giá trám 1 răng

        public Form1()
        {
            InitializeComponent(); // Khởi tạo toàn bộ control trên Form
        }

        // ===== NÚT THOÁT CHƯƠNG TRÌNH =====
        private void btnThoat_Click(object sender, EventArgs e)
        {
            // Hiển thị hộp thoại xác nhận
            DialogResult dr = MessageBox.Show("Bạn có muốn thoát chương trình không?",
                                              "Xác nhận",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Question);

            // Nếu người dùng chọn Yes thì đóng Form
            if (dr == DialogResult.Yes)
            {
                Close(); // Đóng chương trình
            }
        }

        // ===== HÀM TÍNH TỔNG TIỀN (TÁCH RIÊNG ĐỂ TÁI SỬ DỤNG) =====
        private double CalculateTotal()
        {
            double total = 0; // Biến lưu tổng tiền

            // Nếu checkbox được chọn thì cộng tiền tương ứng
            if (ckbCaoVoi.Checked) total += GIA_CAO_VOI;
            if (ckbTayTrang.Checked) total += GIA_TAY_TRANG;
            if (ckbChupHinh.Checked) total += GIA_CHUP_HINH;

            // Lấy số lượng răng từ NumericUpDown
            // Nhân với giá trám 1 răng
            total += (double)numericUpDown1.Value * GIA_TRAM_RANG;

            return total; // Trả về tổng tiền
        }

        // ===== NÚT TÍNH TIỀN =====
        private void btnTinhTien_Click(object sender, EventArgs e)
        {
            // Kiểm tra tên khách hàng có rỗng không
            if (string.IsNullOrWhiteSpace(txtKhachHang.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng!",
                                "Cảnh báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                txtKhachHang.Focus(); // Đưa con trỏ về ô nhập tên
                return; // Thoát khỏi hàm
            }

            // Gọi hàm tính tiền
            double total = CalculateTotal();

            // Hiển thị tiền có định dạng (1,000,000)
            txtTongTien.Text = total.ToString("N0");
        }

        // ===== NÚT THÊM VÀO LISTBOX =====
        private void btnThem_Click(object sender, EventArgs e)
        {
            // Kiểm tra tên khách hàng
            if (string.IsNullOrWhiteSpace(txtKhachHang.Text))
            {
                MessageBox.Show("Chưa nhập tên khách hàng!", "Thông báo");
                return;
            }

            // Tính tiền lại để đảm bảo dữ liệu chính xác
            double total = CalculateTotal();

            // Hiển thị tổng tiền lên textbox
            txtTongTien.Text = total.ToString("N0");

            // Tạo chuỗi thông tin: Tên - Tổng tiền
            string info = txtKhachHang.Text + " - " + total.ToString("N0");

            // Thêm chuỗi vào ListBox
            ListBoxCustomer.Items.Add(info);

            // Xóa trắng form để nhập khách hàng mới
            ResetForm();
        }

        // ===== HÀM RESET FORM (CẢI THIỆN TRẢI NGHIỆM NGƯỜI DÙNG) =====
        private void ResetForm()
        {
            txtKhachHang.Clear();          // Xóa tên khách hàng
            ckbCaoVoi.Checked = false;     // Bỏ chọn cạo vôi
            ckbTayTrang.Checked = false;   // Bỏ chọn tẩy trắng
            ckbChupHinh.Checked = false;   // Bỏ chọn chụp hình
            numericUpDown1.Value = 0;      // Đặt số răng = 0
            txtTongTien.Text = "0";        // Đặt tổng tiền = 0
            txtKhachHang.Focus();          // Đưa con trỏ về ô nhập tên
        }

        // ===== NÚT XÓA KHÁCH HÀNG =====
        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Kiểm tra có dòng nào được chọn không
            if (ListBoxCustomer.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Thông báo");
                return;
            }

            // Hiển thị hộp thoại xác nhận xóa
            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn xóa khách hàng này?",
                                              "Xác nhận xóa",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Question);

            // Nếu chọn Yes thì xóa
            if (dr == DialogResult.Yes)
            {
                ListBoxCustomer.Items.RemoveAt(ListBoxCustomer.SelectedIndex);
            }
        }

        // ===== NÚT LƯU DANH SÁCH RA FILE TEXT =====
        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // Tạo StreamWriter để ghi file
                using (StreamWriter sw = new StreamWriter("danhsachkhachhang.txt"))
                {
                    // Ghi từng dòng trong ListBox vào file
                    foreach (var item in ListBoxCustomer.Items)
                    {
                        sw.WriteLine(item.ToString());
                    }
                }

                MessageBox.Show("Đã lưu danh sách thành công!", "Thông báo");
            }
            catch (Exception ex)
            {
                // Bắt lỗi nếu có sự cố khi ghi file
                MessageBox.Show("Lỗi khi lưu file: " + ex.Message);
            }
        }

        // ===== NÚT TẢI DANH SÁCH TỪ FILE =====
        private void btnTai_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra file có tồn tại không
                if (!File.Exists("danhsachkhachhang.txt"))
                {
                    MessageBox.Show("Chưa có file dữ liệu nào được lưu!", "Thông báo");
                    return;
                }

                // Xóa danh sách hiện tại trước khi tải
                ListBoxCustomer.Items.Clear();

                // Đọc file bằng StreamReader
                using (StreamReader sr = new StreamReader("danhsachkhachhang.txt"))
                {
                    string line;

                    // Đọc từng dòng cho đến khi hết file
                    while ((line = sr.ReadLine()) != null)
                    {
                        ListBoxCustomer.Items.Add(line);
                    }
                }

                MessageBox.Show("Đã tải danh sách thành công!", "Thông báo");
            }
            catch (Exception ex)
            {
                // Bắt lỗi nếu có sự cố khi đọc file
                MessageBox.Show("Lỗi khi đọc file: " + ex.Message);
            }
        }
    }
}