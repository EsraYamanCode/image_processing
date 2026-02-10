using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D; 
using System.Windows.Forms;

namespace _4.odev
{
    public partial class Form1 : Form
    {
        Bitmap originalImage;
        Bitmap displayedImage; 
        List<Point> polygonPoints = new List<Point>(); 
        bool isDrawing = false; 

        public Form1()
        {
            InitializeComponent();
        }

        
        private void btnResimSec_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resimler|*.jpg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                originalImage = new Bitmap(ofd.FileName);
                displayedImage = (Bitmap)originalImage.Clone();
                pictureBox1.Image = displayedImage;

                polygonPoints.Clear();
                isDrawing = true; 
                lblBilgi.Text = "Şimdi resim üzerinde bölgeyi seçmek için tıklayın.";
            }
        }

        private void pictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            if (!isDrawing || originalImage == null) return;

            polygonPoints.Add(e.Location);

            pictureBox1.Invalidate();
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            if (polygonPoints.Count > 1)
            {
                Pen redPen = new Pen(Color.Red, 2);

                e.Graphics.DrawLines(redPen, polygonPoints.ToArray());

                if (polygonPoints.Count > 2)
                {
                    Pen dashPen = new Pen(Color.Red, 1);
                    dashPen.DashStyle = DashStyle.Dash;
                    e.Graphics.DrawLine(dashPen, polygonPoints[polygonPoints.Count - 1], polygonPoints[0]);
                }
            }
        }

        private void btnUygula_Click(object sender, EventArgs e)
        {
            if (originalImage == null || polygonPoints.Count < 3)
            {
                MessageBox.Show("Lütfen önce resim seçin ve en az 3 nokta koyarak bir alan belirleyin.");
                return;
            }

            Bitmap blurImg = null;
            if (rbMean.Checked) blurImg = ApplyMeanFilter(originalImage, 5);
            else blurImg = ApplyGaussianFilter(originalImage);

            int matrix = rbNetHafif.Checked ? 3 : 5;
            Bitmap sharpImg = ApplySharpening(originalImage, blurImg, matrix);

            Bitmap finalResult = CombineImages(originalImage, sharpImg, blurImg, polygonPoints);

            pictureBox1.Image = finalResult;
            isDrawing = false; 
            lblBilgi.Text = "İşlem tamamlandı. Yeni bir seçim için 'Seçimi Sıfırla' diyebilirsiniz.";
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            if (originalImage == null) return;
            polygonPoints.Clear();
            displayedImage = (Bitmap)originalImage.Clone();
            pictureBox1.Image = displayedImage;
            isDrawing = true;
            pictureBox1.Invalidate();
        }

        private Bitmap CombineImages(Bitmap original, Bitmap insideImg, Bitmap outsideImg, List<Point> points)
        {
            Bitmap result = new Bitmap(original.Width, original.Height);

            Bitmap mask = new Bitmap(original.Width, original.Height);
            using (Graphics g = Graphics.FromImage(mask))
            {
                g.Clear(Color.Black); 
                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddPolygon(points.ToArray());
                    g.FillPath(Brushes.White, path); 
                }
            }

            for (int x = 0; x < original.Width; x++)
            {
                for (int y = 0; y < original.Height; y++)
                {
                    Color maskColor = mask.GetPixel(x, y);

                    if (maskColor.R > 128) 
                    {
                        result.SetPixel(x, y, insideImg.GetPixel(x, y));
                    }
                    else 
                    {
                        result.SetPixel(x, y, outsideImg.GetPixel(x, y));
                    }
                }
            }
            return result;
        }

        private Bitmap ApplyMeanFilter(Bitmap bmp, int size)
        {
            Bitmap res = new Bitmap(bmp.Width, bmp.Height);
            int offset = size / 2;
            int area = size * size;
            for (int x = offset; x < bmp.Width - offset; x++)
            {
                for (int y = offset; y < bmp.Height - offset; y++)
                {
                    int r = 0, g = 0, b = 0;
                    for (int i = -offset; i <= offset; i++)
                    {
                        for (int j = -offset; j <= offset; j++)
                        {
                            Color c = bmp.GetPixel(x + i, y + j);
                            r += c.R; g += c.G; b += c.B;
                        }
                    }
                    res.SetPixel(x, y, Color.FromArgb(r / area, g / area, b / area));
                }
            }
            return res;
        }

        private Bitmap ApplyGaussianFilter(Bitmap bmp)
        {
            Bitmap res = new Bitmap(bmp.Width, bmp.Height);
            int[,] kernel = { { 1, 2, 1 }, { 2, 4, 2 }, { 1, 2, 1 } };
            int sum = 16;
            for (int x = 1; x < bmp.Width - 1; x++)
            {
                for (int y = 1; y < bmp.Height - 1; y++)
                {
                    int r = 0, g = 0, b = 0;
                    for (int i = -1; i <= 1; i++)
                    {
                        for (int j = -1; j <= 1; j++)
                        {
                            Color c = bmp.GetPixel(x + i, y + j);
                            int k = kernel[i + 1, j + 1];
                            r += c.R * k; g += c.G * k; b += c.B * k;
                        }
                    }
                    res.SetPixel(x, y, Color.FromArgb(r / sum, g / sum, b / sum));
                }
            }
            return res;
        }

        private Bitmap ApplySharpening(Bitmap org, Bitmap blur, int matrix)
        {
            Bitmap result = new Bitmap(org.Width, org.Height);
            int factor = (matrix == 3) ? 2 : 3; 

            for (int x = 0; x < org.Width; x++)
            {
                for (int y = 0; y < org.Height; y++)
                {
                    Color cOrg = org.GetPixel(x, y);
                    Color cBlur = blur.GetPixel(x, y);

                  
                    int r = Clamp(factor * cOrg.R - (factor - 1) * cBlur.R);
                    int g = Clamp(factor * cOrg.G - (factor - 1) * cBlur.G);
                    int b = Clamp(factor * cOrg.B - (factor - 1) * cBlur.B);

                    result.SetPixel(x, y, Color.FromArgb(r, g, b));
                }
            }
            return result;
        }

        private int Clamp(int value)
        {
            if (value < 0) return 0;
            if (value > 255) return 255;
            return value;
        }
    }
}