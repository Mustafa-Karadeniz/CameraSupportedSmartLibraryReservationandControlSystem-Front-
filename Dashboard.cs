using System.Data;
using System.DirectoryServices.ActiveDirectory;
using System.Runtime.InteropServices;

namespace Yolo_VS_Proje
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
            LoadVideosAsync();
        }

        private async Task LoadVideosAsync()
        {
            flowMain.Controls.Clear();
            // "+" butonunu her zaman en baþta tutmak için önce onu ekleyelim
            flowMain.Controls.Add(panelAdd);

            DataTable dt = await DatabaseManager.GetAllVideosAsync();
            flowMain.Controls.Clear();
            flowMain.Controls.Add(panelAdd); // "+" panelini her zaman tut

            foreach (DataRow row in dt.Rows)
            {
                string camName = row["camera_name"].ToString();
                string videoId = row["video_id"].ToString();

                Panel pnl = new Panel { Size = new Size(140, 140), BackColor = Color.LightGray, Cursor = Cursors.Hand };
                Label lbl = new Label
                {
                    Text = string.IsNullOrEmpty(camName) ? $"Video {videoId}" : camName,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 12F, FontStyle.Bold)
                };

                lbl.Click += (s, e) => OpenVideoOutput(camName);
                pnl.Controls.Add(lbl);
                flowMain.Controls.Add(pnl);
            }
        }

        private void OpenVideoOutput(string cameraName)
        {
            var outputForm = new OutputForm(cameraName);
            outputForm.Show();
            this.Hide(); 
        }

        private void panelAdd_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "MP4 Files|*.mp4";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    VideoFile video = new VideoFile(ofd.FileName);
                    var addMenu = new AddMenu(video);
                    addMenu.Show();
                    this.Hide();
                }
            }
        }

        [DllImport("user32.dll")] private static extern bool ReleaseCapture();
        [DllImport("user32.dll")] private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        private void panelTitle_MouseDown(object sender, MouseEventArgs e) { if (e.Button == MouseButtons.Left) { ReleaseCapture(); SendMessage(Handle, 0xA1, 0x2, 0); } }
        private void btnExit_Click(object sender, EventArgs e) => Application.Exit();
        private void btnMin_Click(object sender, EventArgs e) => WindowState = FormWindowState.Minimized;
        protected override CreateParams CreateParams { get { CreateParams cp = base.CreateParams; cp.ClassStyle |= 0x20000; return cp; } }
    }
}