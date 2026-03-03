namespace Lab_04_treeview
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            toolStrip1 = new ToolStrip();
            toolStripButton1 = new ToolStripButton();
            toolStripButton2 = new ToolStripButton();
            treeView1 = new TreeView();
            imageIcon = new ImageList(components);
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripButton1, toolStripButton2 });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(311, 25);
            toolStrip1.TabIndex = 0;
            toolStrip1.Text = "toolStrip1";
            // 
            // toolStripButton1
            // 
            toolStripButton1.AccessibleName = "";
            toolStripButton1.Image = (Image)resources.GetObject("toolStripButton1.Image");
            toolStripButton1.ImageTransparentColor = Color.Magenta;
            toolStripButton1.Name = "toolStripButton1";
            toolStripButton1.Size = new Size(73, 22);
            toolStripButton1.Tag = "";
            toolStripButton1.Text = "Mở rộng";
            // 
            // toolStripButton2
            // 
            toolStripButton2.Image = (Image)resources.GetObject("toolStripButton2.Image");
            toolStripButton2.ImageTransparentColor = Color.Magenta;
            toolStripButton2.Name = "toolStripButton2";
            toolStripButton2.Size = new Size(72, 22);
            toolStripButton2.Text = "Thu gọn";
            // 
            // treeView1
            // 
            treeView1.Location = new Point(12, 28);
            treeView1.Name = "treeView1";
            treeView1.Size = new Size(286, 300);
            treeView1.TabIndex = 1;
            // 
            // imageIcon
            // 
            imageIcon.ColorDepth = ColorDepth.Depth32Bit;
            imageIcon.ImageStream = (ImageListStreamer)resources.GetObject("imageIcon.ImageStream");
            imageIcon.TransparentColor = Color.Transparent;
            imageIcon.Images.SetKeyName(0, "1");
            imageIcon.Images.SetKeyName(1, "2");
            imageIcon.Images.SetKeyName(2, "3");
            imageIcon.Images.SetKeyName(3, "4");
            imageIcon.Images.SetKeyName(4, "5");
            imageIcon.Images.SetKeyName(5, "6");
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(311, 339);
            Controls.Add(treeView1);
            Controls.Add(toolStrip1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip1;
        private ToolStripButton toolStripButton1;
        private ToolStripButton toolStripButton2;
        private TreeView treeView1;
        private ImageList imageIcon;
    }
}
