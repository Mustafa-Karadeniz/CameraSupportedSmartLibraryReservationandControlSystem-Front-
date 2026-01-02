namespace Yolo_VS_Proje
{
    partial class AddMenu
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.PictureBox picPreview;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelTitle = new Panel();
            btnMin = new Button();
            btnExit = new Button();
            pictureBoxLogoSmall = new PictureBox();
            lblKameraAdi = new Label();
            txtKameraAdi = new TextBox();
            lblMasaSayisi = new Label();
            cmbMasaSayisi = new ComboBox();
            flowTables = new FlowLayoutPanel();
            btnIleri = new Button();
            picPreview = new PictureBox();
            panelTitle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogoSmall).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picPreview).BeginInit();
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
            // lblKameraAdi
            // 
            lblKameraAdi.AutoSize = true;
            lblKameraAdi.Font = new Font("Segoe UI", 12F);
            lblKameraAdi.Location = new Point(30, 68);
            lblKameraAdi.Name = "lblKameraAdi";
            lblKameraAdi.Size = new Size(114, 28);
            lblKameraAdi.TabIndex = 3;
            lblKameraAdi.Text = "Kamera adı:";
            // 
            // txtKameraAdi
            // 
            txtKameraAdi.BackColor = Color.FromArgb(230, 230, 230);
            txtKameraAdi.BorderStyle = BorderStyle.FixedSingle;
            txtKameraAdi.Font = new Font("Segoe UI", 12F);
            txtKameraAdi.Location = new Point(30, 112);
            txtKameraAdi.Name = "txtKameraAdi";
            txtKameraAdi.Size = new Size(300, 34);
            txtKameraAdi.TabIndex = 4;
            // 
            // lblMasaSayisi
            // 
            lblMasaSayisi.AutoSize = true;
            lblMasaSayisi.Font = new Font("Segoe UI", 12F);
            lblMasaSayisi.Location = new Point(30, 162);
            lblMasaSayisi.Name = "lblMasaSayisi";
            lblMasaSayisi.Size = new Size(129, 28);
            lblMasaSayisi.TabIndex = 5;
            lblMasaSayisi.Text = "Kaç masa var:";
            // 
            // cmbMasaSayisi
            // 
            cmbMasaSayisi.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMasaSayisi.Font = new Font("Segoe UI", 12F);
            cmbMasaSayisi.FormattingEnabled = true;
            cmbMasaSayisi.Items.AddRange(new object[] { "1", "2", "3", "4" });
            cmbMasaSayisi.Location = new Point(30, 197);
            cmbMasaSayisi.Name = "cmbMasaSayisi";
            cmbMasaSayisi.Size = new Size(300, 36);
            cmbMasaSayisi.TabIndex = 6;
            cmbMasaSayisi.SelectedIndexChanged += cmbMasaSayisi_SelectedIndexChanged;
            // 
            // flowTables
            // 
            flowTables.AutoScroll = true;
            flowTables.Location = new Point(30, 257);
            flowTables.Name = "flowTables";
            flowTables.Size = new Size(400, 350);
            flowTables.TabIndex = 7;
            // 
            // btnIleri
            // 
            btnIleri.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnIleri.BackColor = Color.PowderBlue;
            btnIleri.FlatAppearance.BorderSize = 0;
            btnIleri.FlatStyle = FlatStyle.Flat;
            btnIleri.Font = new Font("Segoe UI", 12F);
            btnIleri.Location = new Point(980, 660);
            btnIleri.Name = "btnIleri";
            btnIleri.Size = new Size(160, 60);
            btnIleri.TabIndex = 8;
            btnIleri.Text = "İleri";
            btnIleri.UseVisualStyleBackColor = false;
            btnIleri.Click += btnIleri_Click;
            // 
            // picPreview
            // 
            picPreview.BorderStyle = BorderStyle.FixedSingle;
            picPreview.Location = new Point(436, 68);
            picPreview.Name = "picPreview";
            picPreview.Size = new Size(704, 400);
            picPreview.SizeMode = PictureBoxSizeMode.Zoom;
            picPreview.TabIndex = 10;
            picPreview.TabStop = false;
            // 
            // AddMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1181, 747);
            Controls.Add(picPreview);
            Controls.Add(btnIleri);
            Controls.Add(flowTables);
            Controls.Add(cmbMasaSayisi);
            Controls.Add(lblMasaSayisi);
            Controls.Add(txtKameraAdi);
            Controls.Add(lblKameraAdi);
            Controls.Add(panelTitle);
            FormBorderStyle = FormBorderStyle.None;
            Name = "AddMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add Menu";
            panelTitle.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogoSmall).EndInit();
            ((System.ComponentModel.ISupportInitialize)picPreview).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Panel panelTitle;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnMin;
        private System.Windows.Forms.PictureBox pictureBoxLogoSmall;
        private System.Windows.Forms.Label lblKameraAdi;
        private System.Windows.Forms.TextBox txtKameraAdi;
        private System.Windows.Forms.Label lblMasaSayisi;
        private System.Windows.Forms.ComboBox cmbMasaSayisi;
        private System.Windows.Forms.FlowLayoutPanel flowTables;
        private System.Windows.Forms.Button btnIleri;
    }
}