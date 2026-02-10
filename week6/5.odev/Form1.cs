using System;
using System.Drawing;
using System.Drawing.Drawing2D; 
using System.Windows.Forms;

namespace _5.odev
{
    public partial class Form1 : Form
    {
        Bitmap originalImage;
        Point mousePos = Point.Empty; 
        bool isMouseOver = false;     

        public Form1()
        {
            InitializeComponent();

            this.pictureBox1.MouseMove += PictureBox1_MouseMove;
            this.pictureBox1.MouseLeave += PictureBox1_MouseLeave;
            this.pictureBox1.Paint += PictureBox1_Paint;
            this.btnResimSec.Click += BtnResimSec_Click;

            this.numSize.ValueChanged += (s, e) => pictureBox1.Invalidate();
            this.trackEdge.Scroll += (s, e) => pictureBox1.Invalidate();
            this.trackIntensity.Scroll += (s, e) => pictureBox1.Invalidate();
            this.cmbAlgo.SelectedIndexChanged += (s, e) => pictureBox1.Invalidate();
        }

        private void BtnResimSec_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resimler|*.jpg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                originalImage = new Bitmap(ofd.FileName);
                pictureBox1.Image = null; 
                pictureBox1.Invalidate(); 
            }
        }

        private void PictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (originalImage == null) return;
            mousePos = e.Location; 
            isMouseOver = true;
            pictureBox1.Invalidate(); 
        }

        private void PictureBox1_MouseLeave(object sender, EventArgs e)
        {
            isMouseOver = false;
            pictureBox1.Invalidate(); 
        }

        private void PictureBox1_Paint(object sender, PaintEventArgs e)
        {
            if (originalImage == null) return;

            e.Graphics.DrawImage(originalImage, 0, 0);

            if (isMouseOver)
            {
                int size = (int)numSize.Value;
                int radius = size / 2;

                Rectangle roi = new Rectangle(mousePos.X - radius, mousePos.Y - radius, size, size);

                roi.Intersect(new Rectangle(0, 0, originalImage.Width, originalImage.Height));

                if (roi.Width > 0 && roi.Height > 0)
                {
                    Bitmap rawPatch = originalImage.Clone(roi, originalImage.PixelFormat);

                    Bitmap processedPatch = ApplyEffect(rawPatch);

                    DrawPatchWithShape(e.Graphics, processedPatch, roi);
                }
            }
        }

        private Bitmap ApplyEffect(Bitmap patch)
        {
            double[,] kernel;
            if (cmbAlgo.SelectedIndex == 0) 
            {
                kernel = new double[,] {
                    { -1, -1, -1 },
                    { -1,  9, -1 },
                    { -1, -1, -1 }
                };
            }
            else 
            {
                kernel = new double[,] {
                    { -1, -1, -1 },
                    { -1,  8, -1 },
                    { -1, -1, -1 }
                };
            }

            Bitmap result = new Bitmap(patch.Width, patch.Height);
            int intensity = trackIntensity.Value; 

            for (int x = 1; x < patch.Width - 1; x++)
            {
                for (int y = 1; y < patch.Height - 1; y++)
                {
                    double r = 0, g = 0, b = 0;

                    for (int i = -1; i <= 1; i++)
                    {
                        for (int j = -1; j <= 1; j++)
                        {
                            Color c = patch.GetPixel(x + i, y + j);
                            double k = kernel[i + 1, j + 1];
                            r += c.R * k;
                            g += c.G * k;
                            b += c.B * k;
                        }
                    }

                    int rNew = Math.Min(255, Math.Max(0, (int)r));
                    int gNew = Math.Min(255, Math.Max(0, (int)g));
                    int bNew = Math.Min(255, Math.Max(0, (int)b));

                    Color originalPx = patch.GetPixel(x, y);

                    double ratio = intensity / 100.0;

                    int finalR = (int)(originalPx.R * (1 - ratio) + rNew * ratio);
                    int finalG = (int)(originalPx.G * (1 - ratio) + gNew * ratio);
                    int finalB = (int)(originalPx.B * (1 - ratio) + bNew * ratio);

                    result.SetPixel(x, y, Color.FromArgb(finalR, finalG, finalB));
                }
            }
            return result;
        }
        private void DrawPatchWithShape(Graphics g, Bitmap processedPatch, Rectangle rect)
        {

            int w = processedPatch.Width;
            int h = processedPatch.Height;

            int requestedSize = (int)numSize.Value;
            int radius = requestedSize / 2;
            int featherPercent = trackEdge.Value;

            Bitmap finalDraw = new Bitmap(w, h);

            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    Color c = processedPatch.GetPixel(x, y);
                    int alpha = 255;

                    int absoluteX = rect.X + x;
                    int absoluteY = rect.Y + y;

                   
                    double dist = Math.Sqrt(Math.Pow(absoluteX - mousePos.X, 2) + Math.Pow(absoluteY - mousePos.Y, 2));

                    if (rbDaire.Checked) 
                    {
                        if (dist > radius)
                        {
                            alpha = 0;
                        }
                        else
                        {
                            
                            double featherStart = radius * (1.0 - (featherPercent / 100.0));
                            if (dist > featherStart)
                            {
                                double factor = (radius - dist) / (radius - featherStart);
                                alpha = (int)(255 * factor);
                            }
                        }
                    }
                    else 
                    {
                        
                        int leftDist = absoluteX - (mousePos.X - radius);
                        int rightDist = (mousePos.X + radius) - absoluteX;
                        int topDist = absoluteY - (mousePos.Y - radius);
                        int bottomDist = (mousePos.Y + radius) - absoluteY;

                        int minEdgeDist = Math.Min(Math.Min(leftDist, rightDist), Math.Min(topDist, bottomDist));

                        double featherSize = radius * (featherPercent / 100.0);

                        if (minEdgeDist < featherSize && minEdgeDist >= 0)
                        {
                            double factor = minEdgeDist / featherSize;
                            alpha = (int)(255 * factor);
                        }
                        else if (minEdgeDist < 0) 
                        {
                            alpha = 0;
                        }
                    }

                    if (alpha < 0) alpha = 0; if (alpha > 255) alpha = 255;

                    finalDraw.SetPixel(x, y, Color.FromArgb(alpha, c.R, c.G, c.B));
                }
            }

            g.DrawImage(finalDraw, rect.X, rect.Y);
        }
    }
}