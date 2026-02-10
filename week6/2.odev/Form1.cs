using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace _2.odev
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

        

        private void btn3x3_Click(object sender, EventArgs e)
        {
            IslemiBaslat(3); 
        }

        private void btn5x5_Click(object sender, EventArgs e)
        {
            IslemiBaslat(5); 
        }

        private void btn9x9_Click(object sender, EventArgs e)
        {
            IslemiBaslat(9); 
        }

        private void btn13x13_Click(object sender, EventArgs e)
        {
            IslemiBaslat(13); 
        }

        private void IslemiBaslat(int matrisBoyutu)
        {
            if (originalImage == null) return;

            Bitmap bulanik = ApplyMeanFilter(originalImage, matrisBoyutu);

            Bitmap sonuc = ApplySharpening(originalImage, bulanik);

            pictureBox3.Image = sonuc;
        }

        private Bitmap ApplyMeanFilter(Bitmap bmp, int matrixSize)
        {
            Bitmap result = new Bitmap(bmp.Width, bmp.Height);
            int offset = matrixSize / 2;
            int totalPixels = matrixSize * matrixSize; 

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
                            r += c.R;
                            g += c.G;
                            b += c.B;
                        }
                    }

                    result.SetPixel(x, y, Color.FromArgb(r / totalPixels, g / totalPixels, b / totalPixels));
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

                    int r = Clamp(2 * cOrg.R - cBlur.R);
                    int g = Clamp(2 * cOrg.G - cBlur.G);
                    int b = Clamp(2 * cOrg.B - cBlur.B);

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