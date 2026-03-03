namespace lab_08_StudentMS
{
    partial class FrmMonHoc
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
            txtTenMH = new TextBox();
            dataGridViewMonHoc = new DataGridView();
            label2 = new Label();
            txtMaMH = new TextBox();
            label1 = new Label();
            txtSoTiet = new TextBox();
            label3 = new Label();
            btnXoa = new Button();
            btnLuu = new Button();
            btnThem = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMonHoc).BeginInit();
            SuspendLayout();
            // 
            // txtTenMH
            // 
            txtTenMH.Location = new Point(93, 50);
            txtTenMH.Name = "txtTenMH";
            txtTenMH.Size = new Size(248, 23);
            txtTenMH.TabIndex = 10;
            // 
            // dataGridViewMonHoc
            // 
            dataGridViewMonHoc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMonHoc.Location = new Point(23, 158);
            dataGridViewMonHoc.Name = "dataGridViewMonHoc";
            dataGridViewMonHoc.Size = new Size(327, 329);
            dataGridViewMonHoc.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 58);
            label2.Name = "label2";
            label2.Size = new Size(49, 15);
            label2.TabIndex = 8;
            label2.Text = "Tên MH";
            // 
            // txtMaMH
            // 
            txtMaMH.Location = new Point(93, 21);
            txtMaMH.Name = "txtMaMH";
            txtMaMH.Size = new Size(248, 23);
            txtMaMH.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 29);
            label1.Name = "label1";
            label1.Size = new Size(47, 15);
            label1.TabIndex = 6;
            label1.Text = "Mã MH";
            // 
            // txtSoTiet
            // 
            txtSoTiet.Location = new Point(93, 79);
            txtSoTiet.Name = "txtSoTiet";
            txtSoTiet.Size = new Size(248, 23);
            txtSoTiet.TabIndex = 12;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(34, 87);
            label3.Name = "label3";
            label3.Size = new Size(40, 15);
            label3.TabIndex = 11;
            label3.Text = "Số tiết";
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(232, 118);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(75, 23);
            btnXoa.TabIndex = 15;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(151, 118);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(75, 23);
            btnLuu.TabIndex = 14;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(70, 118);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(75, 23);
            btnThem.TabIndex = 13;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // FrmMonHoc
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(371, 523);
            Controls.Add(btnXoa);
            Controls.Add(btnLuu);
            Controls.Add(btnThem);
            Controls.Add(txtSoTiet);
            Controls.Add(label3);
            Controls.Add(txtTenMH);
            Controls.Add(dataGridViewMonHoc);
            Controls.Add(label2);
            Controls.Add(txtMaMH);
            Controls.Add(label1);
            Name = "FrmMonHoc";
            Text = "FrmMonHoc";
            Load += FrmMonHoc_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewMonHoc).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtTenMH;
        private DataGridView dataGridViewMonHoc;
        private Label label2;
        private TextBox txtMaMH;
        private Label label1;
        private TextBox txtSoTiet;
        private Label label3;
        private Button btnXoa;
        private Button btnLuu;
        private Button btnThem;
    }
}