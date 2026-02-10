using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace _6.odev
{
    public partial class Form1 : Form
    {
        Bitmap originalImage;
        Bitmap displayedImage; 
        List<Point> points = new List<Point>(); 
        bool isSelecting = false;

        public Form1()
        {
            InitializeComponent();
            this.pictureBox1.MouseClick += PictureBox1_MouseClick;
            this.pictureBox1.Paint += PictureBox1_Paint;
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

                points.Clear();
                isSelecting = true;
                lblBilgi.Text = "Mouse ile tıklayarak alanın sınırlarını belirleyin.";
            }
        }

        private void PictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            if (!isSelecting || originalImage == null) return;

            points.Add(e.Location);
            pictureBox1.Invalidate(); 
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            if (originalImage == null) return;
            points.Clear();
            displayedImage = (Bitmap)originalImage.Clone();
            pictureBox1.Image = displayedImage;
            isSelecting = true;
        }

        private void PictureBox1_Paint(object sender, PaintEventArgs e)
        {
            if (points.Count > 1)
            {
                Pen p = new Pen(Color.Red, 3);
                e.Graphics.DrawLines(p, points.ToArray());

                if (points.Count > 2)
                {
                    Pen dashed = new Pen(Color.Red, 1);
                    dashed.DashStyle = DashStyle.Dash;
                    e.Graphics.DrawLine(dashed, points[points.Count - 1], points[0]);
                }
            }
        }

        private void btnUygula_Click(object sender, EventArgs e)
        {
            if (originalImage == null || points.Count < 3)
            {
                MessageBox.Show("Lütfen en az 3 nokta koyarak kapalı bir alan oluşturun.");
                return;
            }

            Bitmap imgInside = ApplySelectedEffect(originalImage, cmbIc.SelectedIndex);
            Bitmap imgOutside = ApplySelectedEffect(originalImage, cmbDis.SelectedIndex);

            Bitmap result = CombineImages(imgInside, imgOutside, points);

            using (Graphics g = Graphics.FromImage(result))
            {
                Pen p = new Pen(Color.Blue, 3); 
                g.DrawPolygon(p, points.ToArray());
            }

            pictureBox1.Image = result;
            isSelecting = false; 
            lblBilgi.Text = "İşlem tamamlandı.";
        }

        private Bitmap ApplySelectedEffect(Bitmap src, int index)
        {
            switch (index)
            {
                case 0: return (Bitmap)src.Clone(); 
                case 1: return ApplySharpen(src, 3); 
                case 2: return ApplySharpen(src, 5); 
                case 3: return ApplyMeanFilter(src); 
                case 4: return ApplyGaussianFilter(src); 
                default: return (Bitmap)src.Clone();
            }
        }

        private Bitmap CombineImages(Bitmap insideImg, Bitmap outsideImg, List<Point> polyPoints)
        {
            Bitmap result = new Bitmap(insideImg.Width, insideImg.Height);

            Bitmap mask = new Bitmap(insideImg.Width, insideImg.Height);
            using (Graphics g = Graphics.FromImage(mask))
            {
                g.Clear(Color.Black); 
                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddPolygon(polyPoints.ToArray());
                    g.FillPath(Brushes.White, path); 
                }
            }

            for (int x = 0; x < result.Width; x++)
            {
                for (int y = 0; y < result.Height; y++)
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


        private Bitmap ApplyMeanFilter(Bitmap bmp)
        {
            Bitmap res = new Bitmap(bmp.Width, bmp.Height);
            int size = 5;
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
            int[,] k = { { 1, 2, 1 }, { 2, 4, 2 }, { 1, 2, 1 } }; 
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
                            int val = k[i + 1, j + 1];
                            r += c.R * val; g += c.G * val; b += c.B * val;
                        }
                    }
                    res.SetPixel(x, y, Color.FromArgb(r / sum, g / sum, b / sum));
                }
            }
            return res;
        }

        private Bitmap ApplySharpen(Bitmap bmp, int matrix)
        {
            Bitmap res = new Bitmap(bmp.Width, bmp.Height);
            int factor = (matrix == 3) ? 2 : 4;

           Bitmap blurRef = ApplyMeanFilter(bmp);

            for (int x = 0; x < bmp.Width; x++)
            {
                for (int y = 0; y < bmp.Height; y++)
                {
                    Color cOrg = bmp.GetPixel(x, y);
                    Color cBlur = blurRef.GetPixel(x, y);

                    int r = Clamp(factor * cOrg.R - (factor - 1) * cBlur.R);
                    int g = Clamp(factor * cOrg.G - (factor - 1) * cBlur.G);
                    int b = Clamp(factor * cOrg.B - (factor - 1) * cBlur.B);

                    res.SetPixel(x, y, Color.FromArgb(r, g, b));
                }
            }
            return res;
        }

        private int Clamp(int val)
        {
            if (val < 0) return 0;
            if (val > 255) return 255;
            return val;
        }
    }
}