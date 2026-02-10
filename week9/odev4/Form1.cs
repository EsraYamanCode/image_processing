using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace odev4
{
    public partial class Form1 : Form
    {
        Bitmap bgImage, objectImage;

        public Form1()
        {
            InitializeComponent();

            this.btnArkaPlan.Click += BtnArkaPlan_Click;
            this.btnNesne.Click += BtnNesne_Click;
            this.btnIsle.Click += BtnIsle_Click;

            this.trackThreshold.Scroll += (s, e) => {
                lblThreshold.Text = trackThreshold.Value.ToString();
                if (bgImage != null && objectImage != null) BtnIsle_Click(null, null);
            };
        }

        private void BtnArkaPlan_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resimler|*.jpg;*.png;*.bmp";
            ofd.Title = "Boş Zemin Resmini Seçin";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                bgImage = new Bitmap(ofd.FileName);
                if (bgImage.Width > 600) bgImage = new Bitmap(bgImage, new Size(500, (int)(500.0 / bgImage.Width * bgImage.Height)));
                picArkaPlan.Image = bgImage;
            }
        }

        private void BtnNesne_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resimler|*.jpg;*.png;*.bmp";
            ofd.Title = "Nesneli Resmi Seçin";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                Bitmap temp = new Bitmap(ofd.FileName);
                Size targetSize = (bgImage != null) ? bgImage.Size : new Size(500, 500);
                objectImage = new Bitmap(temp, targetSize);

                picNesne.Image = objectImage;
            }
        }

        private void BtnIsle_Click(object sender, EventArgs e)
        {
            if (bgImage == null || objectImage == null)
            {
                return;
            }

            Bitmap result = SubtractAndThreshold(bgImage, objectImage, trackThreshold.Value);
            picSonuc.Image = result;
        }

        private unsafe Bitmap SubtractAndThreshold(Bitmap bg, Bitmap obj, int threshold)
        {
            int width = bg.Width;
            int height = bg.Height;
            Bitmap res = new Bitmap(width, height, PixelFormat.Format24bppRgb);

            BitmapData dBg = bg.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dObj = obj.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dRes = res.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int bytes = width * height * 3;
            byte* ptrBg = (byte*)dBg.Scan0;
            byte* ptrObj = (byte*)dObj.Scan0;
            byte* ptrRes = (byte*)dRes.Scan0;

            Parallel.For(0, bytes / 3, i =>
            {
                int idx = i * 3;

               
                int grayBg = (ptrBg[idx] + ptrBg[idx + 1] + ptrBg[idx + 2]) / 3;
                int grayObj = (ptrObj[idx] + ptrObj[idx + 1] + ptrObj[idx + 2]) / 3;

                int diff = Math.Abs(grayObj - grayBg);

                byte pixelValue = (diff > threshold) ? (byte)255 : (byte)0;

                ptrRes[idx] = pixelValue;     
                ptrRes[idx + 1] = pixelValue; 
                ptrRes[idx + 2] = pixelValue; 
            });

            bg.UnlockBits(dBg);
            obj.UnlockBits(dObj);
            res.UnlockBits(dRes);

            return res;
        }
    }
}