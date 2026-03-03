namespace lab_07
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
            label1 = new Label();
            groupBox1 = new GroupBox();
            dtpNgaySinh = new DateTimePicker();
            label5 = new Label();
            txtDiaChi = new TextBox();
            label4 = new Label();
            txtSDT = new TextBox();
            label3 = new Label();
            txtHoTen = new TextBox();
            label2 = new Label();
            btXoa = new Button();
            btThem = new Button();
            btSua = new Button();
            btThoat = new Button();
            groupBox2 = new GroupBox();
            lvThongTinChung = new ListView();
            clHoTen = new ColumnHeader();
            clNgaySinh = new ColumnHeader();
            clDiaChi = new ColumnHeader();
            clSDT = new ColumnHeader();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.HotTrack;
            label1.Location = new Point(41, 19);
            label1.Name = "label1";
            label1.Size = new Size(579, 55);
            label1.TabIndex = 0;
            label1.Text = "DANH MỤC NHÂN VIÊN";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dtpNgaySinh);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtDiaChi);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtSDT);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtHoTen);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(43, 95);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(577, 100);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin chi tiếy";
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.Location = new Point(72, 53);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(190, 23);
            dtpNgaySinh.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 59);
            label5.Name = "label5";
            label5.Size = new Size(60, 15);
            label5.TabIndex = 9;
            label5.Text = "Ngày sinh";
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(335, 51);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(204, 23);
            txtDiaChi.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(268, 59);
            label4.Name = "label4";
            label4.Size = new Size(43, 15);
            label4.TabIndex = 8;
            label4.Text = "Địa chỉ";
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(335, 22);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(204, 23);
            txtSDT.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(268, 30);
            label3.Name = "label3";
            label3.Size = new Size(61, 15);
            label3.TabIndex = 6;
            label3.Text = "Điện thoại";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(55, 23);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(207, 23);
            txtHoTen.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 31);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 4;
            label2.Text = "Họ tên";
            // 
            // btXoa
            // 
            btXoa.Font = new Font("Microsoft Sans Serif", 8.25F);
            btXoa.Location = new Point(383, 214);
            btXoa.Name = "btXoa";
            btXoa.Size = new Size(75, 23);
            btXoa.TabIndex = 2;
            btXoa.Text = "Xóa";
            btXoa.UseVisualStyleBackColor = true;
            btXoa.Click += btXoa_Click;
            // 
            // btThem
            // 
            btThem.Font = new Font("Microsoft Sans Serif", 8.25F);
            btThem.Location = new Point(302, 214);
            btThem.Name = "btThem";
            btThem.Size = new Size(75, 23);
            btThem.TabIndex = 3;
            btThem.Text = "Thêm";
            btThem.UseVisualStyleBackColor = true;
            btThem.Click += btThem_Click;
            // 
            // btSua
            // 
            btSua.Location = new Point(464, 214);
            btSua.Name = "btSua";
            btSua.Size = new Size(75, 23);
            btSua.TabIndex = 4;
            btSua.Text = "Sửa";
            btSua.UseVisualStyleBackColor = true;
            btSua.Click += btSua_Click;
            // 
            // btThoat
            // 
            btThoat.Location = new Point(545, 214);
            btThoat.Name = "btThoat";
            btThoat.Size = new Size(75, 23);
            btThoat.TabIndex = 5;
            btThoat.Text = "Thoát";
            btThoat.UseVisualStyleBackColor = true;
            btThoat.Click += btThoat_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lvThongTinChung);
            groupBox2.Location = new Point(43, 255);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(577, 183);
            groupBox2.TabIndex = 6;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông tin chung";
            // 
            // lvThongTinChung
            // 
            lvThongTinChung.Columns.AddRange(new ColumnHeader[] { clHoTen, clNgaySinh, clDiaChi, clSDT });
            lvThongTinChung.GridLines = true;
            lvThongTinChung.Location = new Point(6, 22);
            lvThongTinChung.Name = "lvThongTinChung";
            lvThongTinChung.Size = new Size(565, 155);
            lvThongTinChung.TabIndex = 0;
            lvThongTinChung.UseCompatibleStateImageBehavior = false;
            lvThongTinChung.View = View.Details;
            lvThongTinChung.SelectedIndexChanged += chonMotDong;
            // 
            // clHoTen
            // 
            clHoTen.Text = "Họ tên";
            clHoTen.Width = 150;
            // 
            // clNgaySinh
            // 
            clNgaySinh.Text = "Ngày sinh";
            clNgaySinh.Width = 120;
            // 
            // clDiaChi
            // 
            clDiaChi.Text = "Địa chỉ";
            clDiaChi.Width = 150;
            // 
            // clSDT
            // 
            clSDT.Text = "SĐT";
            clSDT.Width = 150;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(670, 450);
            Controls.Add(groupBox2);
            Controls.Add(btThoat);
            Controls.Add(btSua);
            Controls.Add(btThem);
            Controls.Add(btXoa);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Quản lý nhân viên";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private TextBox txtDiaChi;
        private Label label4;
        private TextBox txtSDT;
        private Label label3;
        private TextBox txtHoTen;
        private Label label2;
        private Button btXoa;
        private DateTimePicker dtpNgaySinh;
        private Label label5;
        private Button btThem;
        private Button btSua;
        private Button btThoat;
        private GroupBox groupBox2;
        private ListView lvThongTinChung;
        private ColumnHeader clHoTen;
        private ColumnHeader clNgaySinh;
        private ColumnHeader clDiaChi;
        private ColumnHeader clSDT;
    }
}
