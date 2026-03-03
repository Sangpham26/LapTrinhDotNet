namespace lab_06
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
            label2 = new Label();
            btCapNhat = new Button();
            txtMaSinhVien = new TextBox();
            txtHoVaTen = new TextBox();
            btXoa = new Button();
            btThoat = new Button();
            label3 = new Label();
            btTimKiem = new Button();
            txtTimKiem = new TextBox();
            label4 = new Label();
            btTatCaSangTrai = new Button();
            btTatCaSagPhai = new Button();
            btSangTrai = new Button();
            btSangPhai = new Button();
            lvDanhSachSinhVien = new ListView();
            clSTT = new ColumnHeader();
            clMaSV = new ColumnHeader();
            clHoTen = new ColumnHeader();
            lvDaChon = new ListView();
            clSTT2 = new ColumnHeader();
            clMaSV2 = new ColumnHeader();
            clHoTen2 = new ColumnHeader();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 0;
            label1.Text = "Mã SV";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(125, 10);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 1;
            label2.Text = "Họ tên";
            // 
            // btCapNhat
            // 
            btCapNhat.Location = new Point(313, 38);
            btCapNhat.Name = "btCapNhat";
            btCapNhat.Size = new Size(75, 23);
            btCapNhat.TabIndex = 2;
            btCapNhat.Text = "Cập nhật";
            btCapNhat.UseVisualStyleBackColor = true;
            btCapNhat.Click += btCapNhat_Click;
            // 
            // txtMaSinhVien
            // 
            txtMaSinhVien.Location = new Point(12, 38);
            txtMaSinhVien.Name = "txtMaSinhVien";
            txtMaSinhVien.Size = new Size(100, 23);
            txtMaSinhVien.TabIndex = 3;
            // 
            // txtHoVaTen
            // 
            txtHoVaTen.Location = new Point(125, 39);
            txtHoVaTen.Name = "txtHoVaTen";
            txtHoVaTen.Size = new Size(182, 23);
            txtHoVaTen.TabIndex = 4;
            // 
            // btXoa
            // 
            btXoa.Location = new Point(394, 38);
            btXoa.Name = "btXoa";
            btXoa.Size = new Size(41, 23);
            btXoa.TabIndex = 5;
            btXoa.Text = "Xóa";
            btXoa.UseVisualStyleBackColor = true;
            btXoa.Click += btXoa_Click;
            // 
            // btThoat
            // 
            btThoat.Location = new Point(441, 37);
            btThoat.Name = "btThoat";
            btThoat.Size = new Size(62, 23);
            btThoat.TabIndex = 6;
            btThoat.Text = "Thoát";
            btThoat.UseVisualStyleBackColor = true;
            btThoat.Click += btThoat_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 92);
            label3.Name = "label3";
            label3.Size = new Size(112, 15);
            label3.TabIndex = 7;
            label3.Text = "Danh sách sinh viên";
            // 
            // btTimKiem
            // 
            btTimKiem.Location = new Point(139, 88);
            btTimKiem.Name = "btTimKiem";
            btTimKiem.Size = new Size(75, 23);
            btTimKiem.TabIndex = 8;
            btTimKiem.Text = "Tìm kiếm";
            btTimKiem.UseVisualStyleBackColor = true;
            btTimKiem.Click += btTimKiem_Click_1;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(220, 89);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(136, 23);
            txtTimKiem.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(375, 92);
            label4.Name = "label4";
            label4.Size = new Size(108, 15);
            label4.TabIndex = 10;
            label4.Text = "Danh sách đã chọn";
            // 
            // btTatCaSangTrai
            // 
            btTatCaSangTrai.Location = new Point(220, 216);
            btTatCaSangTrai.Name = "btTatCaSangTrai";
            btTatCaSangTrai.Size = new Size(75, 23);
            btTatCaSangTrai.TabIndex = 14;
            btTatCaSangTrai.Text = "<<";
            btTatCaSangTrai.UseVisualStyleBackColor = true;
            btTatCaSangTrai.Click += btTatCaSangTrai_Click;
            // 
            // btTatCaSagPhai
            // 
            btTatCaSagPhai.Location = new Point(220, 245);
            btTatCaSagPhai.Name = "btTatCaSagPhai";
            btTatCaSagPhai.Size = new Size(75, 23);
            btTatCaSagPhai.TabIndex = 17;
            btTatCaSagPhai.Text = ">>";
            btTatCaSagPhai.UseVisualStyleBackColor = true;
            btTatCaSagPhai.Click += btTatCaSangPhai_Click;
            // 
            // btSangTrai
            // 
            btSangTrai.Location = new Point(220, 187);
            btSangTrai.Name = "btSangTrai";
            btSangTrai.Size = new Size(75, 23);
            btSangTrai.TabIndex = 18;
            btSangTrai.Text = "<";
            btSangTrai.UseVisualStyleBackColor = true;
            btSangTrai.Click += btSangTrai_Click;
            // 
            // btSangPhai
            // 
            btSangPhai.Location = new Point(220, 158);
            btSangPhai.Name = "btSangPhai";
            btSangPhai.Size = new Size(75, 23);
            btSangPhai.TabIndex = 19;
            btSangPhai.Text = ">";
            btSangPhai.UseVisualStyleBackColor = true;
            btSangPhai.Click += btSangPhai_Click;
            // 
            // lvDanhSachSinhVien
            // 
            lvDanhSachSinhVien.Columns.AddRange(new ColumnHeader[] { clSTT, clMaSV, clHoTen });
            lvDanhSachSinhVien.Location = new Point(12, 134);
            lvDanhSachSinhVien.Name = "lvDanhSachSinhVien";
            lvDanhSachSinhVien.Size = new Size(202, 160);
            lvDanhSachSinhVien.TabIndex = 20;
            lvDanhSachSinhVien.UseCompatibleStateImageBehavior = false;
            lvDanhSachSinhVien.View = View.Details;
            // 
            // clSTT
            // 
            clSTT.Text = "STT";
            // 
            // clMaSV
            // 
            clMaSV.Text = "Mã SV";
            // 
            // clHoTen
            // 
            clHoTen.Text = "Họ và tên";
            // 
            // lvDaChon
            // 
            lvDaChon.Columns.AddRange(new ColumnHeader[] { clSTT2, clMaSV2, clHoTen2 });
            lvDaChon.Location = new Point(301, 139);
            lvDaChon.Name = "lvDaChon";
            lvDaChon.Size = new Size(202, 155);
            lvDaChon.TabIndex = 21;
            lvDaChon.UseCompatibleStateImageBehavior = false;
            lvDaChon.View = View.Details;
            // 
            // clSTT2
            // 
            clSTT2.Text = "STT";
            // 
            // clMaSV2
            // 
            clMaSV2.Text = "Mã SV";
            // 
            // clHoTen2
            // 
            clHoTen2.Text = "Họ và tên";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.images;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(537, 370);
            Controls.Add(lvDaChon);
            Controls.Add(lvDanhSachSinhVien);
            Controls.Add(btSangPhai);
            Controls.Add(btSangTrai);
            Controls.Add(btTatCaSagPhai);
            Controls.Add(btTatCaSangTrai);
            Controls.Add(label4);
            Controls.Add(txtTimKiem);
            Controls.Add(btTimKiem);
            Controls.Add(label3);
            Controls.Add(btThoat);
            Controls.Add(btXoa);
            Controls.Add(txtHoVaTen);
            Controls.Add(txtMaSinhVien);
            Controls.Add(btCapNhat);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button btCapNhat;
        private TextBox txtMaSinhVien;
        private TextBox txtHoVaTen;
        private Button btXoa;
        private Button btThoat;
        private Label label3;
        private Button btTimKiem;
        private TextBox txtTimKiem;
        private Label label4;
        private Button btTatCaSangTrai;
        private Button btTatCaSagPhai;
        private Button btSangTrai;
        private Button btSangPhai;
        private ListView lvDanhSachSinhVien;
        private ColumnHeader clSTT;
        private ColumnHeader clMaSV;
        private ColumnHeader clHoTen;
        private ListView lvDaChon;
        private ColumnHeader clSTT2;
        private ColumnHeader clMaSV2;
        private ColumnHeader clHoTen2;
    }
}