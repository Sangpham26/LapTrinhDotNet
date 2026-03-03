namespace lab_08_StudentMS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            // 1. Khởi tạo form con
            FrmSinhVien f = new FrmSinhVien();

            // 2. QUAN TRỌNG: Gán form cha cho form con
            // 'this' ở đây chính là Form Chính hiện tại
            f.MdiParent = this;

            // 3. Hiển thị form con
            f.Show();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            // 1. Khởi tạo form con
            FrmKhoa f = new FrmKhoa();

            // 2. QUAN TRỌNG: Gán form cha cho form con
            // 'this' ở đây chính là Form Chính hiện tại
            f.MdiParent = this;

            // 3. Hiển thị form con
            f.Show();
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            // 1. Khởi tạo form con
            FrmMonHoc f = new FrmMonHoc();

            // 2. QUAN TRỌNG: Gán form cha cho form con
            // 'this' ở đây chính là Form Chính hiện tại
            f.MdiParent = this;

            // 3. Hiển thị form con
            f.Show();
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            // 1. Khởi tạo form con
            FrmKetQua f = new FrmKetQua();

            // 2. QUAN TRỌNG: Gán form cha cho form con
            // 'this' ở đây chính là Form Chính hiện tại
            f.MdiParent = this;

            // 3. Hiển thị form con
            f.Show();
        }
    }
}
