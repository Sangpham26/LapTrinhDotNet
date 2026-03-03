using System;
using System.Windows.Forms;

namespace lab_03
{
    public partial class FormBoiSo : Form
    {
        public FormBoiSo()
        {
            InitializeComponent();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtA.Text, out var a) || !int.TryParse(txtB.Text, out var b))
            {
                MessageBox.Show("Vui lòng nhập số nguyên hợp lệ cho A và B.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!radiobtnTimUSCLN.Checked && !radiobtnTimBSCNN.Checked)
            {
                MessageBox.Show("Vui lòng chọn chức năng cần tìm (USCLN hoặc BSCNN).", "Thiếu lựa chọn", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (radiobtnTimUSCLN.Checked)
            {
                var gcd = GreatestCommonDivisor(a, b);
                txtKetQua.Text = gcd.ToString();
            }
            else
            {
                if (a == 0 || b == 0)
                {
                    MessageBox.Show("BSCNN không xác định khi A hoặc B bằng 0.", "Giá trị không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var lcm = LeastCommonMultiple(a, b);
                txtKetQua.Text = lcm.ToString();
            }
        }

        private void btnSkip_Click(object sender, EventArgs e)
        {
            txtA.Clear();
            txtB.Clear();
            txtKetQua.Clear();
            radiobtnTimUSCLN.Checked = false;
            radiobtnTimBSCNN.Checked = false;
            txtA.Focus();
        }

        private void btnOut_Click(object sender, EventArgs e)
        {
            // 1. Hiển thị hộp thoại xác nhận
            DialogResult ketQua = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát chương trình không?", // Nội dung thông báo
                "Xác nhận",                                     // Tiêu đề của hộp thoại
                MessageBoxButtons.YesNo,                        // Hiển thị 2 nút: Yes và No
                MessageBoxIcon.Question                         // Hiển thị icon dấu chấm hỏi
            );

            // 2. Kiểm tra lựa chọn của người dùng
            if (ketQua == DialogResult.Yes)
            {
                // Nếu chọn Yes thì mới đóng Form
                Close();
            }
        }

        private static int GreatestCommonDivisor(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);

            while (b != 0)
            {
                var temp = b;
                b = a % b;
                a = temp;
            }

            return a;
        }

        private static int LeastCommonMultiple(int a, int b)
        {
            var gcd = GreatestCommonDivisor(a, b);
            return Math.Abs(a / gcd * b);
        }
    }
}
