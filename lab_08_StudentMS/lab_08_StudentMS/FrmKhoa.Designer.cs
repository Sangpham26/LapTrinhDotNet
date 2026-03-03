namespace lab_08_StudentMS
{
    partial class FrmKhoa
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
            txtMaKhoa = new TextBox();
            label2 = new Label();
            dataGridViewKhoa = new DataGridView();
            txtTenKhoa = new TextBox();
            btnThem = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewKhoa).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 38);
            label1.Name = "label1";
            label1.Size = new Size(53, 15);
            label1.TabIndex = 0;
            label1.Text = "Mã khoa";
            // 
            // txtMaKhoa
            // 
            txtMaKhoa.Location = new Point(91, 30);
            txtMaKhoa.Name = "txtMaKhoa";
            txtMaKhoa.Size = new Size(248, 23);
            txtMaKhoa.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(32, 72);
            label2.Name = "label2";
            label2.Size = new Size(55, 15);
            label2.TabIndex = 2;
            label2.Text = "Tên khoa";
            // 
            // dataGridViewKhoa
            // 
            dataGridViewKhoa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewKhoa.Location = new Point(12, 146);
            dataGridViewKhoa.Name = "dataGridViewKhoa";
            dataGridViewKhoa.Size = new Size(334, 329);
            dataGridViewKhoa.TabIndex = 4;
            // 
            // txtTenKhoa
            // 
            txtTenKhoa.Location = new Point(91, 64);
            txtTenKhoa.Name = "txtTenKhoa";
            txtTenKhoa.Size = new Size(248, 23);
            txtTenKhoa.TabIndex = 5;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(62, 106);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(75, 23);
            btnThem.TabIndex = 6;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(143, 106);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(75, 23);
            btnLuu.TabIndex = 7;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(224, 106);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(75, 23);
            btnXoa.TabIndex = 8;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // FrmKhoa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(358, 495);
            Controls.Add(btnXoa);
            Controls.Add(btnLuu);
            Controls.Add(btnThem);
            Controls.Add(txtTenKhoa);
            Controls.Add(dataGridViewKhoa);
            Controls.Add(label2);
            Controls.Add(txtMaKhoa);
            Controls.Add(label1);
            Name = "FrmKhoa";
            Text = "FrmKhoa";
            Load += FrmKhoa_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewKhoa).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtMaKhoa;
        private TextBox txtTenKhoa;
        private Label label2;
        private DataGridView dataGridViewKhoa;
        private Button btnThem;
        private Button btnLuu;
        private Button btnXoa;
    }
}