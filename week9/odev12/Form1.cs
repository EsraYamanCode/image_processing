using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace odev12
{
    public partial class Form1 : Form
    {
        Bitmap refImage;
        string[] imageFiles;
        int currentIndex = 0;

        struct Blob
        {
            public Rectangle Rect;
            public int Area; 
        }

        public Form1()
        {
            InitializeComponent();
            CheckForIllegalCrossThreadCalls = false;

            this.btnReferans.Click += BtnReferans_Click;
            this.btnBaslat.Click += BtnBaslat_Click;
            this.timer1.Tick += Timer1_Tick;

            this.trackMinSize.Scroll += (s, e) => {
                lblMinSize.Text = trackMinSize.Value + " px Kare";
            };
        }

        private void BtnReferans_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resimler|*.jpg;*.png";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                refImage = new Bitmap(ofd.FileName);
                
                refImage = new Bitmap(refImage, new Size(640, 480));
                pictureBox1.Image = refImage;
            }
        }

        private void BtnBaslat_Click(object sender, EventArgs e)
        {
            if (refImage == null) { MessageBox.Show("Önce referans resmi yükle!"); return; }

            FolderBrowserDialog fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                imageFiles = Directory.GetFiles(fbd.SelectedPath, "*.*");
                imageFiles = Array.FindAll(imageFiles, s => s.EndsWith(".jpg") || s.EndsWith(".png"));

                if (imageFiles.Length > 0)
                {
                    Array.Sort(imageFiles);
                    currentIndex = 0;
                    timer1.Start();
                }
            }
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            if (currentIndex >= imageFiles.Length) currentIndex = 0;

            Bitmap currentFrame = new Bitmap(imageFiles[currentIndex]);
            Bitmap resizedFrame = new Bitmap(currentFrame, new Size(640, 480));
            currentFrame.Dispose();

            Bitmap motionMask = GetMotionMask(refImage, resizedFrame);

            int minSize = trackMinSize.Value; 
            List<Blob> bigObjects = FindBlobsAndFilter(motionMask, minSize);

            
            using (Graphics g = Graphics.FromImage(resizedFrame))
            {
                int nesneSayisi = 0;
                foreach (Blob blob in bigObjects)
                {
                    g.DrawRectangle(new Pen(Color.Lime, 2), blob.Rect);

                    int cx = blob.Rect.X + blob.Rect.Width / 2;
                    int cy = blob.Rect.Y + blob.Rect.Height / 2;

                    Pen crossPen = new Pen(Color.Red, 2);
                    g.DrawLine(crossPen, cx - 10, cy, cx + 10, cy);
                    g.DrawLine(crossPen, cx, cy - 10, cx, cy + 10);

                    g.DrawString($"Alan: {blob.Area}", new Font("Arial", 10), Brushes.Yellow, blob.Rect.X, blob.Rect.Y - 15);

                    nesneSayisi++;
                }
                lblDurum.Text = $"Bulunan Büyük Nesne: {nesneSayisi} (Filtre: >{minSize}px)";
            }

            pictureBox1.Image = resizedFrame;
            currentIndex++;
        }

        private unsafe Bitmap GetMotionMask(Bitmap bg, Bitmap curr)
        {
            int w = bg.Width; int h = bg.Height;
            Bitmap mask = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            BitmapData dBg = bg.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dCurr = curr.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dMask = mask.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            byte* pBg = (byte*)dBg.Scan0; byte* pCurr = (byte*)dCurr.Scan0; byte* pMask = (byte*)dMask.Scan0;
            int len = w * h * 3;

            Parallel.For(0, len / 3, i => {
                int j = i * 3;
                int g1 = (pBg[j] + pBg[j + 1] + pBg[j + 2]) / 3;
                int g2 = (pCurr[j] + pCurr[j + 1] + pCurr[j + 2]) / 3;
                byte val = (Math.Abs(g1 - g2) > 40) ? (byte)255 : (byte)0;
                pMask[j] = val; pMask[j + 1] = val; pMask[j + 2] = val;
            });

            bg.UnlockBits(dBg); curr.UnlockBits(dCurr); mask.UnlockBits(dMask);
            return mask;
        }

        private unsafe List<Blob> FindBlobsAndFilter(Bitmap mask, int minArea)
        {
            List<Blob> blobs = new List<Blob>();
            int w = mask.Width; int h = mask.Height;
            bool[,] visited = new bool[w, h];

            BitmapData data = mask.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            byte* ptr = (byte*)data.Scan0;
            int stride = data.Stride;

            for (int y = 0; y < h; y += 3)
            {
                for (int x = 0; x < w; x += 3)
                {
                    if (!visited[x, y] && ptr[y * stride + x * 3] > 128)
                    {
                        Blob newBlob = FloodFillAnalysis(ptr, stride, w, h, x, y, visited);

                        if (newBlob.Area > minArea)
                        {
                            blobs.Add(newBlob);
                        }
                    }
                }
            }
            mask.UnlockBits(data);
            return blobs;
        }

        private unsafe Blob FloodFillAnalysis(byte* ptr, int stride, int w, int h, int startX, int startY, bool[,] visited)
        {
            int minX = startX, maxX = startX, minY = startY, maxY = startY;
            int pixelCount = 0;

            Stack<Point> stack = new Stack<Point>();
            stack.Push(new Point(startX, startY));
            visited[startX, startY] = true;

            while (stack.Count > 0)
            {
                Point p = stack.Pop();
                pixelCount++; 

                if (p.X < minX) minX = p.X; if (p.X > maxX) maxX = p.X;
                if (p.Y < minY) minY = p.Y; if (p.Y > maxY) maxY = p.Y;

                
                int[] dx = { 2, -2, 0, 0 };
                int[] dy = { 0, 0, 2, -2 };

                for (int i = 0; i < 4; i++)
                {
                    int nx = p.X + dx[i]; int ny = p.Y + dy[i];
                    if (nx >= 0 && nx < w && ny >= 0 && ny < h)
                    {
                        if (!visited[nx, ny] && ptr[ny * stride + nx * 3] > 128)
                        {
                            visited[nx, ny] = true;
                            stack.Push(new Point(nx, ny));
                        }
                    }
                }
            }

            Blob b = new Blob();
            b.Rect = new Rectangle(minX, minY, maxX - minX + 1, maxY - minY + 1);
            b.Area = pixelCount;
            return b;
        }
    }
}