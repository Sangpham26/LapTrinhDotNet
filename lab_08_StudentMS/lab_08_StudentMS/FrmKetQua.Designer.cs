namespace lab_08_StudentMS
{
    partial class FrmKetQua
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
            label1 = new Label();
            txtMaSV = new TextBox();
            txtMaMH = new TextBox();
            label2 = new Label();
            dataGridViewKetQua = new DataGridView();
            btnThem = new Button();
            btnXoa = new Button();
            btnLuu = new Button();
            txtDiem = new TextBox();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewKetQua).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(74, 15);
            label1.TabIndex = 0;
            label1.Text = "Mã sinh viên";
            // 
            // txtMaSV
            // 
            txtMaSV.Location = new Point(92, 6);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(196, 23);
            txtMaSV.TabIndex = 1;
            // 
            // txtMaMH
            // 
            txtMaMH.Location = new Point(92, 35);
            txtMaMH.Name = "txtMaMH";
            txtMaMH.Size = new Size(196, 23);
            txtMaMH.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 38);
            label2.Name = "label2";
            label2.Size = new Size(75, 15);
            label2.TabIndex = 2;
            label2.Text = "Mã môn học";
            // 
            // dataGridViewKetQua
            // 
            dataGridViewKetQua.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewKetQua.Location = new Point(12, 127);
            dataGridViewKetQua.Name = "dataGridViewKetQua";
            dataGridViewKetQua.Size = new Size(333, 396);
            dataGridViewKetQua.TabIndex = 4;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(12, 98);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(75, 23);
            btnThem.TabIndex = 5;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(174, 98);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(75, 23);
            btnXoa.TabIndex = 6;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(93, 98);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(75, 23);
            btnLuu.TabIndex = 7;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // txtDiem
            // 
            txtDiem.Location = new Point(93, 64);
            txtDiem.Name = "txtDiem";
            txtDiem.Size = new Size(196, 23);
            txtDiem.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(13, 67);
            label3.Name = "label3";
            label3.Size = new Size(35, 15);
            label3.TabIndex = 8;
            label3.Text = "Điểm";
            // 
            // FrmKetQua
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(360, 540);
            Controls.Add(txtDiem);
            Controls.Add(label3);
            Controls.Add(btnLuu);
            Controls.Add(btnXoa);
            Controls.Add(btnThem);
            Controls.Add(dataGridViewKetQua);
            Controls.Add(txtMaMH);
            Controls.Add(label2);
            Controls.Add(txtMaSV);
            Controls.Add(label1);
            Name = "FrmKetQua";
            Text = "FrmKetQua";
            Load += FrmKetQua_Load_1;
            ((System.ComponentModel.ISupportInitialize)dataGridViewKetQua).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtMaSV;
        private TextBox txtMaMH;
        private Label label2;
        private DataGridView dataGridViewKetQua;
        private Button btnThem;
        private Button btnXoa;
        private Button btnLuu;
        private TextBox txtDiem;
        private Label label3;
    }
}