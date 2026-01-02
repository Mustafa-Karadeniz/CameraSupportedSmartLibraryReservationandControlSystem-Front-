using System.Diagnostics;
using System.Runtime.InteropServices;
using Yolo_VS_Proje.Security;

namespace Yolo_VS_Proje
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            txtUser.PlaceholderText = "admin";
            txtPass.PlaceholderText = "password";
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!SecurityInfo.Validate(txtUser.Text, txtPass.Text))
            {
                lblError.Visible = true;
                return;
            }

            lblError.Visible = false;

            var main = new Dashboard();
            main.FormClosed += (_, __) => this.Close();
            main.Show();
            this.Hide();
        }

        private void linkSupport_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var mail = "mailto:gbtortak@gmail.com?subject=Support%20Request";
            Process.Start(new ProcessStartInfo(mail) { UseShellExecute = true });
        }

        private void btnClose_Click(object sender, EventArgs e) => Close();

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        private void Drag_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            ReleaseCapture();
            SendMessage(Handle, 0xA1, 0x2, 0);
        }

        private void picUser_Click(object sender, EventArgs e)
        {

        }
    }
}
