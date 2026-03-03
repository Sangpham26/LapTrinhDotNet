using System; // Thư viện hệ thống cơ bản
using System.Windows.Forms; // Thư viện dùng để tạo ứng dụng Windows Forms

namespace Lab_04_treeview // Tên namespace của project
{
    public partial class Form1 : Form // Lớp Form1 kế thừa từ Form
    {
        public Form1()
        {
            InitializeComponent(); // Khởi tạo các control trên Form
        }

        private void Form1_Load(object sender, EventArgs e) // Sự kiện khi Form được load
        {
            treeView1.ImageList = imageIcon;
            // Gán ImageList cho TreeView để sử dụng icon
            // Lưu ý: imageIcon phải đúng tên đã đặt trong Designer

            // ==========================================
            // PHẦN 1: KÝ TỰ ĐẶC BIỆT
            // ==========================================

            TreeNode goc = treeView1.Nodes.Add("Ký tự đặc biệt");
            // Tạo node gốc "Ký tự đặc biệt"

            goc.ImageIndex = 2;
            // Icon mặc định của node

            goc.SelectedImageIndex = 2;
            // Icon khi node được chọn

            TreeNode gocCong = goc.Nodes.Add("Cộng (+)");
            // Thêm node con "Cộng (+)"

            TreeNode gocTru = goc.Nodes.Add("Trừ (-)");
            // Thêm node con "Trừ (-)"

            TreeNode gocNhan = goc.Nodes.Add("Nhân (*)");
            // Thêm node con "Nhân (*)"

            TreeNode gocChia = goc.Nodes.Add("Chia (/)");
            // Thêm node con "Chia (/)"

            gocCong.ImageIndex = 4;
            gocCong.SelectedImageIndex = 5;
            // Thiết lập icon cho node "Cộng"

            gocTru.ImageIndex = 3;
            gocTru.SelectedImageIndex = 5;
            // Thiết lập icon cho node "Trừ"

            gocNhan.ImageIndex = 5;
            gocNhan.SelectedImageIndex = 5;
            // Thiết lập icon cho node "Nhân"

            gocChia.ImageIndex = 0;
            gocChia.SelectedImageIndex = 5;
            // Thiết lập icon cho node "Chia"

            // ==========================================
            // PHẦN 2: KÝ TỰ (a -> z)
            // ==========================================

            TreeNode gockytu = treeView1.Nodes.Add("Ký tự");
            // Tạo node gốc "Ký tự"

            gockytu.ImageIndex = 2;
            gockytu.SelectedImageIndex = 2;
            // Gán icon cho node gốc

            for (char i = 'a'; i <= 'z'; i++)
            // Vòng lặp từ ký tự a đến z
            {
                gockytu.Nodes.Add(i.ToString()).SelectedImageIndex = 5;
                // Thêm từng ký tự làm node con
                // ToString() chuyển char sang chuỗi
                // Đồng thời set icon khi được chọn
            }

            // ==========================================
            // PHẦN 3: DÃY SỐ (0 -> 9)
            // ==========================================

            TreeNode gocdayso = treeView1.Nodes.Add("Dãy số");
            // Tạo node gốc "Dãy số"

            gocdayso.ImageIndex = 2;
            gocdayso.SelectedImageIndex = 2;
            // Gán icon cho node gốc

            for (int i = 0; i <= 9; i++)
            // Vòng lặp từ 0 đến 9
            {
                gocdayso.Nodes.Add(i.ToString()).SelectedImageIndex = 5;
                // Thêm từng số làm node con
                // ToString() chuyển số sang chuỗi
                // Set icon khi được chọn
            }

            treeView1.ExpandAll();
            // Mở rộng (expand) toàn bộ các node khi Form load
        }
    }
}