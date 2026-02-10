using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using AForge.Video;
using AForge.Video.DirectShow;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace odev1
{
    public partial class Form1 : Form
    {
        // videoSource Designer'da tanımlı

        public Form1()
        {
            InitializeComponent();
            CheckForIllegalCrossThreadCalls = false;

            // Olayları Bağla
            this.btnVideoSec.Click += BtnVideoSec_Click;
            this.trackBarA.Scroll += (s, e) => lblParlaklik.Text = trackBarA.Value.ToString();
            this.trackBarB.Scroll += (s, e) => lblAltSinir.Text = trackBarB.Value.ToString();
        }

        private void BtnVideoSec_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Video Dosyaları|*.mp4;*.avi;*.wmv;*.mkv";
            ofd.Title = "İşlenecek Videoyu Seçin";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                // Varsa eski videoyu durdur
                if (videoSource != null && videoSource.IsRunning)
                {
                    videoSource.SignalToStop();
                    videoSource.WaitForStop();
                }

                // Yeni video kaynağı oluştur
                videoSource = new FileVideoSource(ofd.FileName);
                videoSource.NewFrame += VideoSource_NewFrame; // Her karede tetiklenecek
                videoSource.Start();
            }
        }

        // --- HER KARE GELDİĞİNDE BURASI ÇALIŞIR ---
        // --- TEST AMAÇLI BASİT METOT ---
        private void VideoSource_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            try
            {
                // 1. Gelen kareyi olduğu gibi al (Hiçbir işlem yapma)
                Bitmap frame = (Bitmap)eventArgs.Frame.Clone();

                // 2. Resim Kutusuna Gönder
                pictureBox1.Invoke((MethodInvoker)delegate
                {
                    // Bellek temizliği
                    if (pictureBox1.Image != null) pictureBox1.Image.Dispose();

                    // Resmi ekrana bas
                    pictureBox1.Image = frame;
                });

                // HATA AYIKLAMA:
                // Eğer video oynuyorsa, Visual Studio'nun "Output" penceresine yazı yazar.
                System.Diagnostics.Debug.WriteLine("Kare geldi! Video çalışıyor.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Hata: " + ex.Message);
            }
        }

        // --- YÖNTEM A: HIZLI PARLAKLIK ---
        private unsafe void ApplyBrightnessUnsafe(Bitmap bmp, int value)
        {
            if (value == 0) return;

            BitmapData bitmapData = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadWrite, bmp.PixelFormat);
            int bytesPerPixel = Bitmap.GetPixelFormatSize(bmp.PixelFormat) / 8;
            int heightInPixels = bitmapData.Height;
            int widthInBytes = bitmapData.Width * bytesPerPixel;
            byte* ptrFirstPixel = (byte*)bitmapData.Scan0;

            System.Threading.Tasks.Parallel.For(0, heightInPixels, y =>
            {
                byte* currentLine = ptrFirstPixel + (y * bitmapData.Stride);
                for (int x = 0; x < widthInBytes; x = x + bytesPerPixel)
                {
                    // RGB değerlerini artır
                    currentLine[x] = (byte)Clamp(currentLine[x] + value);     // B
                    currentLine[x + 1] = (byte)Clamp(currentLine[x + 1] + value); // G
                    currentLine[x + 2] = (byte)Clamp(currentLine[x + 2] + value); // R
                }
            });

            bmp.UnlockBits(bitmapData);
        }

        // --- YÖNTEM B: GECE GÖRÜŞÜ (NORMALİZASYON) ---
        private unsafe void ApplyNightVisionUnsafe(Bitmap bmp, int targetMin)
        {
            // 1. ADIM: Min ve Max değerleri bul
            int minVal = 255;
            int maxVal = 0;

            BitmapData bitmapData = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadWrite, bmp.PixelFormat);
            int bytesPerPixel = Bitmap.GetPixelFormatSize(bmp.PixelFormat) / 8;
            int heightInPixels = bitmapData.Height;
            int widthInBytes = bitmapData.Width * bytesPerPixel;
            byte* ptrFirstPixel = (byte*)bitmapData.Scan0;

            // Hızlıca (her 4. piksele bakarak) min-max analizi yap
            for (int y = 0; y < heightInPixels; y += 4)
            {
                byte* currentLine = ptrFirstPixel + (y * bitmapData.Stride);
                for (int x = 0; x < widthInBytes; x += bytesPerPixel * 4)
                {
                    // Ortalama gri değeri üzerinden hesapla
                    int gray = (currentLine[x] + currentLine[x + 1] + currentLine[x + 2]) / 3;
                    if (gray < minVal) minVal = gray;
                    if (gray > maxVal) maxVal = gray;
                }
            }

            if (maxVal <= minVal) maxVal = minVal + 1; // Hata koruması

            // 2. ADIM: Normalizasyon Uygula
            // Formül: Yeni = (Eski - Min) * ( (255 - HedefMin) / (Max - Min) ) + HedefMin
            double ratio = (double)(255 - targetMin) / (maxVal - minVal);

            System.Threading.Tasks.Parallel.For(0, heightInPixels, y =>
            {
                byte* currentLine = ptrFirstPixel + (y * bitmapData.Stride);
                for (int x = 0; x < widthInBytes; x += bytesPerPixel)
                {
                    for (int k = 0; k < 3; k++) // B, G, R kanalları
                    {
                        int oldVal = currentLine[x + k];
                        int newVal = (int)((oldVal - minVal) * ratio + targetMin);
                        currentLine[x + k] = (byte)Clamp(newVal);
                    }
                }
            });

            bmp.UnlockBits(bitmapData);
        }

        private int Clamp(int value)
        {
            if (value < 0) return 0;
            if (value > 255) return 255;
            return value;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (videoSource != null && videoSource.IsRunning)
            {
                videoSource.SignalToStop();
                videoSource.WaitForStop();
            }
        }
    }
}