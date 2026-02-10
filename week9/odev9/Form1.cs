using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace odev9
{
    public partial class Form1 : Form
    {
        Bitmap imgText, imgBg;

        public Form1()
        {
            InitializeComponent();

            this.btnYazili.Click += BtnYazili_Click;
            this.btnZemin.Click += BtnZemin_Click;
            this.btnIsle.Click += BtnIsle_Click;

            this.trackGamma.Scroll += (s, e) => {
                double val = trackGamma.Value / 10.0;
                lblGamma.Text = val.ToString("F1");
                if (imgText != null && imgBg != null) BtnIsle_Click(null, null);
            };
        }

        private void BtnYazili_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resimler|*.jpg;*.png";
            ofd.Title = "Yazılı (Gölgeli) Resmi Seçin";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                imgText = new Bitmap(ofd.FileName);
                if (imgText.Width > 800) imgText = new Bitmap(imgText, new Size(800, (int)(800.0 / imgText.Width * imgText.Height)));
                picYazili.Image = imgText;
            }
        }

        private void BtnZemin_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resimler|*.jpg;*.png";
            ofd.Title = "Boş Zemin Resmini Seçin";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                Bitmap temp = new Bitmap(ofd.FileName);
                Size targetSize = (imgText != null) ? imgText.Size : new Size(800, 600);
                imgBg = new Bitmap(temp, targetSize);
                picZemin.Image = imgBg;
            }
        }

        private void BtnIsle_Click(object sender, EventArgs e)
        {
            if (imgText == null || imgBg == null)
            {
                return;
            }

            double gamma = trackGamma.Value / 10.0;
            Bitmap result = ApplyShadingCorrection(imgText, imgBg, gamma);
            picSonuc.Image = result;
        }
        private unsafe Bitmap ApplyShadingCorrection(Bitmap txt, Bitmap bg, double gamma)
        {
            int w = txt.Width;
            int h = txt.Height;
            Bitmap res = new Bitmap(w, h, PixelFormat.Format24bppRgb);

            BitmapData dTxt = txt.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dBg = bg.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dRes = res.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            byte* pTxt = (byte*)dTxt.Scan0;
            byte* pBg = (byte*)dBg.Scan0;
            byte* pRes = (byte*)dRes.Scan0;

            int bytes = w * h * 3;

            Parallel.For(0, bytes, i =>
            {
                double valTxt = pTxt[i];
                double valBg = pBg[i];

                if (valBg == 0) valBg = 1;

                double normalized = valTxt / valBg;

                double pixelVal = normalized * 255.0;

                if (pixelVal > 255) pixelVal = 255;
                if (pixelVal < 0) pixelVal = 0;

                if (gamma != 1.0)
                {
                    double range = pixelVal / 255.0;
                    pixelVal = 255.0 * Math.Pow(range, gamma);
                }

                pRes[i] = (byte)pixelVal;
            });

            txt.UnlockBits(dTxt);
            bg.UnlockBits(dBg);
            res.UnlockBits(dRes);

            return res;
        }
    }
}