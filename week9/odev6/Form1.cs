using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace odev6
{
    public partial class Form1 : Form
    {
        string[] imageFiles;
        int currentFrameIndex = 0;
        Bitmap previousFrame = null;

        List<Rectangle> lastSeenObjects = new List<Rectangle>();
        int noMotionTimer = 0; 

        public Form1()
        {
            InitializeComponent();
            CheckForIllegalCrossThreadCalls = false;

            this.btnVideoSec.Text = "KLASÖR SEÇ\n(Resimler)";
            this.btnVideoSec.Click += BtnVideoSec_Click;
            this.timer1.Tick += Timer1_Tick;
            this.timer1.Interval = 50;
        }

        private void BtnVideoSec_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            fbd.Description = "Resim klasörünü seçin";

            if (fbd.ShowDialog() == DialogResult.OK)
            {
                imageFiles = Directory.GetFiles(fbd.SelectedPath, "*.jpg");
                if (imageFiles.Length == 0) imageFiles = Directory.GetFiles(fbd.SelectedPath, "*.png");

                if (imageFiles.Length > 0)
                {
                    Array.Sort(imageFiles);
                    currentFrameIndex = 0;
                    previousFrame = null;
                    lastSeenObjects.Clear(); 
                    timer1.Start();
                }
            }
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            if (currentFrameIndex >= imageFiles.Length) currentFrameIndex = 0;

            Bitmap currentFrame = new Bitmap(imageFiles[currentFrameIndex]);
            Bitmap processFrame = new Bitmap(currentFrame, new Size(400, 300));

            if (previousFrame == null)
            {
                previousFrame = processFrame;
                currentFrameIndex++;
                return;
            }

            Bitmap motionMask = GetMotionMask(previousFrame, processFrame);

            ApplyDilation(motionMask);

            List<Rectangle> currentObjects = FindSeparateBlobs(motionMask);

            if (currentObjects.Count > 0)
            {
                lastSeenObjects = currentObjects;
                noMotionTimer = 0;
            }
            else
            {
                noMotionTimer++;
            }

            previousFrame.Dispose();
            previousFrame = processFrame;

            using (Graphics g = Graphics.FromImage(currentFrame))
            {
                float scaleX = (float)currentFrame.Width / 400;
                float scaleY = (float)currentFrame.Height / 300;

                foreach (Rectangle rect in lastSeenObjects)
                {
                    Rectangle bigRect = new Rectangle(
                        (int)(rect.X * scaleX), (int)(rect.Y * scaleY),
                        (int)(rect.Width * scaleX), (int)(rect.Height * scaleY)
                    );

                    int cx = bigRect.X + (bigRect.Width / 2);
                    int cy = bigRect.Y + (bigRect.Height / 2);

                    double ratio = (double)bigRect.Height / bigRect.Width;
                    string label = (ratio > 1.3) ? "INSAN" : "NESNE";

                    Color drawColor;
                    if (noMotionTimer > 5) drawColor = Color.Gray;  
                    else drawColor = (label == "INSAN") ? Color.Lime : Color.Orange;

                    Pen pen = new Pen(drawColor, 3);

                    g.DrawRectangle(pen, bigRect);
                    g.DrawString(label, new Font("Arial", 12, FontStyle.Bold), new SolidBrush(drawColor), bigRect.X, bigRect.Y - 20);

                    Pen crossPen = new Pen(Color.Red, 3);
                    g.DrawLine(crossPen, cx - 15, cy, cx + 15, cy);
                    g.DrawLine(crossPen, cx, cy - 15, cx, cy + 15);
                }

                string durum = (noMotionTimer > 5) ? "Hafızadaki Konum (Hareket Yok)" : "Canlı Takip";
                lblDurum.Text = $"{durum} - Tespit: {lastSeenObjects.Count}";
            }

            pictureBox1.Image = currentFrame;
            currentFrameIndex++;
        }

        private unsafe Bitmap GetMotionMask(Bitmap prev, Bitmap curr)
        {
            int w = prev.Width; int h = prev.Height;
            Bitmap mask = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            BitmapData dP = prev.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dC = curr.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dM = mask.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);

            byte* pP = (byte*)dP.Scan0; byte* pC = (byte*)dC.Scan0; byte* pM = (byte*)dM.Scan0;
            int len = w * h * 3;

            Parallel.For(0, len / 3, i => {
                int j = i * 3;
                int g1 = (pP[j] + pP[j + 1] + pP[j + 2]) / 3;
                int g2 = (pC[j] + pC[j + 1] + pC[j + 2]) / 3;
                byte val = (Math.Abs(g1 - g2) > 25) ? (byte)255 : (byte)0;
                pM[j] = val; pM[j + 1] = val; pM[j + 2] = val;
            });

            prev.UnlockBits(dP); curr.UnlockBits(dC); mask.UnlockBits(dM);
            return mask;
        }
        private unsafe void ApplyDilation(Bitmap mask)
        {
            Bitmap temp = (Bitmap)mask.Clone();
            int w = mask.Width; int h = mask.Height;

            BitmapData srcData = temp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = mask.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            byte* src = (byte*)srcData.Scan0;
            byte* dst = (byte*)dstData.Scan0;
            int stride = srcData.Stride;

            for (int y = 1; y < h - 1; y++)
            {
                byte* pDstRow = dst + (y * stride);
                for (int x = 1; x < w - 1; x++)
                {
                    if (GetPixel(src, stride, x, y) > 0 ||
                        GetPixel(src, stride, x + 1, y) > 0 || GetPixel(src, stride, x - 1, y) > 0 ||
                        GetPixel(src, stride, x, y + 1) > 0 || GetPixel(src, stride, x, y - 1) > 0)
                    {
                        pDstRow[x * 3] = 255;
                        pDstRow[x * 3 + 1] = 255;
                        pDstRow[x * 3 + 2] = 255;
                    }
                }
            }
            temp.UnlockBits(srcData);
            mask.UnlockBits(dstData);
        }

        private unsafe byte GetPixel(byte* ptr, int stride, int x, int y)
        {
            return ptr[y * stride + x * 3];
        }

        private unsafe List<Rectangle> FindSeparateBlobs(Bitmap mask)
        {
            List<Rectangle> blobs = new List<Rectangle>();
            int w = mask.Width; int h = mask.Height;
            bool[,] visited = new bool[w, h];
            BitmapData data = mask.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            byte* ptr = (byte*)data.Scan0;
            int stride = data.Stride;

            for (int y = 0; y < h; y += 2)
            {
                for (int x = 0; x < w; x += 2)
                {
                    if (!visited[x, y] && ptr[y * stride + x * 3] > 128)
                    {
                        Rectangle blob = FloodFill(ptr, stride, w, h, x, y, visited);
                        if (blob.Width > 15 && blob.Height > 15) blobs.Add(blob);
                    }
                }
            }
            mask.UnlockBits(data);
            return blobs;
        }

        private unsafe Rectangle FloodFill(byte* ptr, int stride, int w, int h, int startX, int startY, bool[,] visited)
        {
            int minX = startX, maxX = startX, minY = startY, maxY = startY;
            Stack<Point> stack = new Stack<Point>();
            stack.Push(new Point(startX, startY));
            visited[startX, startY] = true;

            while (stack.Count > 0)
            {
                Point p = stack.Pop();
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
            return new Rectangle(minX, minY, maxX - minX + 1, maxY - minY + 1);
        }
    }
}