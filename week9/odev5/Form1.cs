using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace odev5
{
    public partial class Form1 : Form
    {
        Bitmap bgImage, objectImage;

        public Form1()
        {
            InitializeComponent();

            this.btnArkaPlan.Click += BtnArkaPlan_Click;
            this.btnNesne.Click += BtnNesne_Click;
            this.btnTespit.Click += BtnTespit_Click;
        }

        private void BtnArkaPlan_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resimler|*.jpg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                bgImage = new Bitmap(ofd.FileName);
                if (bgImage.Width > 400) bgImage = new Bitmap(bgImage, new Size(400, 300));
                picArkaPlan.Image = bgImage;
            }
        }

        private void BtnNesne_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            //
            ofd.Filter = "Resimler|*.jpg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                Bitmap temp = new Bitmap(ofd.FileName);
                Size targetSize = (bgImage != null) ? bgImage.Size : new Size(400, 300);
                objectImage = new Bitmap(temp, targetSize);
                picNesne.Image = objectImage;
            }
        }

        private void BtnTespit_Click(object sender, EventArgs e)
        {
            if (bgImage == null || objectImage == null)
            {
                MessageBox.Show("Lütfen önce resimleri yükleyin.");
                return;
            }

            Bitmap mask = GetDifferenceMask(bgImage, objectImage);

            Point center = FindCenterOfMass(mask);

            using (Graphics g = Graphics.FromImage(mask))
            {
                int screenCenterX = mask.Width / 2;
                int screenCenterY = mask.Height / 2;

                Pen bluePen = new Pen(Color.Blue, 1);
                g.DrawLine(bluePen, screenCenterX, 0, screenCenterX, mask.Height);
                g.DrawLine(bluePen, 0, screenCenterY, mask.Width, screenCenterY);

                if (center != Point.Empty) 
                {
                    Pen redPen = new Pen(Color.Red, 3);
                    g.DrawLine(redPen, center.X - 10, center.Y, center.X + 10, center.Y);
                    g.DrawLine(redPen, center.X, center.Y - 10, center.X, center.Y + 10);

                    int diffX = center.X - screenCenterX;
                    int diffY = center.Y - screenCenterY;

                    lblKoordinat.Text = $"Nesne Merkezi: ({center.X}, {center.Y})";

                    string komut = "Motor: ";
                    if (Math.Abs(diffX) < 10 && Math.Abs(diffY) < 10)
                    {
                        komut += "HEDEF KİLİTLENDİ! (Ateş)";
                        lblKomut.ForeColor = Color.Green;
                    }
                    else
                    {
                        if (diffX > 10) komut += "SAĞA Dön ";
                        else if (diffX < -10) komut += "SOLA Dön ";

                        if (diffY > 10) komut += "AŞAĞI Bak";
                        else if (diffY < -10) komut += "YUKARI Bak";

                        lblKomut.ForeColor = Color.Red;
                    }
                    lblKomut.Text = komut;
                }
                else
                {
                    lblKomut.Text = "Nesne Bulunamadı.";
                }
            }

            picSonuc.Image = mask;
        }

        private unsafe Point FindCenterOfMass(Bitmap bmp)
        {
            BitmapData data = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            int bytes = bmp.Width * bmp.Height * 3;
            byte* ptr = (byte*)data.Scan0;

            long totalX = 0;
            long totalY = 0;
            long totalPixels = 0;

            int width = bmp.Width;
            int height = bmp.Height;

            for (int y = 0; y < height; y++)
            {
                byte* currentLine = ptr + (y * data.Stride);
                for (int x = 0; x < width; x++)
                {
                    int idx = x * 3;
                    if (currentLine[idx] > 128)
                    {
                        totalX += x;
                        totalY += y;
                        totalPixels++;
                    }
                }
            }

            bmp.UnlockBits(data);

            if (totalPixels == 0) return Point.Empty;

            int centerX = (int)(totalX / totalPixels);
            int centerY = (int)(totalY / totalPixels);

            return new Point(centerX, centerY);
        }

        private unsafe Bitmap GetDifferenceMask(Bitmap bg, Bitmap obj)
        {
            Bitmap res = new Bitmap(bg.Width, bg.Height, PixelFormat.Format24bppRgb);
            BitmapData dBg = bg.LockBits(new Rectangle(0, 0, bg.Width, bg.Height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dObj = obj.LockBits(new Rectangle(0, 0, bg.Width, bg.Height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dRes = res.LockBits(new Rectangle(0, 0, bg.Width, bg.Height), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            byte* pBg = (byte*)dBg.Scan0;
            byte* pObj = (byte*)dObj.Scan0;
            byte* pRes = (byte*)dRes.Scan0;

            int total = bg.Width * bg.Height;

            Parallel.For(0, total, i =>
            {
                int idx = i * 3;
                int grayBg = (pBg[idx] + pBg[idx + 1] + pBg[idx + 2]) / 3;
                int grayObj = (pObj[idx] + pObj[idx + 1] + pObj[idx + 2]) / 3;

                int diff = Math.Abs(grayObj - grayBg);
                byte val = (diff > 30) ? (byte)255 : (byte)0;

                pRes[idx] = val; pRes[idx + 1] = val; pRes[idx + 2] = val;
            });

            bg.UnlockBits(dBg);
            obj.UnlockBits(dObj);
            res.UnlockBits(dRes);
            return res;
        }
    }
}