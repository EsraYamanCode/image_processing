using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace odev8
{
    public partial class Form1 : Form
    {
        Bitmap originalImage;

        public Form1()
        {
            InitializeComponent();

            this.btnResimSec.Click += BtnResimSec_Click;
            this.btnUygula.Click += BtnUygula_Click;

            this.trackSize.Scroll += (s, e) => {
                if (trackSize.Value % 2 == 0) trackSize.Value += 1;
                lblMatris.Text = $"{trackSize.Value}x{trackSize.Value}";
            };
        }

        private void BtnResimSec_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resimler|*.jpg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                originalImage = new Bitmap(ofd.FileName);
                if (originalImage.Width > 800)
                    originalImage = new Bitmap(originalImage, new Size(800, (int)(800.0 / originalImage.Width * originalImage.Height)));

                picOrijinal.Image = originalImage;
            }
        }

        private void BtnUygula_Click(object sender, EventArgs e)
        {
            if (originalImage == null)
            {
                MessageBox.Show("Lütfen önce bir resim seçin.");
                return;
            }

            int size = trackSize.Value; 

            int[,] kernel = GeneratePyramidKernel(size, out int kernelSum);

            Bitmap blurred = ApplyConvolution(originalImage, kernel, kernelSum);

            picSonuc.Image = blurred;
        }

        private int[,] GeneratePyramidKernel(int size, out int sum)
        {
            int[,] k = new int[size, size];
            sum = 0;
            int center = size / 2; 

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int distX = Math.Abs(x - center);
                    int distY = Math.Abs(y - center);
                    int dist = Math.Max(distX, distY);

                   int value = 1 + (center - dist) * 2;

                    k[x, y] = value;
                    sum += value;
                }
            }
            return k;
        }

        private unsafe Bitmap ApplyConvolution(Bitmap src, int[,] kernel, int kernelSum)
        {
            int w = src.Width;
            int h = src.Height;
            int kSize = kernel.GetLength(0);
            int kOffset = kSize / 2;

            Bitmap dst = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            BitmapData srcData = src.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = dst.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            byte* ptrSrc = (byte*)srcData.Scan0;
            byte* ptrDst = (byte*)dstData.Scan0;
            int stride = srcData.Stride;

            Parallel.For(kOffset, h - kOffset, y =>
            {
                for (int x = kOffset; x < w - kOffset; x++)
                {
                    long rSum = 0, gSum = 0, bSum = 0;

                    for (int ky = 0; ky < kSize; ky++)
                    {
                        for (int kx = 0; kx < kSize; kx++)
                        {
                            int px = x + kx - kOffset;
                            int py = y + ky - kOffset;

                            byte* pixel = ptrSrc + (py * stride) + (px * 3);
                            int weight = kernel[kx, ky];

                            bSum += pixel[0] * weight;
                            gSum += pixel[1] * weight;
                            rSum += pixel[2] * weight;
                        }
                    }

                    byte* outPixel = ptrDst + (y * stride) + (x * 3);
                    outPixel[0] = (byte)(bSum / kernelSum);
                    outPixel[1] = (byte)(gSum / kernelSum);
                    outPixel[2] = (byte)(rSum / kernelSum);
                }
            });

            src.UnlockBits(srcData);
            dst.UnlockBits(dstData);
            return dst;
        }
    }
}