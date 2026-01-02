namespace Yolo_VS_Proje
{
    partial class Dashboard
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelTitle;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnMin;
        private System.Windows.Forms.PictureBox pictureBoxLogoSmall;
        private System.Windows.Forms.FlowLayoutPanel flowMain; // Dinamik kutular buraya gelecek
        private System.Windows.Forms.Panel panelAdd;
        private System.Windows.Forms.Label labelPlus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelTitle = new Panel();
            btnMin = new Button();
            btnExit = new Button();
            pictureBoxLogoSmall = new PictureBox();
            flowMain = new FlowLayoutPanel();
            panelAdd = new Panel();
            labelPlus = new Label();
            panelTitle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogoSmall).BeginInit();
            flowMain.SuspendLayout();
            panelAdd.SuspendLayout();
            SuspendLayout();
            // 
            // panelTitle
            // 
            panelTitle.BackColor = Color.FromArgb(224, 224, 224);
            panelTitle.Controls.Add(btnMin);
            panelTitle.Controls.Add(btnExit);
            panelTitle.Controls.Add(pictureBoxLogoSmall);
            panelTitle.Dock = DockStyle.Top;
            panelTitle.Location = new Point(0, 0);
            panelTitle.Margin = new Padding(4, 5, 4, 5);
            panelTitle.Name = "panelTitle";
            panelTitle.Size = new Size(1181, 48);
            panelTitle.TabIndex = 0;
            panelTitle.MouseDown += panelTitle_MouseDown;
            // 
            // btnMin
            // 
            btnMin.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMin.FlatAppearance.BorderSize = 0;
            btnMin.FlatStyle = FlatStyle.Flat;
            btnMin.Font = new Font("Arial", 12F);
            btnMin.Location = new Point(1065, 3);
            btnMin.Name = "btnMin";
            btnMin.Size = new Size(58, 42);
            btnMin.TabIndex = 5;
            btnMin.Text = "−";
            btnMin.Click += btnMin_Click;
            // 
            // btnExit
            // 
            btnExit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Arial", 12F);
            btnExit.Location = new Point(1129, 1);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(52, 46);
            btnExit.TabIndex = 3;
            btnExit.Text = "✕";
            btnExit.Click += btnExit_Click;
            // 
            // pictureBoxLogoSmall
            // 
            pictureBoxLogoSmall.Image = Properties.Resources.cameraB;
            pictureBoxLogoSmall.Location = new Point(4, 1);
            pictureBoxLogoSmall.Name = "pictureBoxLogoSmall";
            pictureBoxLogoSmall.Size = new Size(40, 46);
            pictureBoxLogoSmall.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxLogoSmall.TabIndex = 2;
            pictureBoxLogoSmall.TabStop = false;
            // 
            // flowMain
            // 
            flowMain.AutoScroll = true;
            flowMain.Controls.Add(panelAdd);
            flowMain.Location = new Point(40, 93);
            flowMain.Name = "flowMain";
            flowMain.Padding = new Padding(10);
            flowMain.Size = new Size(1100, 600);
            flowMain.TabIndex = 0;
            // 
            // panelAdd
            // 
            panelAdd.BackColor = Color.LightGray;
            panelAdd.Controls.Add(labelPlus);
            panelAdd.Location = new Point(20, 20);
            panelAdd.Margin = new Padding(10);
            panelAdd.Name = "panelAdd";
            panelAdd.Size = new Size(140, 140);
            panelAdd.TabIndex = 0;
            // 
            // labelPlus
            // 
            labelPlus.Cursor = Cursors.Hand;
            labelPlus.Dock = DockStyle.Fill;
            labelPlus.Font = new Font("Segoe UI", 72F);
            labelPlus.ForeColor = Color.White;
            labelPlus.Location = new Point(0, 0);
            labelPlus.Name = "labelPlus";
            labelPlus.Size = new Size(140, 140);
            labelPlus.TabIndex = 0;
            labelPlus.Text = "+";
            labelPlus.TextAlign = ContentAlignment.MiddleCenter;
            labelPlus.Click += panelAdd_Click;
            // 
            // Dashboard
            // 
            ClientSize = new Size(1181, 747);
            Controls.Add(flowMain);
            Controls.Add(panelTitle);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Dashboard";
            StartPosition = FormStartPosition.CenterScreen;
            panelTitle.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogoSmall).EndInit();
            flowMain.ResumeLayout(false);
            panelAdd.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}