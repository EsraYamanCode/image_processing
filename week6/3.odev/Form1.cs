using System;
using System.Drawing;
using System.Windows.Forms;

namespace _3.odev
{
    public partial class Form1 : Form
    {
        Bitmap originalImage;

        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resimler|*.jpg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    originalImage = new Bitmap(ofd.FileName);
                    pictureBox4.Image = originalImage;
                    pictureBox3.Image = null;
                }
                catch { MessageBox.Show("Hata oluştu."); }
            }
        }

        private void btn3x3_Click(object sender, EventArgs e) { IslemiBaslat(3); }
        private void btn5x5_Click(object sender, EventArgs e) { IslemiBaslat(5); }
        private void btn9x9_Click(object sender, EventArgs e) { IslemiBaslat(9); }
        private void btn13x13_Click(object sender, EventArgs e) { IslemiBaslat(13); }

        private void IslemiBaslat(int matrisBoyutu)
        {
            if (originalImage == null) return;

            Bitmap bulanik = ApplyMeanFilter(originalImage, matrisBoyutu);

            Bitmap sonuc = ApplyNormalizedSharpening(originalImage, bulanik);

            pictureBox3.Image = sonuc;
        }

        private Bitmap ApplyMeanFilter(Bitmap bmp, int matrixSize)
        {
            Bitmap result = new Bitmap(bmp.Width, bmp.Height);
            int offset = matrixSize / 2;
            int area = matrixSize * matrixSize;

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
                    result.SetPixel(x, y, Color.FromArgb(r / area, g / area, b / area));
                }
            }
            return result;
        }

         private Bitmap ApplyNormalizedSharpening(Bitmap org, Bitmap blur)
        {
            int w = org.Width;
            int h = org.Height;
            Bitmap result = new Bitmap(w, h);

            int[,] rMap = new int[w, h];
            int[,] gMap = new int[w, h];
            int[,] bMap = new int[w, h];

            int minR = int.MaxValue, maxR = int.MinValue;
            int minG = int.MaxValue, maxG = int.MinValue;
            int minB = int.MaxValue, maxB = int.MinValue;

            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    Color cOrg = org.GetPixel(x, y);
                    Color cBlur = blur.GetPixel(x, y);

                    int r = 2 * cOrg.R - cBlur.R;
                    int g = 2 * cOrg.G - cBlur.G;
                    int b = 2 * cOrg.B - cBlur.B;

                    rMap[x, y] = r;
                    gMap[x, y] = g;
                    bMap[x, y] = b;

                    if (r < minR) minR = r; if (r > maxR) maxR = r;
                    if (g < minG) minG = g; if (g > maxG) maxG = g;
                    if (b < minB) minB = b; if (b > maxB) maxB = b;
                }
            }

            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    int r = Normalize(rMap[x, y], minR, maxR);
                    int g = Normalize(gMap[x, y], minG, maxG);
                    int b = Normalize(bMap[x, y], minB, maxB);

                    result.SetPixel(x, y, Color.FromArgb(r, g, b));
                }
            }

            return result;
        }

        private int Normalize(int value, int min, int max)
        {
            if (max == min) return value > 255 ? 255 : (value < 0 ? 0 : value);

            double val = (double)(value - min) / (max - min);
            int result = (int)(val * 255.0);

            if (result < 0) return 0;
            if (result > 255) return 255;
            return result;
        }
    }
}