namespace Yolo_VS_Proje
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Panel panelRight;

        private System.Windows.Forms.PictureBox picCamera;
        private System.Windows.Forms.Label lblLeftTitle;
        private System.Windows.Forms.Label lblLeftFooter;

        private System.Windows.Forms.Label lblLoginTitle;

        private System.Windows.Forms.Panel rowUser;
        private System.Windows.Forms.PictureBox picUser;
        private System.Windows.Forms.TextBox txtUser;

        private System.Windows.Forms.Panel rowPass;
        private System.Windows.Forms.PictureBox picLock;
        private System.Windows.Forms.TextBox txtPass;

        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.LinkLabel linkSupport;

        private System.Windows.Forms.Label btnClose; 

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelLeft = new Panel();
            picCamera = new PictureBox();
            lblLeftTitle = new Label();
            lblLeftFooter = new Label();
            panelRight = new Panel();
            btnClose = new Label();
            lblLoginTitle = new Label();
            rowUser = new Panel();
            picUser = new PictureBox();
            txtUser = new TextBox();
            rowPass = new Panel();
            picLock = new PictureBox();
            txtPass = new TextBox();
            lblError = new Label();
            btnLogin = new Button();
            linkSupport = new LinkLabel();
            panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCamera).BeginInit();
            panelRight.SuspendLayout();
            rowUser.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picUser).BeginInit();
            rowPass.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLock).BeginInit();
            SuspendLayout();
            // 
            // panelLeft
            // 
            panelLeft.BackColor = Color.FromArgb(8, 6, 40);
            panelLeft.Controls.Add(picCamera);
            panelLeft.Controls.Add(lblLeftTitle);
            panelLeft.Controls.Add(lblLeftFooter);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Location = new Point(0, 0);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(520, 480);
            panelLeft.TabIndex = 1;
            panelLeft.MouseDown += Drag_MouseDown;
            // 
            // picCamera
            // 
            picCamera.BackColor = Color.Transparent;
            picCamera.Image = Properties.Resources.camera;
            picCamera.Location = new Point(170, 60);
            picCamera.Name = "picCamera";
            picCamera.Size = new Size(180, 120);
            picCamera.SizeMode = PictureBoxSizeMode.Zoom;
            picCamera.TabIndex = 0;
            picCamera.TabStop = false;
            // 
            // lblLeftTitle
            // 
            lblLeftTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblLeftTitle.ForeColor = Color.White;
            lblLeftTitle.Location = new Point(60, 200);
            lblLeftTitle.Name = "lblLeftTitle";
            lblLeftTitle.Size = new Size(400, 80);
            lblLeftTitle.TabIndex = 1;
            lblLeftTitle.Text = "Admin\nManagement System";
            lblLeftTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblLeftFooter
            // 
            lblLeftFooter.Font = new Font("Segoe UI", 9F);
            lblLeftFooter.ForeColor = Color.FromArgb(190, 190, 210);
            lblLeftFooter.Location = new Point(140, 430);
            lblLeftFooter.Name = "lblLeftFooter";
            lblLeftFooter.Size = new Size(360, 20);
            lblLeftFooter.TabIndex = 2;
            lblLeftFooter.Text = "develop by Mustafa, Bilgehan, Efe Arda";
            lblLeftFooter.TextAlign = ContentAlignment.MiddleRight;
            // 
            // panelRight
            // 
            panelRight.BackColor = Color.FromArgb(184, 233, 237);
            panelRight.Controls.Add(btnClose);
            panelRight.Controls.Add(lblLoginTitle);
            panelRight.Controls.Add(rowUser);
            panelRight.Controls.Add(rowPass);
            panelRight.Controls.Add(lblError);
            panelRight.Controls.Add(btnLogin);
            panelRight.Controls.Add(linkSupport);
            panelRight.Dock = DockStyle.Fill;
            panelRight.Location = new Point(520, 0);
            panelRight.Name = "panelRight";
            panelRight.Size = new Size(520, 480);
            panelRight.TabIndex = 0;
            panelRight.MouseDown += Drag_MouseDown;
            // 
            // btnClose
            // 
            btnClose.Cursor = Cursors.Hand;
            btnClose.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            btnClose.ForeColor = Color.FromArgb(8, 6, 40);
            btnClose.Location = new Point(468, 9);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(40, 40);
            btnClose.TabIndex = 0;
            btnClose.Text = "✖";
            btnClose.TextAlign = ContentAlignment.MiddleCenter;
            btnClose.Click += btnClose_Click;
            // 
            // lblLoginTitle
            // 
            lblLoginTitle.AutoSize = true;
            lblLoginTitle.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblLoginTitle.ForeColor = Color.FromArgb(8, 6, 40);
            lblLoginTitle.Location = new Point(70, 95);
            lblLoginTitle.Name = "lblLoginTitle";
            lblLoginTitle.Size = new Size(142, 60);
            lblLoginTitle.TabIndex = 1;
            lblLoginTitle.Text = "Login";
            // 
            // rowUser
            // 
            rowUser.BackColor = Color.White;
            rowUser.Controls.Add(picUser);
            rowUser.Controls.Add(txtUser);
            rowUser.Location = new Point(0, 170);
            rowUser.Name = "rowUser";
            rowUser.Size = new Size(520, 42);
            rowUser.TabIndex = 2;
            // 
            // picUser
            // 
            picUser.Image = Properties.Resources.user;
            picUser.Location = new Point(14, 6);
            picUser.Name = "picUser";
            picUser.Size = new Size(33, 33);
            picUser.SizeMode = PictureBoxSizeMode.AutoSize;
            picUser.TabIndex = 0;
            picUser.TabStop = false;
            picUser.Click += picUser_Click;
            // 
            // txtUser
            // 
            txtUser.BorderStyle = BorderStyle.None;
            txtUser.Font = new Font("Segoe UI", 14F);
            txtUser.ForeColor = Color.Gray;
            txtUser.Location = new Point(50, 7);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(420, 32);
            txtUser.TabIndex = 1;
            // 
            // rowPass
            // 
            rowPass.BackColor = Color.White;
            rowPass.Controls.Add(picLock);
            rowPass.Controls.Add(txtPass);
            rowPass.Location = new Point(0, 222);
            rowPass.Name = "rowPass";
            rowPass.Size = new Size(520, 42);
            rowPass.TabIndex = 3;
            // 
            // picLock
            // 
            picLock.Image = Properties.Resources._lock;
            picLock.Location = new Point(11, 3);
            picLock.Name = "picLock";
            picLock.Size = new Size(33, 36);
            picLock.SizeMode = PictureBoxSizeMode.Zoom;
            picLock.TabIndex = 0;
            picLock.TabStop = false;
            // 
            // txtPass
            // 
            txtPass.BorderStyle = BorderStyle.None;
            txtPass.Font = new Font("Segoe UI", 14F);
            txtPass.ForeColor = Color.Gray;
            txtPass.Location = new Point(50, 6);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(420, 32);
            txtPass.TabIndex = 1;
            txtPass.UseSystemPasswordChar = true;
            // 
            // lblError
            // 
            lblError.AutoSize = true;
            lblError.Font = new Font("Segoe UI", 10F);
            lblError.ForeColor = Color.Maroon;
            lblError.Location = new Point(70, 270);
            lblError.Name = "lblError";
            lblError.Size = new Size(227, 23);
            lblError.TabIndex = 4;
            lblError.Text = "Kullanıcı adı veya şifre hatalı.";
            lblError.Visible = false;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(8, 6, 40);
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 14F);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(95, 300);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(220, 44);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // linkSupport
            // 
            linkSupport.AutoSize = true;
            linkSupport.Font = new Font("Segoe UI", 9F);
            linkSupport.LinkColor = Color.FromArgb(8, 6, 40);
            linkSupport.Location = new Point(150, 435);
            linkSupport.Name = "linkSupport";
            linkSupport.Size = new Size(214, 20);
            linkSupport.TabIndex = 6;
            linkSupport.TabStop = true;
            linkSupport.Text = "Support : gbtortak@gmail.com";
            linkSupport.LinkClicked += linkSupport_LinkClicked;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1040, 480);
            Controls.Add(panelRight);
            Controls.Add(panelLeft);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            panelLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picCamera).EndInit();
            panelRight.ResumeLayout(false);
            panelRight.PerformLayout();
            rowUser.ResumeLayout(false);
            rowUser.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picUser).EndInit();
            rowPass.ResumeLayout(false);
            rowPass.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLock).EndInit();
            ResumeLayout(false);
        }
    }
}
