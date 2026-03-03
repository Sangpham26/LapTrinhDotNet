namespace lab_08_StudentMS
{
    partial class FrmSinhVien
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridViewSinhVien = new DataGridView();
            label1 = new Label();
            txtMaSo = new TextBox();
            txtHoTen = new TextBox();
            label2 = new Label();
            label4 = new Label();
            txtDienThoai = new TextBox();
            label5 = new Label();
            txtDiaChi = new TextBox();
            label6 = new Label();
            label7 = new Label();
            dtpNgaySinh = new DateTimePicker();
            groupBox1 = new GroupBox();
            rbtNu = new RadioButton();
            rbtNam = new RadioButton();
            cbbMaKhoa = new ComboBox();
            btnThem = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSinhVien).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewSinhVien
            // 
            dataGridViewSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSinhVien.Location = new Point(12, 178);
            dataGridViewSinhVien.Name = "dataGridViewSinhVien";
            dataGridViewSinhVien.Size = new Size(647, 260);
            dataGridViewSinhVien.TabIndex = 0;

            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 24);
            label1.Name = "label1";
            label1.Size = new Size(89, 15);
            label1.TabIndex = 1;
            label1.Text = "Mã số sinh viên";
            // 
            // txtMaSo
            // 
            txtMaSo.Location = new Point(117, 21);
            txtMaSo.Name = "txtMaSo";
            txtMaSo.Size = new Size(207, 23);
            txtMaSo.TabIndex = 2;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(117, 50);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(207, 23);
            txtHoTen.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 53);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 3;
            label2.Text = "Họ tên";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(22, 82);
            label4.Name = "label4";
            label4.Size = new Size(60, 15);
            label4.TabIndex = 5;
            label4.Text = "Ngày sinh";
            // 
            // txtDienThoai
            // 
            txtDienThoai.Location = new Point(452, 50);
            txtDienThoai.Name = "txtDienThoai";
            txtDienThoai.Size = new Size(207, 23);
            txtDienThoai.TabIndex = 12;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(357, 53);
            label5.Name = "label5";
            label5.Size = new Size(61, 15);
            label5.TabIndex = 11;
            label5.Text = "Điện thoại";
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(452, 21);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(207, 23);
            txtDiaChi.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(357, 24);
            label6.Name = "label6";
            label6.Size = new Size(43, 15);
            label6.TabIndex = 9;
            label6.Text = "Địa chỉ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(357, 85);
            label7.Name = "label7";
            label7.Size = new Size(53, 15);
            label7.TabIndex = 13;
            label7.Text = "Mã khoa";
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.Location = new Point(117, 79);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(207, 23);
            dtpNgaySinh.TabIndex = 15;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbtNu);
            groupBox1.Controls.Add(rbtNam);
            groupBox1.Location = new Point(22, 108);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(302, 50);
            groupBox1.TabIndex = 16;
            groupBox1.TabStop = false;
            groupBox1.Text = "Giới tính";
            // 
            // rbtNu
            // 
            rbtNu.AutoSize = true;
            rbtNu.Location = new Point(206, 22);
            rbtNu.Name = "rbtNu";
            rbtNu.Size = new Size(41, 19);
            rbtNu.TabIndex = 1;
            rbtNu.TabStop = true;
            rbtNu.Text = "Nữ";
            rbtNu.UseVisualStyleBackColor = true;
            // 
            // rbtNam
            // 
            rbtNam.AutoSize = true;
            rbtNam.Location = new Point(61, 22);
            rbtNam.Name = "rbtNam";
            rbtNam.Size = new Size(51, 19);
            rbtNam.TabIndex = 0;
            rbtNam.TabStop = true;
            rbtNam.Text = "Nam";
            rbtNam.UseVisualStyleBackColor = true;
            // 
            // cbbMaKhoa
            // 
            cbbMaKhoa.FormattingEnabled = true;
            cbbMaKhoa.Location = new Point(452, 82);
            cbbMaKhoa.Name = "cbbMaKhoa";
            cbbMaKhoa.Size = new Size(210, 23);
            cbbMaKhoa.TabIndex = 17;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(357, 130);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(75, 23);
            btnThem.TabIndex = 18;
            btnThem.Text = "Thêm ";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(438, 130);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(75, 23);
            btnLuu.TabIndex = 19;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(519, 130);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(75, 23);
            btnXoa.TabIndex = 20;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // FrmSinhVien
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(674, 450);
            Controls.Add(btnXoa);
            Controls.Add(btnLuu);
            Controls.Add(btnThem);
            Controls.Add(cbbMaKhoa);
            Controls.Add(groupBox1);
            Controls.Add(dtpNgaySinh);
            Controls.Add(label7);
            Controls.Add(txtDienThoai);
            Controls.Add(label5);
            Controls.Add(txtDiaChi);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(txtHoTen);
            Controls.Add(label2);
            Controls.Add(txtMaSo);
            Controls.Add(label1);
            Controls.Add(dataGridViewSinhVien);
            Name = "FrmSinhVien";
            Text = "FrmSinhVien";
            Load += FrmSinhVien_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewSinhVien).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewSinhVien;
        private Label label1;
        private TextBox txtMaSo;
        private TextBox txtHoTen;
        private Label label2;
        private Label label4;
        private TextBox txtDienThoai;
        private Label label5;
        private TextBox txtDiaChi;
        private Label label6;
        private Label label7;
        private DateTimePicker dtpNgaySinh;
        private GroupBox groupBox1;
        private RadioButton rbtNu;
        private RadioButton rbtNam;
        private ComboBox cbbMaKhoa;
        private Button btnThem;
        private Button btnLuu;
        private Button btnXoa;
    }
}