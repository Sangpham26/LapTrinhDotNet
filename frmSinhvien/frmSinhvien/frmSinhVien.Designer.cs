namespace frmSinhvien
{
    partial class frmSinhVien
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
            btCapnhat = new Button();
            btXoa = new Button();
            btTraisangphai = new Button();
            groupBox1 = new GroupBox();
            lstBandau = new ListBox();
            lstKetqua = new ListBox();
            groupBox2 = new GroupBox();
            txtHoten = new TextBox();
            btPhaisangtrai = new Button();
            btTatcatraisangphai = new Button();
            btTatcaphaisangtrai = new Button();
            btKetthuc = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(80, 9);
            label1.Name = "label1";
            label1.Size = new Size(381, 45);
            label1.TabIndex = 0;
            label1.Text = "DANH SÁCH SINH VIÊN";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 8.25F);
            label2.Location = new Point(18, 66);
            label2.Name = "label2";
            label2.Size = new Size(54, 13);
            label2.TabIndex = 1;
            label2.Text = "Họ và tên";
            // 
            // btCapnhat
            // 
            btCapnhat.Location = new Point(441, 62);
            btCapnhat.Name = "btCapnhat";
            btCapnhat.Size = new Size(75, 23);
            btCapnhat.TabIndex = 2;
            btCapnhat.Text = "Cập nhật";
            btCapnhat.UseVisualStyleBackColor = true;
            btCapnhat.Click += btCapnhat_Click;
            // 
            // btXoa
            // 
            btXoa.Font = new Font("Microsoft Sans Serif", 8.25F);
            btXoa.Location = new Point(78, 364);
            btXoa.Name = "btXoa";
            btXoa.Size = new Size(75, 23);
            btXoa.TabIndex = 3;
            btXoa.Text = "Xóa";
            btXoa.UseVisualStyleBackColor = true;
            btXoa.Click += btXoa_Click;
            // 
            // btTraisangphai
            // 
            btTraisangphai.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btTraisangphai.Location = new Point(210, 199);
            btTraisangphai.Name = "btTraisangphai";
            btTraisangphai.Size = new Size(51, 33);
            btTraisangphai.TabIndex = 4;
            btTraisangphai.Text = ">";
            btTraisangphai.UseVisualStyleBackColor = true;
            btTraisangphai.Click += btTraisangphai_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lstBandau);
            groupBox1.Location = new Point(12, 122);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(192, 236);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Lớp A";
            // 
            // lstBandau
            // 
            lstBandau.FormattingEnabled = true;
            lstBandau.Location = new Point(6, 22);
            lstBandau.Name = "lstBandau";
            lstBandau.Size = new Size(180, 199);
            lstBandau.TabIndex = 0;
            // 
            // lstKetqua
            // 
            lstKetqua.FormattingEnabled = true;
            lstKetqua.Location = new Point(6, 22);
            lstKetqua.Name = "lstKetqua";
            lstKetqua.Size = new Size(180, 199);
            lstKetqua.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lstKetqua);
            groupBox2.Location = new Point(324, 124);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(192, 236);
            groupBox2.TabIndex = 9;
            groupBox2.TabStop = false;
            groupBox2.Text = "Lớp B";
            // 
            // txtHoten
            // 
            txtHoten.Location = new Point(78, 62);
            txtHoten.Name = "txtHoten";
            txtHoten.Size = new Size(357, 23);
            txtHoten.TabIndex = 10;
            // 
            // btPhaisangtrai
            // 
            btPhaisangtrai.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btPhaisangtrai.Location = new Point(267, 199);
            btPhaisangtrai.Name = "btPhaisangtrai";
            btPhaisangtrai.Size = new Size(51, 33);
            btPhaisangtrai.TabIndex = 11;
            btPhaisangtrai.Text = "<";
            btPhaisangtrai.UseVisualStyleBackColor = true;
            btPhaisangtrai.Click += btPhaisangtrai_Click;
            // 
            // btTatcatraisangphai
            // 
            btTatcatraisangphai.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btTatcatraisangphai.Location = new Point(210, 238);
            btTatcatraisangphai.Name = "btTatcatraisangphai";
            btTatcatraisangphai.Size = new Size(51, 33);
            btTatcatraisangphai.TabIndex = 12;
            btTatcatraisangphai.Text = ">>";
            btTatcatraisangphai.UseVisualStyleBackColor = true;
            btTatcatraisangphai.Click += btTatcatraisangphai_Click;
            // 
            // btTatcaphaisangtrai
            // 
            btTatcaphaisangtrai.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btTatcaphaisangtrai.Location = new Point(267, 238);
            btTatcaphaisangtrai.Name = "btTatcaphaisangtrai";
            btTatcaphaisangtrai.Size = new Size(51, 33);
            btTatcaphaisangtrai.TabIndex = 13;
            btTatcaphaisangtrai.Text = "<<";
            btTatcaphaisangtrai.UseVisualStyleBackColor = true;
            btTatcaphaisangtrai.Click += btTatcaphaisangtrai_Click;
            // 
            // btKetthuc
            // 
            btKetthuc.Font = new Font("Microsoft Sans Serif", 8.25F);
            btKetthuc.Location = new Point(386, 364);
            btKetthuc.Name = "btKetthuc";
            btKetthuc.Size = new Size(75, 23);
            btKetthuc.TabIndex = 14;
            btKetthuc.Text = "Kết thúc";
            btKetthuc.UseVisualStyleBackColor = true;
            btKetthuc.Click += btKetthuc_Click;
            // 
            // frmSinhVien
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(533, 406);
            Controls.Add(btKetthuc);
            Controls.Add(btTatcaphaisangtrai);
            Controls.Add(btTatcatraisangphai);
            Controls.Add(btPhaisangtrai);
            Controls.Add(txtHoten);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(btTraisangphai);
            Controls.Add(btXoa);
            Controls.Add(btCapnhat);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmSinhVien";
            Text = "frmSinhVien";
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button btCapnhat;
        private Button btXoa;
        private Button btTraisangphai;
        private GroupBox groupBox1;
        private ListBox lstBandau;
        private ListBox lstKetqua;
        private GroupBox groupBox2;
        private TextBox txtHoten;
        private Button btPhaisangtrai;
        private Button btTatcatraisangphai;
        private Button btTatcaphaisangtrai;
        private Button btKetthuc;
    }
}
