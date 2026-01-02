namespace Yolo_VS_Proje
{
    partial class OutputForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.PictureBox picVideoDisplay; // Karelerin basılacağı yer
        private System.Windows.Forms.Label lblVideoTitle;
        private System.Windows.Forms.Button btnReturnDashboard;
        private System.Windows.Forms.Timer videoTimer; // Kare geçişleri için

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            picVideoDisplay = new PictureBox();
            lblVideoTitle = new Label();
            btnReturnDashboard = new Button();
            videoTimer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)picVideoDisplay).BeginInit();
            SuspendLayout();
            // 
            // picVideoDisplay
            // 
            picVideoDisplay.BorderStyle = BorderStyle.FixedSingle;
            picVideoDisplay.Location = new Point(180, 160);
            picVideoDisplay.Name = "picVideoDisplay";
            picVideoDisplay.Size = new Size(820, 460);
            picVideoDisplay.SizeMode = PictureBoxSizeMode.StretchImage;
            picVideoDisplay.TabIndex = 0;
            picVideoDisplay.TabStop = false;
            // 
            // lblVideoTitle
            // 
            lblVideoTitle.AutoSize = true;
            lblVideoTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblVideoTitle.Location = new Point(40, 40);
            lblVideoTitle.Name = "lblVideoTitle";
            lblVideoTitle.Size = new Size(183, 32);
            lblVideoTitle.TabIndex = 1;
            lblVideoTitle.Text = "Video:";
            // 
            // btnReturnDashboard
            // 
            btnReturnDashboard.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnReturnDashboard.BackColor = Color.PowderBlue;
            btnReturnDashboard.FlatStyle = FlatStyle.Flat;
            btnReturnDashboard.Font = new Font("Segoe UI", 12F);
            btnReturnDashboard.Location = new Point(980, 660);
            btnReturnDashboard.Name = "btnReturnDashboard";
            btnReturnDashboard.Size = new Size(160, 60);
            btnReturnDashboard.TabIndex = 2;
            btnReturnDashboard.Text = "Dashboard";
            btnReturnDashboard.UseVisualStyleBackColor = false;
            btnReturnDashboard.Click += btnReturnDashboard_Click;
            // 
            // videoTimer
            // 
            videoTimer.Interval = 33; // Yaklaşık 30 FPS için
            videoTimer.Tick += videoTimer_Tick;
            // 
            // OutputForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1181, 747);
            Controls.Add(btnReturnDashboard);
            Controls.Add(lblVideoTitle);
            Controls.Add(picVideoDisplay);
            FormBorderStyle = FormBorderStyle.None;
            Name = "OutputForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Output Video";
            ((System.ComponentModel.ISupportInitialize)picVideoDisplay).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}