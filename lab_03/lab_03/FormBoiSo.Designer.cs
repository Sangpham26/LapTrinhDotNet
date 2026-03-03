namespace lab_03
{
    partial class FormBoiSo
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
            groupBox1 = new GroupBox();
            txtB = new TextBox();
            txtA = new TextBox();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            radiobtnTimBSCNN = new RadioButton();
            radiobtnTimUSCLN = new RadioButton();
            groupBox3 = new GroupBox();
            btnSkip = new Button();
            btnOut = new Button();
            txtKetQua = new TextBox();
            btnTim = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtB);
            groupBox1.Controls.Add(txtA);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(425, 195);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Nhập";
            // 
            // txtB
            // 
            txtB.Location = new Point(59, 112);
            txtB.Name = "txtB";
            txtB.Size = new Size(322, 23);
            txtB.TabIndex = 8;
            txtB.TextAlign = HorizontalAlignment.Center;
            // 
            // txtA
            // 
            txtA.Location = new Point(59, 60);
            txtA.Name = "txtA";
            txtA.Size = new Size(322, 23);
            txtA.TabIndex = 7;
            txtA.TextAlign = HorizontalAlignment.Center;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(29, 120);
            label2.Name = "label2";
            label2.Size = new Size(17, 15);
            label2.TabIndex = 1;
            label2.Text = "B:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(29, 68);
            label1.Name = "label1";
            label1.Size = new Size(18, 15);
            label1.TabIndex = 0;
            label1.Text = "A:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(radiobtnTimBSCNN);
            groupBox2.Controls.Add(radiobtnTimUSCLN);
            groupBox2.Location = new Point(458, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(180, 195);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Chọn tìm";
            // 
            // radiobtnTimBSCNN
            // 
            radiobtnTimBSCNN.AutoSize = true;
            radiobtnTimBSCNN.Location = new Point(6, 96);
            radiobtnTimBSCNN.Name = "radiobtnTimBSCNN";
            radiobtnTimBSCNN.Size = new Size(145, 19);
            radiobtnTimBSCNN.TabIndex = 1;
            radiobtnTimBSCNN.TabStop = true;
            radiobtnTimBSCNN.Text = "Bội số chung nhỏ nhất";
            radiobtnTimBSCNN.UseVisualStyleBackColor = true;
            // 
            // radiobtnTimUSCLN
            // 
            radiobtnTimUSCLN.AutoSize = true;
            radiobtnTimUSCLN.Location = new Point(6, 42);
            radiobtnTimUSCLN.Name = "radiobtnTimUSCLN";
            radiobtnTimUSCLN.Size = new Size(145, 19);
            radiobtnTimUSCLN.TabIndex = 0;
            radiobtnTimUSCLN.TabStop = true;
            radiobtnTimUSCLN.Text = "Ước số chung lớn nhất";
            radiobtnTimUSCLN.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnSkip);
            groupBox3.Controls.Add(btnOut);
            groupBox3.Controls.Add(txtKetQua);
            groupBox3.Controls.Add(btnTim);
            groupBox3.Location = new Point(12, 213);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(626, 115);
            groupBox3.TabIndex = 1;
            groupBox3.TabStop = false;
            groupBox3.Text = "Kết quả";
            // 
            // btnSkip
            // 
            btnSkip.Location = new Point(262, 70);
            btnSkip.Name = "btnSkip";
            btnSkip.Size = new Size(73, 27);
            btnSkip.TabIndex = 7;
            btnSkip.Text = "Bỏ Qua";
            btnSkip.UseVisualStyleBackColor = true;
            btnSkip.Click += btnSkip_Click;
            // 
            // btnOut
            // 
            btnOut.Location = new Point(341, 70);
            btnOut.Name = "btnOut";
            btnOut.Size = new Size(73, 27);
            btnOut.TabIndex = 6;
            btnOut.Text = "Thoát";
            btnOut.UseVisualStyleBackColor = true;
            btnOut.Click += btnOut_Click;
            // 
            // txtKetQua
            // 
            txtKetQua.Location = new Point(112, 22);
            txtKetQua.Name = "txtKetQua";
            txtKetQua.ReadOnly = true;
            txtKetQua.Size = new Size(401, 23);
            txtKetQua.TabIndex = 4;
            txtKetQua.TextAlign = HorizontalAlignment.Center;
            // 
            // btnTim
            // 
            btnTim.Location = new Point(183, 70);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(73, 27);
            btnTim.TabIndex = 3;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            // 
            // FormBoiUoc
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(653, 343);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "FormBoiUoc";
            Text = "FormBoiUoc";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtB;
        private TextBox txtA;
        private TextBox textBox3;
        private TextBox textBox2;
        private Label label2;
        private Label label1;
        private GroupBox groupBox2;
        private RadioButton radiobtnTimBSCNN;
        private RadioButton radioButton2;
        private RadioButton radiobtnTimUSCLN;
        private GroupBox groupBox3;
        private Button btnOut;
        private Button button2;
        private TextBox txtKetQua;
        private Button btnTim;
        private Button btnSkip;
    }
}