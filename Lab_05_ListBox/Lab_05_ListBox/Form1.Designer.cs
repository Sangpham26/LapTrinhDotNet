namespace Lab_05_ListBox
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            btnThem = new Button();
            txtTongTien = new TextBox();
            label7 = new Label();
            btnThoat = new Button();
            btnTinhTien = new Button();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            numericUpDown1 = new NumericUpDown();
            label2 = new Label();
            ckbChupHinh = new CheckBox();
            ckbTayTrang = new CheckBox();
            ckbCaoVoi = new CheckBox();
            txtKhachHang = new TextBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            btnXoa = new Button();
            btnTai = new Button();
            btnLuu = new Button();
            ListBoxCustomer = new ListBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(txtTongTien);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Controls.Add(btnTinhTien);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(numericUpDown1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(ckbChupHinh);
            groupBox1.Controls.Add(ckbTayTrang);
            groupBox1.Controls.Add(ckbCaoVoi);
            groupBox1.Controls.Add(txtKhachHang);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(10, 9);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(330, 256);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "QL Thanh Toan";
            // 
            // btnThem
            // 
            btnThem.Location = new Point(165, 182);
            btnThem.Margin = new Padding(3, 2, 3, 2);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(140, 22);
            btnThem.TabIndex = 15;
            btnThem.Text = "Them vao danh sach";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // txtTongTien
            // 
            txtTongTien.BackColor = SystemColors.Highlight;
            txtTongTien.ForeColor = Color.White;
            txtTongTien.Location = new Point(93, 150);
            txtTongTien.Margin = new Padding(3, 2, 3, 2);
            txtTongTien.Name = "txtTongTien";
            txtTongTien.ReadOnly = true;
            txtTongTien.Size = new Size(213, 23);
            txtTongTien.TabIndex = 14;
            txtTongTien.TextAlign = HorizontalAlignment.Right;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(14, 152);
            label7.Name = "label7";
            label7.Size = new Size(60, 15);
            label7.TabIndex = 13;
            label7.Text = "Tong Tien";
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(60, 217);
            btnThoat.Margin = new Padding(3, 2, 3, 2);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(193, 22);
            btnThoat.TabIndex = 12;
            btnThoat.Text = "Thoat";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnTinhTien
            // 
            btnTinhTien.Location = new Point(0, 182);
            btnTinhTien.Margin = new Padding(3, 2, 3, 2);
            btnTinhTien.Name = "btnTinhTien";
            btnTinhTien.Size = new Size(140, 22);
            btnTinhTien.TabIndex = 11;
            btnTinhTien.Text = "Tinh Tong Tien";
            btnTinhTien.UseVisualStyleBackColor = true;
            btnTinhTien.Click += btnTinhTien_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(248, 124);
            label6.Name = "label6";
            label6.Size = new Size(56, 15);
            label6.TabIndex = 10;
            label6.Text = "100.000 d";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(242, 99);
            label5.Name = "label5";
            label5.Size = new Size(56, 15);
            label5.TabIndex = 9;
            label5.Text = "200.000 d";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(242, 76);
            label4.Name = "label4";
            label4.Size = new Size(65, 15);
            label4.TabIndex = 8;
            label4.Text = "1.200.000 d";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(242, 54);
            label3.Name = "label3";
            label3.Size = new Size(56, 15);
            label3.TabIndex = 7;
            label3.Text = "150.000 d";
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(89, 123);
            numericUpDown1.Margin = new Padding(3, 2, 3, 2);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(131, 23);
            numericUpDown1.TabIndex = 6;
            numericUpDown1.TextAlign = HorizontalAlignment.Right;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 124);
            label2.Name = "label2";
            label2.Size = new Size(64, 15);
            label2.TabIndex = 5;
            label2.Text = "Tram Rang";
            // 
            // ckbChupHinh
            // 
            ckbChupHinh.AutoSize = true;
            ckbChupHinh.Location = new Point(14, 96);
            ckbChupHinh.Margin = new Padding(3, 2, 3, 2);
            ckbChupHinh.Name = "ckbChupHinh";
            ckbChupHinh.Size = new Size(72, 19);
            ckbChupHinh.TabIndex = 4;
            ckbChupHinh.Text = "X-quang";
            ckbChupHinh.UseVisualStyleBackColor = true;
            // 
            // ckbTayTrang
            // 
            ckbTayTrang.AutoSize = true;
            ckbTayTrang.Location = new Point(14, 74);
            ckbTayTrang.Margin = new Padding(3, 2, 3, 2);
            ckbTayTrang.Name = "ckbTayTrang";
            ckbTayTrang.Size = new Size(77, 19);
            ckbTayTrang.TabIndex = 3;
            ckbTayTrang.Text = "Tay Trang";
            ckbTayTrang.UseVisualStyleBackColor = true;
            // 
            // ckbCaoVoi
            // 
            ckbCaoVoi.AutoSize = true;
            ckbCaoVoi.Location = new Point(14, 51);
            ckbCaoVoi.Margin = new Padding(3, 2, 3, 2);
            ckbCaoVoi.Name = "ckbCaoVoi";
            ckbCaoVoi.Size = new Size(69, 19);
            ckbCaoVoi.TabIndex = 2;
            ckbCaoVoi.Text = "Cao Voi ";
            ckbCaoVoi.UseVisualStyleBackColor = true;
            // 
            // txtKhachHang
            // 
            txtKhachHang.Location = new Point(112, 18);
            txtKhachHang.Margin = new Padding(3, 2, 3, 2);
            txtKhachHang.Name = "txtKhachHang";
            txtKhachHang.Size = new Size(194, 23);
            txtKhachHang.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(5, 20);
            label1.Name = "label1";
            label1.Size = new Size(94, 15);
            label1.TabIndex = 0;
            label1.Text = "Ten Khach Hang";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnXoa);
            groupBox2.Controls.Add(btnTai);
            groupBox2.Controls.Add(btnLuu);
            groupBox2.Controls.Add(ListBoxCustomer);
            groupBox2.Location = new Point(346, 9);
            groupBox2.Margin = new Padding(3, 2, 3, 2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 2, 3, 2);
            groupBox2.Size = new Size(352, 256);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh Sach";
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(145, 208);
            btnXoa.Margin = new Padding(3, 2, 3, 2);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(82, 22);
            btnXoa.TabIndex = 3;
            btnXoa.Text = "Xoa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnTai
            // 
            btnTai.Location = new Point(245, 208);
            btnTai.Margin = new Padding(3, 2, 3, 2);
            btnTai.Name = "btnTai";
            btnTai.Size = new Size(82, 22);
            btnTai.TabIndex = 2;
            btnTai.Text = "Tai";
            btnTai.UseVisualStyleBackColor = true;
            btnTai.Click += btnTai_Click;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(38, 208);
            btnLuu.Margin = new Padding(3, 2, 3, 2);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(82, 22);
            btnLuu.TabIndex = 1;
            btnLuu.Text = "Luu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // ListBoxCustomer
            // 
            ListBoxCustomer.FormattingEnabled = true;
            ListBoxCustomer.ItemHeight = 15;
            ListBoxCustomer.Location = new Point(27, 36);
            ListBoxCustomer.Margin = new Padding(3, 2, 3, 2);
            ListBoxCustomer.Name = "ListBoxCustomer";
            ListBoxCustomer.Size = new Size(317, 169);
            ListBoxCustomer.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 274);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private CheckBox ckbChupHinh;
        private CheckBox ckbTayTrang;
        private CheckBox ckbCaoVoi;
        private TextBox txtKhachHang;
        private Label label1;
        private GroupBox groupBox2;
        private NumericUpDown numericUpDown1;
        private Label label2;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label6;
        private Button btnThoat;
        private Button btnTinhTien;
        private Button btnLuu;
        private ListBox ListBoxCustomer;
        private Label label7;
        private Button btnTai;
        private Button btnThem;
        private TextBox txtTongTien;
        private Button btnXoa;
    }
}
