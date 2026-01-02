
using Emgu.CV;

namespace Yolo_VS_Proje
{
    public partial class OutputForm : Form
    {
        private VideoCapture _capture;
        private string _cameraName;
        private string _videoPath;
        // Bellek hatasını önlemek için Mat nesnesini dışarıda tanımlıyoruz
        private Mat _frame = new Mat();

        public OutputForm(string cameraName)
        {
            InitializeComponent();
            _cameraName = cameraName;
            lblVideoTitle.Text = $"{_cameraName}_output.mp4 :";
            _videoPath = Path.Combine(@"C:\Proje", $"{_cameraName}_output.mp4");

            StartVideo();
        }

        private void StartVideo()
        {
            try
            {
                if (File.Exists(_videoPath))
                {
                    _capture = new VideoCapture(_videoPath);
                    videoTimer.Start();
                }
                else
                {
                    MessageBox.Show($"Video bulunamadı: {_videoPath}");
                    ReturnToDashboard();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Video başlatma hatası: " + ex.Message);
            }
        }

        private void videoTimer_Tick(object sender, EventArgs e)
        {
            if (_capture != null && _capture.Ptr != IntPtr.Zero)
            {
                // Mevcut kareyi _frame içine oku
                _capture.Read(_frame);

                if (!_frame.IsEmpty)
                {
                    // Eski resmi bellekten temizle ve yenisini ata
                    var oldImage = picVideoDisplay.Image;
                    picVideoDisplay.Image = _frame.ToBitmap();
                    oldImage?.Dispose();
                }
                else
                {
                    // VİDEO BİTTİĞİNDE BURASI ÇALIŞIR
                    ReturnToDashboard();
                }
            }
        }

        private void ReturnToDashboard()
        {
            videoTimer.Stop();

            // Kaynakları serbest bırak
            _capture?.Dispose();
            _frame?.Dispose();
            picVideoDisplay.Image?.Dispose();

            // Dashboard'a dön
            var dash = new Dashboard();
            dash.Show();
            this.Close();
        }

        private void btnReturnDashboard_Click(object sender, EventArgs e)
        {
            ReturnToDashboard();
        }
    }
}