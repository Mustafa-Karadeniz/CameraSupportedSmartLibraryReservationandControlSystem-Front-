namespace Yolo_VS_Proje
{
    public class VideoFile
    {
        public string Path { get; set; }
        public string CameraName { get; set; }
        public int TableCount { get; set; }

        // Veritabanı ID'sini takip etmek için eklendi
        public long VideoId { get; set; }

        public VideoFile() { }
        public VideoFile(string path) { this.Path = path; }
    }
}