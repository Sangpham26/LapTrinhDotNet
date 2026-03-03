namespace Lab_05_ListBox
{
    partial class frmThaotacso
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
            components = new System.ComponentModel.Container();
            lstKetqua = new ListBox();
            txtSonguyen = new TextBox();
            label1 = new Label();
            btCapnhat = new Button();
            groupBox1 = new GroupBox();
            btXoaphantudangchon = new Button();
            btXoaphantucuoi = new Button();
            btLecuoi = new Button();
            btXoaphantudau = new Button();
            btChonchandau = new Button();
            btTang2 = new Button();
            btKetthuc = new Button();
            errSonguyen = new ErrorProvider(components);
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errSonguyen).BeginInit();
            SuspendLayout();
            // 
            // lstKetqua
            // 
            lstKetqua.FormattingEnabled = true;
            lstKetqua.ItemHeight = 15;
            lstKetqua.Location = new Point(12, 35);
            lstKetqua.Name = "lstKetqua";
            lstKetqua.Size = new Size(150, 199);
            lstKetqua.TabIndex = 0;
            // 
            // txtSonguyen
            // 
            txtSonguyen.Location = new Point(112, 6);
            txtSonguyen.Name = "txtSonguyen";
            txtSonguyen.Size = new Size(175, 23);
            txtSonguyen.TabIndex = 1;
            txtSonguyen.TextChanged += txtSonguyen_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(94, 15);
            label1.TabIndex = 2;
            label1.Text = "Nhập số nguyên";
            // 
            // btCapnhat
            // 
            btCapnhat.Location = new Point(293, 6);
            btCapnhat.Name = "btCapnhat";
            btCapnhat.Size = new Size(75, 23);
            btCapnhat.TabIndex = 3;
            btCapnhat.Text = "Cập nhật";
            btCapnhat.UseVisualStyleBackColor = true;
            btCapnhat.Click += btCapnhat_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btXoaphantudangchon);
            groupBox1.Controls.Add(btXoaphantucuoi);
            groupBox1.Controls.Add(btLecuoi);
            groupBox1.Controls.Add(btXoaphantudau);
            groupBox1.Controls.Add(btChonchandau);
            groupBox1.Controls.Add(btTang2);
            groupBox1.Location = new Point(168, 35);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(200, 200);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Chức năng";
            // 
            // btXoaphantudangchon
            // 
            btXoaphantudangchon.Location = new Point(6, 109);
            btXoaphantudangchon.Name = "btXoaphantudangchon";
            btXoaphantudangchon.Size = new Size(188, 23);
            btXoaphantudangchon.TabIndex = 10;
            btXoaphantudangchon.Text = "Xóa phần tử đang chọn";
            btXoaphantudangchon.UseVisualStyleBackColor = true;
            btXoaphantudangchon.Click += btXoaphantudangchon_Click;
            // 
            // btXoaphantucuoi
            // 
            btXoaphantucuoi.Location = new Point(6, 167);
            btXoaphantucuoi.Name = "btXoaphantucuoi";
            btXoaphantucuoi.Size = new Size(188, 23);
            btXoaphantucuoi.TabIndex = 9;
            btXoaphantucuoi.Text = "Xóa phần tử cuối";
            btXoaphantucuoi.UseVisualStyleBackColor = true;
            btXoaphantucuoi.Click += btXoaphantucuoi_Click;
            // 
            // btLecuoi
            // 
            btLecuoi.Location = new Point(6, 80);
            btLecuoi.Name = "btLecuoi";
            btLecuoi.Size = new Size(188, 23);
            btLecuoi.TabIndex = 8;
            btLecuoi.Text = "Chọn số lẻ cuối";
            btLecuoi.UseVisualStyleBackColor = true;
            btLecuoi.Click += btLecuoi_Click;
            // 
            // btXoaphantudau
            // 
            btXoaphantudau.Location = new Point(6, 138);
            btXoaphantudau.Name = "btXoaphantudau";
            btXoaphantudau.Size = new Size(188, 23);
            btXoaphantudau.TabIndex = 7;
            btXoaphantudau.Text = "Xóa phần tử đầu";
            btXoaphantudau.UseVisualStyleBackColor = true;
            btXoaphantudau.Click += btXoaphantudau_Click;
            // 
            // btChonchandau
            // 
            btChonchandau.Location = new Point(6, 51);
            btChonchandau.Name = "btChonchandau";
            btChonchandau.Size = new Size(188, 23);
            btChonchandau.TabIndex = 6;
            btChonchandau.Text = "Chọn số chẳn đầu";
            btChonchandau.UseVisualStyleBackColor = true;
            btChonchandau.Click += btChonchandau_Click;
            // 
            // btTang2
            // 
            btTang2.Location = new Point(6, 22);
            btTang2.Name = "btTang2";
            btTang2.Size = new Size(188, 23);
            btTang2.TabIndex = 5;
            btTang2.Text = "Tăng mỗi phần tử lên 2";
            btTang2.UseVisualStyleBackColor = true;
            btTang2.Click += btTang2_Click;
            // 
            // btKetthuc
            // 
            btKetthuc.ImageAlign = ContentAlignment.MiddleLeft;
            btKetthuc.Location = new Point(12, 240);
            btKetthuc.Name = "btKetthuc";
            btKetthuc.Size = new Size(356, 23);
            btKetthuc.TabIndex = 11;
            btKetthuc.Text = "Kết thúc";
            btKetthuc.TextImageRelation = TextImageRelation.ImageBeforeText;
            btKetthuc.UseVisualStyleBackColor = true;
            btKetthuc.Click += btKetthuc_Click;
            // 
            // errSonguyen
            // 
            errSonguyen.ContainerControl = this;
            // 
            // frmThaotacso
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(386, 280);
            Controls.Add(btKetthuc);
            Controls.Add(groupBox1);
            Controls.Add(btCapnhat);
            Controls.Add(label1);
            Controls.Add(txtSonguyen);
            Controls.Add(lstKetqua);
            MaximizeBox = false;
            Name = "frmThaotacso";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmThaotacso";
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)errSonguyen).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstKetqua;
        private TextBox txtSonguyen;
        private Label label1;
        private Button btCapnhat;
        private GroupBox groupBox1;
        private Button btXoaphantudangchon;
        private Button btXoaphantucuoi;
        private Button btLecuoi;
        private Button btXoaphantudau;
        private Button btChonchandau;
        private Button btTang2;
        private Button btKetthuc;
        private ErrorProvider errSonguyen;
    }
}