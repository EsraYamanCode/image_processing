using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace odev2
{
    public partial class Form1 : Form
    {
        Bitmap originalImage;

        public Form1()
        {
            InitializeComponent();

           
            this.btnResimSec.Click += BtnResimSec_Click;
            this.btnIsle.Click += BtnIsle_Click;
            this.trackThreshold.Scroll += (s, e) => lblThreshold.Text = trackThreshold.Value.ToString();
        }

        private void BtnResimSec_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resimler|*.jpg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                originalImage = new Bitmap(ofd.FileName);

                if (originalImage.Width > 1000)
                    originalImage = new Bitmap(originalImage, new Size(1000, (int)(1000.0 / originalImage.Width * originalImage.Height)));

                pictureBoxOriginal.Image = originalImage;
                pictureBoxResult.Image = null;
            }
        }

        private void BtnIsle_Click(object sender, EventArgs e)
        {
            if (originalImage == null) return;

            this.Cursor = Cursors.WaitCursor; 

            Bitmap grayImage = MakeGrayscale(originalImage);

          
            Bitmap background = FastMeanBlur(grayImage, 40);

            Bitmap shadowRemoved = RemoveShadow(grayImage, background);

            Bitmap finalResult = ApplyThreshold(shadowRemoved, trackThreshold.Value);

            pictureBoxResult.Image = finalResult;
            this.Cursor = Cursors.Default;
        }

        private unsafe Bitmap MakeGrayscale(Bitmap src)
        {
            Bitmap dst = new Bitmap(src.Width, src.Height, PixelFormat.Format24bppRgb);
            BitmapData srcData = src.LockBits(new Rectangle(0, 0, src.Width, src.Height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = dst.LockBits(new Rectangle(0, 0, dst.Width, dst.Height), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int pixelCount = src.Width * src.Height;
            byte* pSrc = (byte*)srcData.Scan0;
            byte* pDst = (byte*)dstData.Scan0;

            Parallel.For(0, pixelCount, i =>
            {
                int idx = i * 3;
                byte gray = (byte)((pSrc[idx] + pSrc[idx + 1] + pSrc[idx + 2]) / 3);
                pDst[idx] = gray;
                pDst[idx + 1] = gray;
                pDst[idx + 2] = gray;
            });

            src.UnlockBits(srcData);
            dst.UnlockBits(dstData);
            return dst;
        }

        
        private unsafe Bitmap FastMeanBlur(Bitmap src, int radius)
        {
            
            int smallW = src.Width / radius;
            int smallH = src.Height / radius;
            if (smallW < 1) smallW = 1;
            if (smallH < 1) smallH = 1;

            Bitmap small = new Bitmap(src, new Size(smallW, smallH));

            Bitmap blurred = new Bitmap(small, new Size(src.Width, src.Height));
            return blurred;
        }

        private unsafe Bitmap RemoveShadow(Bitmap grayImg, Bitmap bgImg)
        {
            Bitmap res = new Bitmap(grayImg.Width, grayImg.Height, PixelFormat.Format24bppRgb);

            BitmapData grayData = grayImg.LockBits(new Rectangle(0, 0, grayImg.Width, grayImg.Height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData bgData = bgImg.LockBits(new Rectangle(0, 0, bgImg.Width, bgImg.Height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData resData = res.LockBits(new Rectangle(0, 0, res.Width, res.Height), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int bytes = grayImg.Width * grayImg.Height * 3;
            byte* pGray = (byte*)grayData.Scan0;
            byte* pBg = (byte*)bgData.Scan0;
            byte* pRes = (byte*)resData.Scan0;

            Parallel.For(0, bytes, i =>
            {
                double grayVal = pGray[i];
                double bgVal = pBg[i];

                if (bgVal == 0) bgVal = 1; 

                double result = (grayVal / bgVal) * 255.0;

                if (result > 255) result = 255;
                if (result < 0) result = 0;

                pRes[i] = (byte)result;
            });

            grayImg.UnlockBits(grayData);
            bgImg.UnlockBits(bgData);
            res.UnlockBits(resData);
            return res;
        }

        private unsafe Bitmap ApplyThreshold(Bitmap src, int threshold)
        {
            Bitmap res = new Bitmap(src.Width, src.Height, PixelFormat.Format24bppRgb);
            BitmapData srcData = src.LockBits(new Rectangle(0, 0, src.Width, src.Height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData resData = res.LockBits(new Rectangle(0, 0, res.Width, res.Height), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int pixelCount = src.Width * src.Height;
            byte* pSrc = (byte*)srcData.Scan0;
            byte* pRes = (byte*)resData.Scan0;

            Parallel.For(0, pixelCount, i =>
            {
                int idx = i * 3;
                byte val = pSrc[idx]; 

                byte bin = (val < threshold) ? (byte)0 : (byte)255;

                pRes[idx] = bin;
                pRes[idx + 1] = bin;
                pRes[idx + 2] = bin;
            });

            src.UnlockBits(srcData);
            res.UnlockBits(resData);
            return res;
        }
    }
}