using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace odev3.c
{
    public partial class Form1 : Form
    {
        Bitmap img1, img2;

        public Form1()
        {
            InitializeComponent();
            this.btnResim1.Click += BtnResim1_Click;
            this.btnResim2.Click += BtnResim2_Click;
            this.btnNormalize.Click += BtnNormalize_Click;
        }

        private void BtnResim1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resimler|*.jpg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                img1 = new Bitmap(ofd.FileName);
                if (img1.Width > 600) img1 = new Bitmap(img1, new Size(500, (int)(500.0 / img1.Width * img1.Height)));
                picResim1.Image = img1;
            }
        }

        private void BtnResim2_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resimler|*.jpg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                Bitmap temp = new Bitmap(ofd.FileName);
                Size targetSize = (img1 != null) ? img1.Size : new Size(500, 500);
                img2 = new Bitmap(temp, targetSize);
                picResim2.Image = img2;
            }
        }

        private void BtnNormalize_Click(object sender, EventArgs e)
        {
            if (img1 == null || img2 == null)
            {
                MessageBox.Show("Lütfen iki resmi de yükleyin.");
                return;
            }

            Bitmap result = AddAndNormalize(img1, img2);
            picSonuc.Image = result;
        }

        private unsafe Bitmap AddAndNormalize(Bitmap bmp1, Bitmap bmp2)
        {
            int width = bmp1.Width;
            int height = bmp1.Height;
            Bitmap res = new Bitmap(width, height, PixelFormat.Format24bppRgb);

            BitmapData d1 = bmp1.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData d2 = bmp2.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dRes = res.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int bytes = width * height * 3;
            byte* ptr1 = (byte*)d1.Scan0;
            byte* ptr2 = (byte*)d2.Scan0;
            byte* ptrRes = (byte*)dRes.Scan0;

            int minSum = 255 + 255; 
            int maxSum = 0;         

            for (int i = 0; i < bytes; i++)
            {
                int sum = ptr1[i] + ptr2[i]; 

                if (sum < minSum) minSum = sum;
                if (sum > maxSum) maxSum = sum;
            }

            if (maxSum == minSum) maxSum = minSum + 1;

            
            double range = maxSum - minSum;
            double scale = 255.0 / range;

            Parallel.For(0, bytes, i =>
            {
                int rawSum = ptr1[i] + ptr2[i];

                double normalized = (rawSum - minSum) * scale;

                if (normalized > 255) normalized = 255;
                if (normalized < 0) normalized = 0;

                ptrRes[i] = (byte)normalized;
            });

            bmp1.UnlockBits(d1);
            bmp2.UnlockBits(d2);
            res.UnlockBits(dRes);

            lblBilgi.Text = $"Analiz: Toplam değerleri [{minSum} - {maxSum}] aralığından [0 - 255] aralığına sıkıştırıldı.";

            return res;
        }
    }
}