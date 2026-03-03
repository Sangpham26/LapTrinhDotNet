using System;
using System.Windows.Forms;

namespace frmSinhvien
{
    public partial class frmSinhVien : Form
    {
        public frmSinhVien()
        {
            InitializeComponent();
        }

        // Nút Cập nhật: Thêm tên vào danh sách ban đầu
        private void btCapnhat_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtHoten.Text))
            {
                lstBandau.Items.Add(txtHoten.Text);
                txtHoten.Text = "";
                txtHoten.Focus();
            }
        }

        // Nút > : Chuyển các mục ĐANG CHỌN từ Trái sang Phải
        private void btTraisangphai_Click(object sender, EventArgs e)
        {
            // Bước 1: Thêm các mục đang chọn sang bên phải
            foreach (object item in lstBandau.SelectedItems)
            {
                lstKetqua.Items.Add(item);
            }

            // Bước 2: Xóa các mục đó ở bên trái
            // Lưu ý: Phải dùng vòng lặp while để xóa an toàn, tránh lỗi nhảy index
            while (lstBandau.SelectedItems.Count > 0)
            {
                lstBandau.Items.Remove(lstBandau.SelectedItems[0]);
            }
        }

        // Nút < : Chuyển các mục ĐANG CHỌN từ Phải sang Trái
        private void btPhaisangtrai_Click(object sender, EventArgs e)
        {
            // Bước 1: Thêm các mục đang chọn về bên trái
            foreach (object item in lstKetqua.SelectedItems)
            {
                lstBandau.Items.Add(item);
            }

            // Bước 2: Xóa các mục đó ở bên phải
            while (lstKetqua.SelectedItems.Count > 0)
            {
                lstKetqua.Items.Remove(lstKetqua.SelectedItems[0]);
            }
        }

        // Nút >> : Chuyển TẤT CẢ từ Trái sang Phải
        private void btTatcatraisangphai_Click(object sender, EventArgs e)
        {
            // Bước 1: Chép toàn bộ sang phải
            // Dùng AddRange sẽ nhanh hơn vòng lặp for
            lstKetqua.Items.AddRange(lstBandau.Items);

            // Bước 2: Xóa sạch bên trái
            // SỬA LỖI: Không dùng RemoveAll(), mà dùng Clear()
            lstBandau.Items.Clear();
        }

        // Nút << : Chuyển TẤT CẢ từ Phải sang Trái
        private void btTatcaphaisangtrai_Click(object sender, EventArgs e)
        {
            // Bước 1: Chép toàn bộ về trái
            lstBandau.Items.AddRange(lstKetqua.Items);

            // Bước 2: Xóa sạch bên phải
            lstKetqua.Items.Clear();
        }

        // Nút Xóa: Xóa mục đang chọn ở danh sách Ban đầu (hoặc cả 2 tùy đề bài)
        private void btXoa_Click(object sender, EventArgs e)
        {
            // Hỏi xác nhận trước khi xóa
            if (MessageBox.Show("Bạn có muốn xóa các mục đang chọn?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Xóa ở lstBandau
                while (lstBandau.SelectedItems.Count > 0)
                {
                    lstBandau.Items.Remove(lstBandau.SelectedItems[0]);
                }

                // (Tùy chọn) Nếu muốn nút này xóa cả bên lstKetqua luôn thì thêm đoạn này:
                while (lstKetqua.SelectedItems.Count > 0)
                {
                    lstKetqua.Items.Remove(lstKetqua.SelectedItems[0]);
                }
            }
        }

        // Nút Kết thúc
        private void btKetthuc_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát chương trình?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}