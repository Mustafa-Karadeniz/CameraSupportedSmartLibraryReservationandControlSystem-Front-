namespace Yolo_VS_Proje
{
    partial class TableSelect
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelTitle = new Panel();
            btnMin = new Button();
            btnExit = new Button();
            pictureBoxLogoSmall = new PictureBox();
            lblMasaNo = new Label();
            cmbMasaSec = new ComboBox();
            txtK1 = new TextBox();
            txtK2 = new TextBox();
            txtK3 = new TextBox();
            txtK4 = new TextBox();
            btnMasaKaydet = new Button();
            picFrame = new PictureBox();
            btnDashboardDon = new Button();
            lblK1 = new Label();
            lblK2 = new Label();
            lblK3 = new Label();
            lblK4 = new Label();
            panelTitle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogoSmall).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picFrame).BeginInit();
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
            btnMin.UseVisualStyleBackColor = true;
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
            btnExit.UseVisualStyleBackColor = true;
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
            // lblMasaNo
            // 
            lblMasaNo.AutoSize = true;
            lblMasaNo.Location = new Point(10, 55);
            lblMasaNo.Name = "lblMasaNo";
            lblMasaNo.Size = new Size(68, 20);
            lblMasaNo.TabIndex = 1;
            lblMasaNo.Text = "Masa no:";
            // 
            // cmbMasaSec
            // 
            cmbMasaSec.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMasaSec.Font = new Font("Segoe UI", 12F);
            cmbMasaSec.FormattingEnabled = true;
            cmbMasaSec.Location = new Point(10, 85);
            cmbMasaSec.Name = "cmbMasaSec";
            cmbMasaSec.Size = new Size(150, 36);
            cmbMasaSec.TabIndex = 2;
            // 
            // txtK1
            // 
            txtK1.BackColor = Color.FromArgb(230, 230, 230);
            txtK1.BorderStyle = BorderStyle.FixedSingle;
            txtK1.Font = new Font("Segoe UI", 12F);
            txtK1.Location = new Point(170, 85);
            txtK1.Name = "txtK1";
            txtK1.ReadOnly = true;
            txtK1.Size = new Size(150, 34);
            txtK1.TabIndex = 3;
            txtK1.Text = "(x,y)";
            txtK1.TextAlign = HorizontalAlignment.Center;
            // 
            // txtK2
            // 
            txtK2.BackColor = Color.FromArgb(230, 230, 230);
            txtK2.BorderStyle = BorderStyle.FixedSingle;
            txtK2.Font = new Font("Segoe UI", 12F);
            txtK2.Location = new Point(330, 85);
            txtK2.Name = "txtK2";
            txtK2.ReadOnly = true;
            txtK2.Size = new Size(150, 34);
            txtK2.TabIndex = 4;
            txtK2.Text = "(x,y)";
            txtK2.TextAlign = HorizontalAlignment.Center;
            // 
            // txtK3
            // 
            txtK3.BackColor = Color.FromArgb(230, 230, 230);
            txtK3.BorderStyle = BorderStyle.FixedSingle;
            txtK3.Font = new Font("Segoe UI", 12F);
            txtK3.Location = new Point(490, 85);
            txtK3.Name = "txtK3";
            txtK3.ReadOnly = true;
            txtK3.Size = new Size(150, 34);
            txtK3.TabIndex = 5;
            txtK3.Text = "(x,y)";
            txtK3.TextAlign = HorizontalAlignment.Center;
            // 
            // txtK4
            // 
            txtK4.BackColor = Color.FromArgb(230, 230, 230);
            txtK4.BorderStyle = BorderStyle.FixedSingle;
            txtK4.Font = new Font("Segoe UI", 12F);
            txtK4.Location = new Point(650, 85);
            txtK4.Name = "txtK4";
            txtK4.ReadOnly = true;
            txtK4.Size = new Size(150, 34);
            txtK4.TabIndex = 6;
            txtK4.Text = "(x,y)";
            txtK4.TextAlign = HorizontalAlignment.Center;
            // 
            // btnMasaKaydet
            // 
            btnMasaKaydet.BackColor = Color.PowderBlue;
            btnMasaKaydet.FlatStyle = FlatStyle.Flat;
            btnMasaKaydet.Font = new Font("Segoe UI", 11F);
            btnMasaKaydet.Location = new Point(810, 85);
            btnMasaKaydet.Name = "btnMasaKaydet";
            btnMasaKaydet.Size = new Size(170, 36);
            btnMasaKaydet.TabIndex = 7;
            btnMasaKaydet.Text = "Kaydet";
            btnMasaKaydet.UseVisualStyleBackColor = false;
            btnMasaKaydet.Click += btnMasaKaydet_Click;
            // 
            // picFrame
            // 
            picFrame.BorderStyle = BorderStyle.FixedSingle;
            picFrame.Location = new Point(180, 160);
            picFrame.Name = "picFrame";
            picFrame.Size = new Size(820, 460);
            picFrame.SizeMode = PictureBoxSizeMode.StretchImage;
            picFrame.TabIndex = 8;
            picFrame.TabStop = false;
            picFrame.MouseDown += picFrame_MouseDown;
            // 
            // btnDashboardDon
            // 
            btnDashboardDon.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDashboardDon.BackColor = Color.PowderBlue;
            btnDashboardDon.FlatStyle = FlatStyle.Flat;
            btnDashboardDon.Font = new Font("Segoe UI", 14F);
            btnDashboardDon.Location = new Point(980, 660);
            btnDashboardDon.Name = "btnDashboardDon";
            btnDashboardDon.Size = new Size(160, 60);
            btnDashboardDon.TabIndex = 9;
            btnDashboardDon.Text = "Bitir";
            btnDashboardDon.UseVisualStyleBackColor = false;
            btnDashboardDon.Click += btnDashboardDon_Click;
            // 
            // lblK1
            // 
            lblK1.AutoSize = true;
            lblK1.Location = new Point(170, 55);
            lblK1.Name = "lblK1";
            lblK1.Size = new Size(107, 20);
            lblK1.TabIndex = 14;
            lblK1.Text = "Koordinatlar 1:";
            // 
            // lblK2
            // 
            lblK2.AutoSize = true;
            lblK2.Location = new Point(330, 55);
            lblK2.Name = "lblK2";
            lblK2.Size = new Size(107, 20);
            lblK2.TabIndex = 15;
            lblK2.Text = "Koordinatlar 2:";
            // 
            // lblK3
            // 
            lblK3.AutoSize = true;
            lblK3.Location = new Point(490, 55);
            lblK3.Name = "lblK3";
            lblK3.Size = new Size(107, 20);
            lblK3.TabIndex = 16;
            lblK3.Text = "Koordinatlar 3:";
            // 
            // lblK4
            // 
            lblK4.AutoSize = true;
            lblK4.Location = new Point(650, 55);
            lblK4.Name = "lblK4";
            lblK4.Size = new Size(107, 20);
            lblK4.TabIndex = 17;
            lblK4.Text = "Koordinatlar 4:";
            // 
            // TableSelect
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1181, 747);
            Controls.Add(btnDashboardDon);
            Controls.Add(picFrame);
            Controls.Add(btnMasaKaydet);
            Controls.Add(txtK4);
            Controls.Add(lblK4);
            Controls.Add(txtK3);
            Controls.Add(lblK3);
            Controls.Add(txtK2);
            Controls.Add(lblK2);
            Controls.Add(txtK1);
            Controls.Add(lblK1);
            Controls.Add(cmbMasaSec);
            Controls.Add(lblMasaNo);
            Controls.Add(panelTitle);
            FormBorderStyle = FormBorderStyle.None;
            Name = "TableSelect";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Table Selection";
            panelTitle.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogoSmall).EndInit();
            ((System.ComponentModel.ISupportInitialize)picFrame).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelTitle;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnMin;
        private System.Windows.Forms.PictureBox pictureBoxLogoSmall;
        private System.Windows.Forms.Label lblMasaNo;
        private System.Windows.Forms.ComboBox cmbMasaSec;
        private System.Windows.Forms.TextBox txtK1;
        private System.Windows.Forms.TextBox txtK2;
        private System.Windows.Forms.TextBox txtK3;
        private System.Windows.Forms.TextBox txtK4;
        private System.Windows.Forms.Button btnMasaKaydet;
        private System.Windows.Forms.PictureBox picFrame;
        private System.Windows.Forms.Button btnDashboardDon;
        private System.Windows.Forms.Label lblK1;
        private System.Windows.Forms.Label lblK2;
        private System.Windows.Forms.Label lblK3;
        private System.Windows.Forms.Label lblK4;
    }
}