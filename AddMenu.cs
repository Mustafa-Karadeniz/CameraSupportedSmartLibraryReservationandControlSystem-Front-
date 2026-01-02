using Emgu.CV;
using System.Runtime.InteropServices;

namespace Yolo_VS_Proje
{
    public partial class AddMenu : Form
    {
        private VideoFile _currentVideo;

        public AddMenu(VideoFile videoData)
        {
            InitializeComponent();
            _currentVideo = videoData;
            cmbMasaSayisi.SelectedIndex = 0;
            LoadPreview();
        }

        private void cmbMasaSayisi_SelectedIndexChanged(object sender, EventArgs e)
        {
            flowTables.Controls.Clear();
            int count = int.Parse(cmbMasaSayisi.SelectedItem.ToString());
            for (int i = 1; i <= count; i++)
            {
                Label lbl = new Label { Text = $"Masa {i} Durum:", AutoSize = true, Margin = new Padding(0, 10, 0, 0), Font = new Font("Segoe UI", 11F) };
                ComboBox cmb = new ComboBox { Name = $"cmbStatus{i}", Width = 300, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 11F) };
                cmb.Items.AddRange(new object[] { "Boş", "Rezerve" });
                cmb.SelectedIndex = 0;
                flowTables.Controls.Add(lbl);
                flowTables.Controls.Add(cmb);
            }
        }
        private void LoadPreview()
        {
            try
            {
                // Video yolunun geçerli olduğundan emin oluyoruz
                if (!string.IsNullOrEmpty(_currentVideo.Path))
                {
                    using (VideoCapture capture = new VideoCapture(_currentVideo.Path))
                    {
                        Mat frame = new Mat();
                        capture.Read(frame); // İlk kareyi oku

                        if (frame != null && !frame.IsEmpty)
                        {
                            // Resmi PictureBox'a aktar (Bellek yönetimi için kopyasını alıyoruz)
                            picPreview.Image = frame.ToBitmap();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Önizleme yüklenirken hata oluştu: " + ex.Message);
            }
        }

        private async void btnIleri_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKameraAdi.Text))
            {
                MessageBox.Show("Lütfen bir kamera adı girin.");
                return;
            }

            // 1. Video Kaynağını Asenkron Ekle
            long videoId = await DatabaseManager.AddVideoSourceAsync(_currentVideo.Path, txtKameraAdi.Text);
            _currentVideo.VideoId = videoId; // ID'yi nesneye aktar
            _currentVideo.TableCount = int.Parse(cmbMasaSayisi.SelectedItem.ToString());

            // 2. Durumları Topla
            List<string> statuses = new List<string>();
            for (int i = 1; i <= _currentVideo.TableCount; i++)
            {
                ComboBox cmb = flowTables.Controls.Find($"cmbStatus{i}", true).FirstOrDefault() as ComboBox;
                statuses.Add(cmb?.SelectedItem?.ToString() ?? "Boş");
            }

            // 3. Masaları ve Durumları Asenkron Oluştur
            await DatabaseManager.CreateTablesAndStatusAsync(videoId, _currentVideo.TableCount, statuses);

            // 4. Sonraki Formu Aç
            var nextForm = new TableSelect(_currentVideo, videoId);
            nextForm.FormClosed += (_, __) => this.Close();
            nextForm.Show();
            this.Hide();
        }

        [DllImport("user32.dll")] private static extern bool ReleaseCapture();
        [DllImport("user32.dll")] private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        private void panelTitle_MouseDown(object sender, MouseEventArgs e) { if (e.Button == MouseButtons.Left) { ReleaseCapture(); SendMessage(Handle, 0xA1, 0x2, 0); } }
        private void btnExit_Click(object sender, EventArgs e) => Application.Exit();
        private void btnMin_Click(object sender, EventArgs e) => WindowState = FormWindowState.Minimized;
    }
}