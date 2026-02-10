using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace _1.odev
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
        private void button1_Click(object sender, EventArgs e)
        {
            if (originalImage == null) return;
            Bitmap blurred = ApplyMedianFilter(originalImage, 3);
            pictureBox3.Image = ApplySharpening(originalImage, blurred);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (originalImage == null) return;
            Bitmap blurred = ApplyGaussianFilter(originalImage);

            pictureBox3.Image = ApplySharpening(originalImage, blurred);
        }

        private Bitmap ApplyMedianFilter(Bitmap bmp, int matrixSize)
        {
            Bitmap result = new Bitmap(bmp.Width, bmp.Height);
            int offset = matrixSize / 2;
            for (int x = offset; x < bmp.Width - offset; x++)
            {
                for (int y = offset; y < bmp.Height - offset; y++)
                {
                    List<int> r = new List<int>(), g = new List<int>(), b = new List<int>();
                    for (int i = -offset; i <= offset; i++)
                    {
                        for (int j = -offset; j <= offset; j++)
                        {
                            Color c = bmp.GetPixel(x + i, y + j);
                            r.Add(c.R); g.Add(c.G); b.Add(c.B);
                        }
                    }
                    r.Sort(); g.Sort(); b.Sort();
                    result.SetPixel(x, y, Color.FromArgb(r[r.Count / 2], g[g.Count / 2], b[b.Count / 2]));
                }
            }
            return result;
        }

        private Bitmap ApplyGaussianFilter(Bitmap bmp)
        {
            Bitmap result = new Bitmap(bmp.Width, bmp.Height);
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
                    result.SetPixel(x, y, Color.FromArgb(r / sum, g / sum, b / sum));
                }
            }
            return result;
        }

        private Bitmap ApplySharpening(Bitmap org, Bitmap blur)
        {
            Bitmap result = new Bitmap(org.Width, org.Height);
            for (int x = 0; x < org.Width; x++)
            {
                for (int y = 0; y < org.Height; y++)
                {
                    Color cOrg = org.GetPixel(x, y);
                    Color cBlur = blur.GetPixel(x, y);
                    int r = Math.Max(0, Math.Min(255, 2 * cOrg.R - cBlur.R));
                    int g = Math.Max(0, Math.Min(255, 2 * cOrg.G - cBlur.G));
                    int b = Math.Max(0, Math.Min(255, 2 * cOrg.B - cBlur.B));
                    result.SetPixel(x, y, Color.FromArgb(r, g, b));
                }
            }
            return result;
        }
    }
}