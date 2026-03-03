using System;
using System.Windows.Forms;

namespace Lab_04_treeview
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            treeView1.ImageList = imageIcon; // Nhớ đảm bảo tên imageIcon đúng với bên design

            // ==========================================
            // PHẦN 1: KÝ TỰ ĐẶC BIỆT
            // ==========================================
            // Chỉ cần gõ tiếng Việt trực tiếp vào đây
            TreeNode goc = treeView1.Nodes.Add("Ký tự đặc biệt");
            goc.ImageIndex = 2;
            goc.SelectedImageIndex = 2;

            TreeNode gocCong = goc.Nodes.Add("Cộng (+)"); // Bạn có thể thêm mô tả tiếng Việt
            TreeNode gocTru = goc.Nodes.Add("Trừ (-)");
            TreeNode gocNhan = goc.Nodes.Add("Nhân (*)");
            TreeNode gocChia = goc.Nodes.Add("Chia (/)");

            gocCong.ImageIndex = 4; gocCong.SelectedImageIndex = 5;
            gocTru.ImageIndex = 3; gocTru.SelectedImageIndex = 5;
            gocNhan.ImageIndex = 5; gocNhan.SelectedImageIndex = 5;
            gocChia.ImageIndex = 0; gocChia.SelectedImageIndex = 5;

            // ==========================================
            // PHẦN 2: KÝ TỰ (a -> z)
            // ==========================================
            TreeNode gockytu = treeView1.Nodes.Add("Ký tự");
            gockytu.ImageIndex = 2;
            gockytu.SelectedImageIndex = 2;

            for (char i = 'a'; i <= 'z'; i++)
            {
                gockytu.Nodes.Add(i.ToString()).SelectedImageIndex = 5;
                // Viết tắt: vừa add vừa set thuộc tính nếu muốn code ngắn
            }

            // ==========================================
            // PHẦN 3: DÃY SỐ (0 -> 9)
            // ==========================================
            TreeNode gocdayso = treeView1.Nodes.Add("Dãy số");
            gocdayso.ImageIndex = 2;
            gocdayso.SelectedImageIndex = 2;

            for (int i = 0; i <= 9; i++)
            {
                gocdayso.Nodes.Add(i.ToString()).SelectedImageIndex = 5;
            }

            treeView1.ExpandAll();
        }
    }
}