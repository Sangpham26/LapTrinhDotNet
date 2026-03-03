using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace lab_06
{
    public partial class Form1 : Form
    {
        // 1. KHAI BÁO BIẾN TOÀN CỤC (LƯU TRỮ DỮ LIỆU GỐC)
        // Hai danh sách này đóng vai trò như "Cơ sở dữ liệu" trong bộ nhớ
        List<ListViewItem> danhSachGoc = new List<ListViewItem>();      // Dữ liệu gốc bên Trái
        List<ListViewItem> danhSachGocPhai = new List<ListViewItem>();  // Dữ liệu gốc bên Phải

        public Form1()
        {
            InitializeComponent();
            KhoiTaoListView();
        }

        // --- 2. CÁC HÀM KHỞI TẠO & HỖ TRỢ ---

        private void KhoiTaoListView()
        {
            // Setup ListView Trái
            lvDanhSachSinhVien.View = View.Details;
            lvDanhSachSinhVien.GridLines = true;
            lvDanhSachSinhVien.FullRowSelect = true;
            if (lvDanhSachSinhVien.Columns.Count == 0)
            {
                lvDanhSachSinhVien.Columns.Add("STT", 50);
                lvDanhSachSinhVien.Columns.Add("Mã SV", 100);
                lvDanhSachSinhVien.Columns.Add("Họ và tên", 200);
            }

            // Setup ListView Phải
            lvDaChon.View = View.Details;
            lvDaChon.GridLines = true;
            lvDaChon.FullRowSelect = true;
            if (lvDaChon.Columns.Count == 0)
            {
                lvDaChon.Columns.Add("STT", 50);
                lvDaChon.Columns.Add("Mã SV", 100);
                lvDaChon.Columns.Add("Họ và tên", 200);
            }
        }

        // Hàm cập nhật số thứ tự (1, 2, 3...)
        private void CapNhatSTT(ListView lv)
        {
            for (int i = 0; i < lv.Items.Count; i++)
            {
                lv.Items[i].Text = (i + 1).ToString();
            }
        }

        // Hàm đồng bộ từ Giao diện vào Biến Gốc (Chỉ dùng khi Thêm/Sửa/Xóa đơn thuần)
        private void DongBoDuLieuGoc()
        {
            danhSachGoc.Clear();
            foreach (ListViewItem item in lvDanhSachSinhVien.Items)
            {
                danhSachGoc.Add((ListViewItem)item.Clone());
            }

            danhSachGocPhai.Clear();
            foreach (ListViewItem item in lvDaChon.Items)
            {
                danhSachGocPhai.Add((ListViewItem)item.Clone());
            }
        }

        // Hàm xóa item khỏi danh sách gốc dựa theo Mã SV (Dùng khi Di chuyển)
        private void XoaKhoiDanhSachGoc(string maSV, List<ListViewItem> listCanXoa)
        {
            for (int i = 0; i < listCanXoa.Count; i++)
            {
                // So sánh Mã SV (cột 1)
                if (listCanXoa[i].SubItems[1].Text == maSV)
                {
                    listCanXoa.RemoveAt(i);
                    return; // Xóa xong thoát vòng lặp luôn
                }
            }
        }

        // --- 3. XỬ LÝ SỰ KIỆN NÚT BẤM ---

        // Nút CẬP NHẬT (Thêm mới hoặc Sửa)
        private void btCapNhat_Click(object sender, EventArgs e)
        {
            // QUAN TRỌNG: Nếu đang tìm kiếm, phải xóa tìm kiếm trước để tránh lỗi hiển thị
            if (!string.IsNullOrEmpty(txtTimKiem.Text))
            {
                txtTimKiem.Clear();
                // Load lại danh sách đầy đủ trước khi thêm
                lvDanhSachSinhVien.Items.Clear();
                foreach (var item in danhSachGoc) lvDanhSachSinhVien.Items.Add((ListViewItem)item.Clone());
            }

            // Kiểm tra nhập liệu
            if (string.IsNullOrWhiteSpace(txtMaSinhVien.Text) || string.IsNullOrWhiteSpace(txtHoVaTen.Text))
            {
                MessageBox.Show("Vui lòng nhập đủ thông tin!", "Thông báo");
                return;
            }

            string maSV = txtMaSinhVien.Text.Trim();
            string hoTen = txtHoVaTen.Text.Trim();
            bool daTonTai = false;

            // Kiểm tra xem Mã SV đã có chưa (để Sửa)
            foreach (ListViewItem item in lvDanhSachSinhVien.Items)
            {
                if (item.SubItems[1].Text == maSV)
                {
                    item.SubItems[2].Text = hoTen; // Sửa tên
                    daTonTai = true;
                    MessageBox.Show($"Đã cập nhật tên cho mã {maSV}", "Thành công");
                    break;
                }
            }

            // Nếu chưa có thì Thêm mới
            if (!daTonTai)
            {
                // Kiểm tra cả bên phải xem có trùng không (tuỳ logic, ở đây mình chỉ check bên trái để add)
                ListViewItem newItem = new ListViewItem((lvDanhSachSinhVien.Items.Count + 1).ToString());
                newItem.SubItems.Add(maSV);
                newItem.SubItems.Add(hoTen);
                lvDanhSachSinhVien.Items.Add(newItem);
            }

            // Reset ô nhập
            txtMaSinhVien.Clear();
            txtHoVaTen.Clear();
            txtMaSinhVien.Focus();

            // Lưu dữ liệu vào biến Gốc
            DongBoDuLieuGoc();
        }

        // Nút XÓA
        private void btXoa_Click(object sender, EventArgs e)
        {
            if (lvDanhSachSinhVien.SelectedItems.Count > 0)
            {
                if (MessageBox.Show("Xác nhận xóa?", "Thông báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    foreach (ListViewItem item in lvDanhSachSinhVien.SelectedItems)
                    {
                        lvDanhSachSinhVien.Items.Remove(item);
                    }
                    CapNhatSTT(lvDanhSachSinhVien);
                    DongBoDuLieuGoc(); // Cập nhật lại list gốc
                }
            }
        }

        // Nút TÌM KIẾM
        private void btTimKiem_Click_1(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.ToLower().Trim();

            // Nếu ô tìm kiếm rỗng -> Hiển thị lại toàn bộ từ danh sách gốc
            if (string.IsNullOrEmpty(tuKhoa))
            {
                // Phục hồi Trái
                lvDanhSachSinhVien.Items.Clear();
                foreach (var item in danhSachGoc) lvDanhSachSinhVien.Items.Add((ListViewItem)item.Clone());

                // Phục hồi Phải
                lvDaChon.Items.Clear();
                foreach (var item in danhSachGocPhai) lvDaChon.Items.Add((ListViewItem)item.Clone());

                return;
            }

            // Lọc Trái
            lvDanhSachSinhVien.Items.Clear();
            foreach (ListViewItem item in danhSachGoc)
            {
                if (item.SubItems[1].Text.ToLower().Contains(tuKhoa) || item.SubItems[2].Text.ToLower().Contains(tuKhoa))
                {
                    lvDanhSachSinhVien.Items.Add((ListViewItem)item.Clone());
                }
            }

            // Lọc Phải
            lvDaChon.Items.Clear();
            foreach (ListViewItem item in danhSachGocPhai)
            {
                if (item.SubItems[1].Text.ToLower().Contains(tuKhoa) || item.SubItems[2].Text.ToLower().Contains(tuKhoa))
                {
                    lvDaChon.Items.Add((ListViewItem)item.Clone());
                }
            }

            CapNhatSTT(lvDanhSachSinhVien);
            CapNhatSTT(lvDaChon);
        }

        // --- 4. CÁC NÚT DI CHUYỂN (LOGIC AN TOÀN - KHÔNG MẤT DỮ LIỆU) ---

        // Nút > (Sang Phải)
        private void btSangPhai_Click(object sender, EventArgs e)
        {
            if (lvDanhSachSinhVien.SelectedItems.Count == 0) return;

            foreach (ListViewItem item in lvDanhSachSinhVien.SelectedItems)
            {
                // 1. Chuyển trên giao diện
                lvDaChon.Items.Add((ListViewItem)item.Clone());
                lvDanhSachSinhVien.Items.Remove(item);

                // 2. Chuyển trong dữ liệu gốc (Backup)
                danhSachGocPhai.Add((ListViewItem)item.Clone());
                XoaKhoiDanhSachGoc(item.SubItems[1].Text, danhSachGoc);
            }

            CapNhatSTT(lvDanhSachSinhVien);
            CapNhatSTT(lvDaChon);
        }

        // Nút < (Sang Trái)
        private void btSangTrai_Click(object sender, EventArgs e)
        {
            if (lvDaChon.SelectedItems.Count == 0) return;

            foreach (ListViewItem item in lvDaChon.SelectedItems)
            {
                // 1. Chuyển trên giao diện
                lvDanhSachSinhVien.Items.Add((ListViewItem)item.Clone());
                lvDaChon.Items.Remove(item);

                // 2. Chuyển trong dữ liệu gốc
                danhSachGoc.Add((ListViewItem)item.Clone());
                XoaKhoiDanhSachGoc(item.SubItems[1].Text, danhSachGocPhai);
            }

            CapNhatSTT(lvDanhSachSinhVien);
            CapNhatSTT(lvDaChon);
        }

        // Nút >> (Tất cả sang Phải)
        private void btTatCaSangPhai_Click(object sender, EventArgs e)
        {
            // Lưu ý: Chỉ chuyển những người ĐANG HIỆN trên màn hình (đề phòng đang lọc tìm kiếm)
            foreach (ListViewItem item in lvDanhSachSinhVien.Items)
            {
                lvDaChon.Items.Add((ListViewItem)item.Clone());

                // Cập nhật vào gốc
                danhSachGocPhai.Add((ListViewItem)item.Clone());
                XoaKhoiDanhSachGoc(item.SubItems[1].Text, danhSachGoc);
            }
            lvDanhSachSinhVien.Items.Clear(); // Xóa sạch bên trái
            CapNhatSTT(lvDaChon);
        }

        // Nút << (Tất cả sang Trái)
        private void btTatCaSangTrai_Click(object sender, EventArgs e)
        {
            foreach (ListViewItem item in lvDaChon.Items)
            {
                lvDanhSachSinhVien.Items.Add((ListViewItem)item.Clone());

                // Cập nhật vào gốc
                danhSachGoc.Add((ListViewItem)item.Clone());
                XoaKhoiDanhSachGoc(item.SubItems[1].Text, danhSachGocPhai);
            }
            lvDaChon.Items.Clear(); // Xóa sạch bên phải
            CapNhatSTT(lvDanhSachSinhVien);
        }

        // Nút THOÁT
        private void btThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}