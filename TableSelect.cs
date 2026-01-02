using System.Diagnostics;
using System.Runtime.InteropServices;
using Emgu.CV; // Emgu.CV kütüphanesinin yüklü olduğundan emin ol

namespace Yolo_VS_Proje
{
    public partial class TableSelect : Form
    {
        private VideoFile _videoData;
        private long _dbVideoId;
        private List<Point> _currentPoints = new List<Point>();

        // Dashboard veya AddMenu'den gelen video verisi ve veritabanı ID'sini alır
        public TableSelect(VideoFile data, long dbVideoId)
        {
            InitializeComponent();
            _videoData = data;
            _dbVideoId = dbVideoId;
            LoadFirstFrame();

            // AddMenu'den gelen masa sayısı kadar seçim kutusunu doldurur
            for (int i = 1; i <= _videoData.TableCount; i++)
                cmbMasaSec.Items.Add(i);

            if (cmbMasaSec.Items.Count > 0)
                cmbMasaSec.SelectedIndex = 0;
        }

        private void LoadFirstFrame()
        {
            try
            {
                using (VideoCapture capture = new VideoCapture(_videoData.Path))
                {
                    Mat frame = new Mat();
                    capture.Read(frame);
                    if (!frame.IsEmpty)
                    {
                        // Görüntüyü 1280x720 ölçeğine çekerek gösterir
                        CvInvoke.Resize(frame, frame, new Size(1280, 720));
                        picFrame.Image = frame.ToBitmap();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Görüntü yükleme hatası: " + ex.Message); }
        }

        private void picFrame_MouseDown(object sender, MouseEventArgs e)
        {
            // 4 nokta dolduysa yeni seçim için temizler
            if (_currentPoints.Count >= 4) _currentPoints.Clear();

            // Tıklanan koordinatları 1280x720 ölçeğine normalize eder
            int x = e.X * 1280 / picFrame.Width;
            int y = e.Y * 720 / picFrame.Height;

            _currentPoints.Add(new Point(x, y));
            UpdateCoordBoxes();
        }

        private void UpdateCoordBoxes()
        {
            txtK1.Text = _currentPoints.Count >= 1 ? $"({_currentPoints[0].X},{_currentPoints[0].Y})" : "(x,y)";
            txtK2.Text = _currentPoints.Count >= 2 ? $"({_currentPoints[1].X},{_currentPoints[1].Y})" : "(x,y)";
            txtK3.Text = _currentPoints.Count >= 3 ? $"({_currentPoints[2].X},{_currentPoints[2].Y})" : "(x,y)";
            txtK4.Text = _currentPoints.Count >= 4 ? $"({_currentPoints[3].X},{_currentPoints[3].Y})" : "(x,y)";
        }

        private async void btnMasaKaydet_Click(object sender, EventArgs e)
        {
            if (_currentPoints.Count < 4)
            {
                MessageBox.Show("Lütfen 4 noktayı da seçin!");
                return;
            }

            string formatted = $"[({_currentPoints[0].X},{_currentPoints[0].Y}), " +
                                $"({_currentPoints[1].X},{_currentPoints[1].Y}), " +
                                $"({_currentPoints[2].X},{_currentPoints[2].Y}), " +
                                $"({_currentPoints[3].X},{_currentPoints[3].Y})]";

            int masaNo = int.Parse(cmbMasaSec.SelectedItem.ToString());

            // Asenkron Güncelleme
            await DatabaseManager.UpdateTableCoordinatesAsync(_dbVideoId, masaNo, formatted);

            MessageBox.Show($"Masa {masaNo} koordinatları veritabanına kaydedildi.");
            _currentPoints.Clear();
            UpdateCoordBoxes();
        }

        private void btnDashboardDon_Click(object sender, EventArgs e)
        {
            try
            {
                // Uygulamanın çalıştığı klasörü veya görseldeki klasörün yolunu belirleyin
                string folderPath = @"C:\Users\offic\anaconda3\envs\yolo_spyder_proje\";

                ProcessStartInfo start = new ProcessStartInfo();

                // Görseldeki özel python.exe'yi kullanıyoruz
                start.FileName = Path.Combine(folderPath, "python.exe");

                // Çalıştırılacak script ve yolu
                string scriptPath = Path.Combine(folderPath, "program.py");
                start.Arguments = $"\"{scriptPath}\"";

                start.UseShellExecute = false;
                start.CreateNoWindow = false; // İlk denemede hataları görmek için siyah ekran açılsın (false kalsın)
                start.WorkingDirectory = folderPath; // Python'un dosyaları bulabilmesi için çalışma dizini

                using (Process process = Process.Start(start))
                {
                    // İsteğe bağlı: Python işleminin bitmesini beklemek isterseniz:
                    process.WaitForExit();
                    if (process.ExitCode == 0)
                    {
                        MessageBox.Show("Python başarıyla tamamlandı ve veriler temizlendi.");
                    }
                    MessageBox.Show("İşlem başlatıldı!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Başlatma hatası: " + ex.Message);
            }

            var dash = new Dashboard();
            dash.Show();
            this.Close();
        }
        

        // Form Sürükleme ve Pencere Kontrolleri
        [DllImport("user32.dll")] private static extern bool ReleaseCapture();
        [DllImport("user32.dll")] private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        private void panelTitle_MouseDown(object sender, MouseEventArgs e) { if (e.Button == MouseButtons.Left) { ReleaseCapture(); SendMessage(Handle, 0xA1, 0x2, 0); } }
        private void btnExit_Click(object sender, EventArgs e) => Application.Exit();
        private void btnMin_Click(object sender, EventArgs e) => WindowState = FormWindowState.Minimized;
    }
}