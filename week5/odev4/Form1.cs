using System;
using System.Drawing;
using System.Windows.Forms;

namespace odev4
{
    public partial class Form1 : Form
    {
        private PictureBox pbOriginal, pbProcessed;
        private TrackBar tbSigma;
        private Label lblSigma;
        private Button btnLoad;

        public Form1()
        {
            InitializeComponent();
            SetupLayout();
        }

        private void SetupLayout()
        {
            this.Text = "Ödev 4 - Gauss Standart Sapma Analizi";
            this.Size = new Size(1100, 750);

            
            pbOriginal = new PictureBox { Location = new Point(20, 100), Size = new Size(500, 500), SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.FixedSingle };
            pbProcessed = new PictureBox { Location = new Point(550, 100), Size = new Size(500, 500), SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.FixedSingle };

            
            tbSigma = new TrackBar { Location = new Point(200, 10), Width = 150, Minimum = 1, Maximum = 10, Value = 1 };
            tbSigma.Scroll += (s, e) => {
                lblSigma.Text = "Sigma: " + tbSigma.Value;
                ApplyGaussianBlur();
            };

            lblSigma = new Label { Text = "Sigma: 1", Location = new Point(200, 60), AutoSize = true };

            btnLoad = new Button { Text = "Resim Seç", Location = new Point(20, 20), Width = 120, Height = 40 };
            btnLoad.Click += (s, e) => {
                OpenFileDialog ofd = new OpenFileDialog();
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    pbOriginal.Image = new Bitmap(ofd.FileName);
                    ApplyGaussianBlur();
                }
            };

            this.Controls.AddRange(new Control[] { pbOriginal, pbProcessed, tbSigma, lblSigma, btnLoad });
        }

        private void ApplyGaussianBlur()
        {
            if (pbOriginal.Image == null) return;

            Bitmap source = new Bitmap(pbOriginal.Image);
            double sigma = tbSigma.Value;

           
            int kernelSize = (int)(sigma * 3);
            if (kernelSize % 2 == 0) kernelSize++;
            if (kernelSize < 3) kernelSize = 3;

            pbProcessed.Image = GaussianBlur(source, sigma, kernelSize);
        }

        private Bitmap GaussianBlur(Bitmap src, double sigma, int size)
        {
            Bitmap result = new Bitmap(src.Width, src.Height);
            double[,] kernel = new double[size, size];
            double sum = 0;
            int radius = size / 2;

          
            for (int y = -radius; y <= radius; y++)
            {
                for (int x = -radius; x <= radius; x++)
                {
                    double val = (1 / (2 * Math.PI * sigma * sigma)) * Math.Exp(-(x * x + y * y) / (2 * sigma * sigma));
                    kernel[y + radius, x + radius] = val;
                    sum += val;
                }
            }

          
            for (int i = 0; i < size; i++)
                for (int j = 0; j < size; j++)
                    kernel[i, j] /= sum;

            
            for (int y = radius; y < src.Height - radius; y++)
            {
                for (int x = radius; x < src.Width - radius; x++)
                {
                    double r = 0, g = 0, b = 0;
                    for (int i = -radius; i <= radius; i++)
                    {
                        for (int j = -radius; j <= radius; j++)
                        {
                            Color c = src.GetPixel(x + j, y + i);
                            r += c.R * kernel[i + radius, j + radius];
                            g += c.G * kernel[i + radius, j + radius];
                            b += c.B * kernel[i + radius, j + radius];
                        }
                    }
                    result.SetPixel(x, y, Color.FromArgb((int)r, (int)g, (int)b));
                }
            }
            return result;
        }
    }
}