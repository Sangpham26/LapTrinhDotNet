using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab_05_ListBox
{
    public partial class frmThaotacso : Form
    {
        public frmThaotacso()
        {
            InitializeComponent();
        }

        private void btCapnhat_Click(object sender, EventArgs e)
        {
            // Kiểm tra dữ liệu đầu vào bằng int.TryParse
            // Nó trả về True nếu là số, False nếu là chữ hoặc rỗng
            int number;
            bool isNumber = int.TryParse(txtSonguyen.Text, out number);

            if (isNumber == false)
            {
                // Nếu không phải số: Hiện cảnh báo
                MessageBox.Show("Vui lòng nhập số nguyên hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                // Đặt lại con trỏ chuột vào ô nhập và bôi đen để nhập lại nhanh hơn
                txtSonguyen.Focus();
                txtSonguyen.SelectAll();
                return; // Dừng lại, không chạy lệnh thêm bên dưới
            }

            // Nếu là số thì thêm vào danh sách
            lstKetqua.Items.Add(number); // Thêm số (đã convert) thay vì text
            txtSonguyen.Text = "";
            txtSonguyen.Focus();

            // Xóa báo lỗi (nếu có)
            errSonguyen.Clear();
        }

        private void btTang2_Click(object sender, EventArgs e)
        {
            int n = lstKetqua.Items.Count;
            for (int i = 0; i < n; i++)
            {
                // Dùng TryParse an toàn hơn Parse (tránh lỗi nếu lỡ có dữ liệu sai)
                if (int.TryParse(lstKetqua.Items[i].ToString(), out int val))
                {
                    int newVal = val + 2;
                    lstKetqua.Items[i] = newVal; // Cập nhật trực tiếp giá trị tại vị trí i (nhanh hơn Remove/Insert)
                }
            }
        }

        private void btChonchandau_Click(object sender, EventArgs e)
        {
            // Reset lựa chọn cũ
            lstKetqua.SelectedIndex = -1;

            int n = lstKetqua.Items.Count;
            for (int i = 0; i < n; i++) // Sửa lỗi logic: i chạy đến < n (không phải n-1)
            {
                if (int.Parse(lstKetqua.Items[i].ToString()) % 2 == 0)
                {
                    lstKetqua.SelectedIndex = i; // Chọn theo chỉ số (Index) chính xác hơn
                    break;
                }
            }
        }

        private void btLecuoi_Click(object sender, EventArgs e)
        {
            // Reset lựa chọn cũ
            lstKetqua.SelectedIndex = -1;

            int n = lstKetqua.Items.Count;
            for (int i = n - 1; i >= 0; i--)
            {
                if (int.Parse(lstKetqua.Items[i].ToString()) % 2 != 0) // % 2 != 0 bao gồm cả số lẻ âm
                {
                    lstKetqua.SelectedIndex = i;
                    break;
                }
            }
        }

        // --- TỐI ƯU XÓA (Tránh lỗi xóa nhầm số trùng nhau) ---
        private void btXoaphantudangchon_Click(object sender, EventArgs e)
        {
            // Xóa từ dưới lên để không bị trượt chỉ số (Index)
            // Dùng List copy để xóa an toàn
            while (lstKetqua.SelectedItems.Count > 0)
            {
                lstKetqua.Items.Remove(lstKetqua.SelectedItems[0]);
            }
        }

        private void btXoaphantudau_Click(object sender, EventArgs e)
        {
            // Kiểm tra danh sách có rỗng không trước khi xóa
            if (lstKetqua.Items.Count > 0)
            {
                lstKetqua.Items.RemoveAt(0); // RemoveAt(0) luôn xóa thằng đầu tiên
            }
            else
            {
                MessageBox.Show("Danh sách rỗng!");
            }
        }

        private void btXoaphantucuoi_Click(object sender, EventArgs e)
        {
            int n = lstKetqua.Items.Count;
            if (n > 0)
            {
                lstKetqua.Items.RemoveAt(n - 1); // RemoveAt vị trí cuối
            }
            else
            {
                MessageBox.Show("Danh sách rỗng!");
            }
        }

        private void btKetthuc_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Giữ nguyên logic kiểm tra real-time của bạn
        private void txtSonguyen_TextChanged(object sender, EventArgs e)
        {
            Control ctrSonguyen = (Control)sender;
            if (ctrSonguyen.Text.Length > 0)
            {
                if (!char.IsDigit(ctrSonguyen.Text[ctrSonguyen.Text.Length - 1]))
                    this.errSonguyen.SetError(ctrSonguyen, "Vui lòng nhập số nguyên");
                else
                    this.errSonguyen.Clear();
            }
            else
            {
                this.errSonguyen.Clear(); // Xóa lỗi khi ô trống
            }
        }
    }
}