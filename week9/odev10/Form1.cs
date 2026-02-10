using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace odev10
{
    public partial class Form1 : Form
    {
        Bitmap backgroundRef; 
        string[] imageFiles;  
        int currentIndex = 0;

        public Form1()
        {
            InitializeComponent();
            CheckForIllegalCrossThreadCalls = false;

            this.btnArkaPlan.Click += BtnArkaPlan_Click;
            this.btnBaslat.Click += BtnBaslat_Click;
            this.timer1.Tick += Timer1_Tick;
        }

        private void BtnArkaPlan_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resimler|*.jpg;*.png";
            ofd.Title = "Boş Sahne Resmini Seçin";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                backgroundRef = new Bitmap(ofd.FileName);
                backgroundRef = new Bitmap(backgroundRef, new Size(640, 480));
                picAnaEkran.Image = backgroundRef;
                lblDurum.Text = "Referans Alındı. Şimdi klasörü seçin.";
            }
        }

        private void BtnBaslat_Click(object sender, EventArgs e)
        {
            if (backgroundRef == null)
            {
                MessageBox.Show("Lütfen önce 'Boş Sahne' resmini yükleyin!");
                return;
            }

            FolderBrowserDialog fbd = new FolderBrowserDialog();
            fbd.Description = "Hareketli görüntülerin olduğu klasörü seçin";
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                imageFiles = Directory.GetFiles(fbd.SelectedPath, "*.jpg");
                if (imageFiles.Length == 0) imageFiles = Directory.GetFiles(fbd.SelectedPath, "*.png");

                if (imageFiles.Length > 0)
                {
                    Array.Sort(imageFiles);
                    currentIndex = 0;
                    timer1.Start();
                }
                else
                {
                    MessageBox.Show("Klasörde resim bulunamadı.");
                }
            }
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            if (currentIndex >= imageFiles.Length) currentIndex = 0;

            Bitmap currentFrame = new Bitmap(imageFiles[currentIndex]);
            Bitmap resizedFrame = new Bitmap(currentFrame, new Size(640, 480));
            currentFrame.Dispose();  

            Rectangle motionRect = GetMotionBoundingBox(backgroundRef, resizedFrame);

            if (motionRect != Rectangle.Empty)
            {
                using (Graphics g = Graphics.FromImage(resizedFrame))
                {
                    Pen boxPen = new Pen(Color.Red, 3);
                    g.DrawRectangle(boxPen, motionRect);

                    int cx = motionRect.X + motionRect.Width / 2;
                    int cy = motionRect.Y + motionRect.Height / 2;

                    Pen crossPen = new Pen(Color.Lime, 2);
                    g.DrawLine(crossPen, cx - 10, cy, cx + 10, cy);
                    g.DrawLine(crossPen, cx, cy - 10, cx, cy + 10);

                    lblDurum.Text = $"Hareket Tespit Edildi! Konum: {cx},{cy}";
                }

                int pad = 20;
                Rectangle zoomRect = new Rectangle(
                    Math.Max(0, motionRect.X - pad),
                    Math.Max(0, motionRect.Y - pad),
                    Math.Min(resizedFrame.Width - motionRect.X + pad, motionRect.Width + 2 * pad),
                    Math.Min(resizedFrame.Height - motionRect.Y + pad, motionRect.Height + 2 * pad)
                );

                if (zoomRect.Width > 0 && zoomRect.Height > 0)
                {
                    Bitmap zoomedImg = resizedFrame.Clone(zoomRect, resizedFrame.PixelFormat);

                    if (picZoom.Image != null) picZoom.Image.Dispose();
                    picZoom.Image = zoomedImg;
                }
            }
            else
            {
                lblDurum.Text = "Hareket Yok...";
                picZoom.Image = null; 
            }

            picAnaEkran.Image = resizedFrame;
            currentIndex++;
        }
        private unsafe Rectangle GetMotionBoundingBox(Bitmap bg, Bitmap curr)
        {
            int w = bg.Width;
            int h = bg.Height;

            BitmapData dBg = bg.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dCurr = curr.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);

            byte* pBg = (byte*)dBg.Scan0;
            byte* pCurr = (byte*)dCurr.Scan0;

            int minX = w, maxX = 0;
            int minY = h, maxY = 0;
            bool detected = false;
            int threshold = 40; 

            for (int y = 0; y < h; y += 2) 
            {
                byte* rowBg = pBg + (y * dBg.Stride);
                byte* rowCurr = pCurr + (y * dCurr.Stride);

                for (int x = 0; x < w; x += 2)
                {
                    int i = x * 3;
                    int gBg = (rowBg[i] + rowBg[i + 1] + rowBg[i + 2]) / 3;
                    int gCurr = (rowCurr[i] + rowCurr[i + 1] + rowCurr[i + 2]) / 3;

                    if (Math.Abs(gBg - gCurr) > threshold)
                    {
                        if (x < minX) minX = x;
                        if (x > maxX) maxX = x;
                        if (y < minY) minY = y;
                        if (y > maxY) maxY = y;
                        detected = true;
                    }
                }
            }

            bg.UnlockBits(dBg);
            curr.UnlockBits(dCurr);

            if (!detected) return Rectangle.Empty;

            int width = maxX - minX;
            int height = maxY - minY;
            if (width < 20 || height < 20) return Rectangle.Empty;

            return new Rectangle(minX, minY, width, height);
        }
    }
}