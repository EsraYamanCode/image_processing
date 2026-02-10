using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace odev3
{
    public partial class Form1 : Form
    {
        Bitmap img1, img2;

        public Form1()
        {
            InitializeComponent();

            this.btnResim1.Click += BtnResim1_Click;
            this.btnResim2.Click += BtnResim2_Click;

            this.trackBar1.Scroll += (s, e) => { lblOran1.Text = "%" + trackBar1.Value; UpdateResult(); };
            this.trackBar2.Scroll += (s, e) => { lblOran2.Text = "%" + trackBar2.Value; UpdateResult(); };
        }

        private void BtnResim1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resimler|*.jpg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                img1 = new Bitmap(ofd.FileName);
                img1 = new Bitmap(img1, new Size(400, 400));
                picResim1.Image = img1;
                UpdateResult();
            }
        }

        private void BtnResim2_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resimler|*.jpg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                Bitmap temp = new Bitmap(ofd.FileName);
                Size targetSize = (img1 != null) ? img1.Size : new Size(400, 400);
                img2 = new Bitmap(temp, targetSize);

                picResim2.Image = img2;
                UpdateResult();
            }
        }

        private void UpdateResult()
        {
            if (img1 == null || img2 == null) return;

            if (img1.Width != img2.Width || img1.Height != img2.Height)
            {
                img2 = new Bitmap(img2, img1.Size);
            }

            float ratio1 = trackBar1.Value / 100.0f;
            float ratio2 = trackBar2.Value / 100.0f;

            Bitmap result = BlendImages(img1, img2, ratio1, ratio2);
            picSonuc.Image = result;
        }

        private unsafe Bitmap BlendImages(Bitmap bmp1, Bitmap bmp2, float w1, float w2)
        {
            Bitmap res = new Bitmap(bmp1.Width, bmp1.Height, PixelFormat.Format24bppRgb);

            BitmapData data1 = bmp1.LockBits(new Rectangle(0, 0, bmp1.Width, bmp1.Height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData data2 = bmp2.LockBits(new Rectangle(0, 0, bmp2.Width, bmp2.Height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dataRes = res.LockBits(new Rectangle(0, 0, res.Width, res.Height), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int bytes = bmp1.Width * bmp1.Height * 3;
            byte* ptr1 = (byte*)data1.Scan0;
            byte* ptr2 = (byte*)data2.Scan0;
            byte* ptrRes = (byte*)dataRes.Scan0;

            Parallel.For(0, bytes, i =>
            {
                float val1 = ptr1[i];
                float val2 = ptr2[i];

                float sum = (val1 * w1) + (val2 * w2);

                if (sum > 255) sum = 255;
                if (sum < 0) sum = 0;

                ptrRes[i] = (byte)sum;
            });

            bmp1.UnlockBits(data1);
            bmp2.UnlockBits(data2);
            res.UnlockBits(dataRes);

            return res;
        }
    }
}