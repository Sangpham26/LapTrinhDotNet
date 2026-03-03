using System.Globalization;

namespace lab_07
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 1; i < 5; i++)
            {
                ListViewItem item = new ListViewItem();
                item.Text = "Phạm Ngọc " + i.ToString();
                item.SubItems.Add("26/06/200" + i);
                item.SubItems.Add("Địa chỉ " + i.ToString());
                item.SubItems.Add("012345678" + i.ToString());
                lvThongTinChung.Items.Add(item);
            }
        }

        private void lvThongTinChung_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btThem_Click(object sender, EventArgs e)
        {
            if (txtHoTen.Text.Trim().Length > 0)
            {
                ListViewItem item = new ListViewItem();
                item.Text = txtHoTen.Text;
                item.SubItems.Add(dtpNgaySinh.Value.ToString("dd/MM/yyyy"));
                item.SubItems.Add(txtDiaChi.Text);
                item.SubItems.Add(txtSDT.Text);
                lvThongTinChung.Items.Add(item);
            }
            else
            {
                MessageBox.Show("Chưa nhập họ tên");
                txtHoTen.Focus();
                return;
            }

        }
        private void chonMotDong(object sender, EventArgs e)
        {
            if (lvThongTinChung.SelectedItems.Count > 0)
            {
                txtHoTen.Text = lvThongTinChung.SelectedItems[0].SubItems[0].Text;
                var dateText = lvThongTinChung.SelectedItems[0].SubItems[1].Text;
                dtpNgaySinh.Value = DateTime.ParseExact(dateText, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                txtDiaChi.Text = lvThongTinChung.SelectedItems[0].SubItems[2].Text;
                txtSDT.Text = lvThongTinChung.SelectedItems[0].SubItems[3].Text;
            }
        }

        private void btXoa_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                foreach (ListViewItem item in lvThongTinChung.SelectedItems)
                {
                    lvThongTinChung.Items.Remove(item);
                    txtHoTen.Clear();
                    txtDiaChi.Clear();
                    txtSDT.Clear();
                    dtpNgaySinh.Value = DateTime.Now;
                }
            }
        }

        private void btSua_Click(object sender, EventArgs e)
        {
            if (lvThongTinChung.SelectedItems.Count > 0)
            {
                lvThongTinChung.SelectedItems[0].SubItems[0].Text = txtHoTen.Text;
                lvThongTinChung.SelectedItems[0].SubItems[1].Text = dtpNgaySinh.Value.ToString("dd/MM/yyyy");
                lvThongTinChung.SelectedItems[0].SubItems[2].Text = txtDiaChi.Text;
                lvThongTinChung.SelectedItems[0].SubItems[3].Text = txtSDT.Text;
            }
            txtHoTen.Clear();
            txtDiaChi.Clear();
            txtSDT.Clear();
            dtpNgaySinh.Value = DateTime.Now;
        }

        private void btThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
            else
            {
                return;
            }
        }
    }
}
