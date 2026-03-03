using System; // Thư viện hệ thống cơ bản
using System.Windows.Forms; // Thư viện dùng để tạo ứng dụng Windows Forms

namespace lab_03 // Namespace của project
{
    public partial class FormBoiSo : Form // Lớp FormBoiSo kế thừa từ Form
    {
        public FormBoiSo()
        {
            InitializeComponent(); // Khởi tạo các control trên Form
        }

        // ===== NÚT TÌM (USCLN / BSCNN) =====
        private void btnTim_Click(object sender, EventArgs e)
        {
            // Kiểm tra dữ liệu nhập vào có phải số nguyên không
            if (!int.TryParse(txtA.Text, out var a) ||
                !int.TryParse(txtB.Text, out var b))
            {
                MessageBox.Show(
                    "Vui lòng nhập số nguyên hợp lệ cho A và B.",
                    "Lỗi nhập liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return; // Thoát hàm nếu nhập sai
            }

            // Kiểm tra người dùng đã chọn chức năng chưa
            if (!radiobtnTimUSCLN.Checked && !radiobtnTimBSCNN.Checked)
            {
                MessageBox.Show(
                    "Vui lòng chọn chức năng cần tìm (USCLN hoặc BSCNN).",
                    "Thiếu lựa chọn",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return; // Thoát nếu chưa chọn
            }

            // Nếu chọn tìm USCLN
            if (radiobtnTimUSCLN.Checked)
            {
                var gcd = GreatestCommonDivisor(a, b); // Gọi hàm tính USCLN
                txtKetQua.Text = gcd.ToString();       // Hiển thị kết quả
            }
            else // Nếu chọn tìm BSCNN
            {
                // Kiểm tra trường hợp không hợp lệ (0)
                if (a == 0 || b == 0)
                {
                    MessageBox.Show(
                        "BSCNN không xác định khi A hoặc B bằng 0.",
                        "Giá trị không hợp lệ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                var lcm = LeastCommonMultiple(a, b); // Gọi hàm tính BSCNN
                txtKetQua.Text = lcm.ToString();     // Hiển thị kết quả
            }
        }

        // ===== NÚT RESET (SKIP) =====
        private void btnSkip_Click(object sender, EventArgs e)
        {
            txtA.Clear();  // Xóa nội dung ô A
            txtB.Clear();  // Xóa nội dung ô B
            txtKetQua.Clear(); // Xóa kết quả

            radiobtnTimUSCLN.Checked = false; // Bỏ chọn radio USCLN
            radiobtnTimBSCNN.Checked = false; // Bỏ chọn radio BSCNN

            txtA.Focus(); // Đưa con trỏ về ô nhập A
        }

        // ===== NÚT THOÁT =====
        private void btnOut_Click(object sender, EventArgs e)
        {
            // 1. Hiển thị hộp thoại xác nhận
            DialogResult ketQua = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát chương trình không?", // Nội dung
                "Xác nhận",                                         // Tiêu đề
                MessageBoxButtons.YesNo,                            // 2 nút Yes/No
                MessageBoxIcon.Question                             // Icon dấu hỏi
            );

            // 2. Kiểm tra người dùng chọn gì
            if (ketQua == DialogResult.Yes)
            {
                Close(); // Nếu chọn Yes thì đóng Form
            }
        }

        // ===== HÀM TÍNH USCLN (ƯỚC SỐ CHUNG LỚN NHẤT) =====
        private static int GreatestCommonDivisor(int a, int b)
        {
            a = Math.Abs(a); // Đảm bảo số dương
            b = Math.Abs(b); // Đảm bảo số dương

            // Thuật toán Euclid
            while (b != 0)
            {
                var temp = b;  // Lưu giá trị b tạm thời
                b = a % b;     // Lấy phần dư
                a = temp;      // Hoán đổi
            }

            return a; // Khi b = 0 thì a là USCLN
        }

        // ===== HÀM TÍNH BSCNN (BỘI SỐ CHUNG NHỎ NHẤT) =====
        private static int LeastCommonMultiple(int a, int b)
        {
            var gcd = GreatestCommonDivisor(a, b);
            // Gọi lại hàm tính USCLN

            return Math.Abs(a / gcd * b);
            // Công thức: BSCNN = |a × b| / USCLN
        }
    }
}