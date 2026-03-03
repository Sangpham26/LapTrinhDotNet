using System.Globalization;   // Dùng để xử lý định dạng ngày tháng (ParseExact)

namespace lab_07
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent(); // Khởi tạo toàn bộ control trên Form
        }

        // ======================================================
        // 1. FORM LOAD – TẠO DỮ LIỆU MẪU
        // ======================================================
        private void Form1_Load(object sender, EventArgs e)
        {
            // Tạo 4 dòng dữ liệu mẫu
            for (int i = 1; i < 5; i++)
            {
                // Tạo một dòng mới trong ListView
                ListViewItem item = new ListViewItem();

                // Cột đầu tiên (Text chính)
                item.Text = "Phạm Ngọc " + i.ToString();

                // Các cột phụ (SubItems)
                item.SubItems.Add("26/06/200" + i);     // Ngày sinh
                item.SubItems.Add("Địa chỉ " + i);      // Địa chỉ
                item.SubItems.Add("012345678" + i);     // SĐT

                // Thêm dòng vào ListView
                lvThongTinChung.Items.Add(item);
            }
        }

        // Sự kiện khi chọn dòng (hiện đang để trống)
        private void lvThongTinChung_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        // ======================================================
        // 2. NÚT THÊM
        // ======================================================
        private void btThem_Click(object sender, EventArgs e)
        {
            // Kiểm tra họ tên có nhập không
            if (txtHoTen.Text.Trim().Length > 0)
            {
                // Tạo dòng mới
                ListViewItem item = new ListViewItem();

                // Cột 1: Họ tên
                item.Text = txtHoTen.Text;

                // Cột 2: Ngày sinh (định dạng dd/MM/yyyy)
                item.SubItems.Add(dtpNgaySinh.Value.ToString("dd/MM/yyyy"));

                // Cột 3: Địa chỉ
                item.SubItems.Add(txtDiaChi.Text);

                // Cột 4: SĐT
                item.SubItems.Add(txtSDT.Text);

                // Thêm vào ListView
                lvThongTinChung.Items.Add(item);
            }
            else
            {
                // Nếu chưa nhập họ tên → báo lỗi
                MessageBox.Show("Chưa nhập họ tên");
                txtHoTen.Focus();
                return;
            }
        }

        // ======================================================
        // 3. CHỌN 1 DÒNG → HIỂN THỊ LÊN TEXTBOX
        // ======================================================
        private void chonMotDong(object sender, EventArgs e)
        {
            // Kiểm tra có dòng nào được chọn không
            if (lvThongTinChung.SelectedItems.Count > 0)
            {
                // Lấy dòng đầu tiên đang chọn

                // Cột 0: Họ tên
                txtHoTen.Text = lvThongTinChung.SelectedItems[0].SubItems[0].Text;

                // Cột 1: Ngày sinh (đang là chuỗi)
                var dateText = lvThongTinChung.SelectedItems[0].SubItems[1].Text;

                // Chuyển chuỗi thành DateTime đúng định dạng dd/MM/yyyy
                dtpNgaySinh.Value =
                    DateTime.ParseExact(
                        dateText,
                        "dd/MM/yyyy",
                        CultureInfo.InvariantCulture);

                // Cột 2: Địa chỉ
                txtDiaChi.Text = lvThongTinChung.SelectedItems[0].SubItems[2].Text;

                // Cột 3: SĐT
                txtSDT.Text = lvThongTinChung.SelectedItems[0].SubItems[3].Text;
            }
        }

        // ======================================================
        // 4. NÚT XÓA
        // ======================================================
        private void btXoa_Click(object sender, EventArgs e)
        {
            // Hỏi xác nhận
            DialogResult result =
                MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Lặp qua tất cả dòng đang chọn
                foreach (ListViewItem item in lvThongTinChung.SelectedItems)
                {
                    // Xóa khỏi ListView
                    lvThongTinChung.Items.Remove(item);

                    // Xóa trắng các ô nhập
                    txtHoTen.Clear();
                    txtDiaChi.Clear();
                    txtSDT.Clear();

                    // Đặt ngày sinh về hôm nay
                    dtpNgaySinh.Value = DateTime.Now;
                }
            }
        }

        // ======================================================
        // 5. NÚT SỬA
        // ======================================================
        private void btSua_Click(object sender, EventArgs e)
        {
            // Kiểm tra có dòng được chọn không
            if (lvThongTinChung.SelectedItems.Count > 0)
            {
                // Cập nhật lại từng cột của dòng được chọn

                lvThongTinChung.SelectedItems[0].SubItems[0].Text = txtHoTen.Text;

                lvThongTinChung.SelectedItems[0].SubItems[1].Text =
                    dtpNgaySinh.Value.ToString("dd/MM/yyyy");

                lvThongTinChung.SelectedItems[0].SubItems[2].Text = txtDiaChi.Text;

                lvThongTinChung.SelectedItems[0].SubItems[3].Text = txtSDT.Text;
            }

            // Sau khi sửa xong → xóa trắng ô nhập
            txtHoTen.Clear();
            txtDiaChi.Clear();
            txtSDT.Clear();
            dtpNgaySinh.Value = DateTime.Now;
        }

        // ======================================================
        // 6. NÚT THOÁT
        // ======================================================
        private void btThoat_Click(object sender, EventArgs e)
        {
            // Hỏi xác nhận trước khi thoát
            DialogResult result =
                MessageBox.Show(
                    "Bạn có chắc chắn muốn thoát không?",
                    "Xác nhận thoát",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Thoát toàn bộ chương trình
                Application.Exit();
            }
            else
            {
                return;
            }
        }
    }
}