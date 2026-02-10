using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace odev3.b
{
    public partial class Form1 : Form
    {
        Bitmap img1, img2;

        public Form1()
        {
            InitializeComponent();

            this.btnResim1.Click += BtnResim1_Click;
            this.btnResim2.Click += BtnResim2_Click;
            this.btnAuto.Click += BtnAuto_Click; 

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
                if (img1.Width > 500) img1 = new Bitmap(img1, new Size(400, (int)(400.0 / img1.Width * img1.Height)));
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

        private void BtnAuto_Click(object sender, EventArgs e)
        {
            if (img1 == null || img2 == null)
            {
                MessageBox.Show("Lütfen önce iki resmi de yükleyin.");
                return;
            }

            double avg1 = GetAverageBrightness(img1);
            double avg2 = GetAverageBrightness(img2);

            double targetContribution = 128.0;

            double ratio1 = targetContribution / avg1;
            double ratio2 = targetContribution / avg2;

            int val1 = (int)(ratio1 * 100);
            int val2 = (int)(ratio2 * 100);

            if (val1 > 300) val1 = 300;
            if (val2 > 300) val2 = 300;
            if (val1 < 0) val1 = 0;
            if (val2 < 0) val2 = 0;

            trackBar1.Value = val1;
            trackBar2.Value = val2;

            lblOran1.Text = "%" + val1;
            lblOran2.Text = "%" + val2;

            MessageBox.Show($"Analiz Tamamlandı!\n\n1. Resim Ortalaması: {avg1:F1} -> Çarpan: {ratio1:F2}x\n2. Resim Ortalaması: {avg2:F1} -> Çarpan: {ratio2:F2}x\n\nSürgüler otomatik ayarlandı.");

            UpdateResult();
        }

        private void UpdateResult()
        {
            if (img1 == null || img2 == null) return;

            float ratio1 = trackBar1.Value / 100.0f;
            float ratio2 = trackBar2.Value / 100.0f;

            Bitmap result = BlendImages(img1, img2, ratio1, ratio2);
            picSonuc.Image = result;
        }
        private unsafe double GetAverageBrightness(Bitmap bmp)
        {
            BitmapData data = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            int bytes = bmp.Width * bmp.Height * 3;
            byte* ptr = (byte*)data.Scan0;

            long totalBrightness = 0;

            for (int i = 0; i < bytes; i += 3)
            {
                totalBrightness += ptr[i];     
                totalBrightness += ptr[i + 1]; 
                totalBrightness += ptr[i + 2]; 
            }

            bmp.UnlockBits(data);

            return (double)totalBrightness / bytes;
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
                float val1 = ptr1[i] * w1;
                float val2 = ptr2[i] * w2;

                float sum = val1 + val2;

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