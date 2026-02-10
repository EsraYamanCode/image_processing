using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace week_5
{
    public partial class Form1 : Form
    {
        private PictureBox pbOriginal;
        private PictureBox pbProcessed;
        private ComboBox cbAlgorithm;
        private NumericUpDown nupKernel;
        private Button btnLoad;
        private Button btnProcess;

        public Form1()
        {
            InitializeComponent();
            InitializeCustomUI();
        }

        private void InitializeCustomUI()
        {
            this.Text = "Görüntü İşleme Ödevi - Filtreler";
            this.Size = new Size(1000, 600);

   
            pbOriginal = new PictureBox { Location = new Point(20, 80), Size = new Size(450, 400), SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.FixedSingle };

            
            pbProcessed = new PictureBox { Location = new Point(500, 80), Size = new Size(450, 400), SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.FixedSingle };

            
            cbAlgorithm = new ComboBox { Location = new Point(20, 20), Width = 150 };
            cbAlgorithm.Items.AddRange(new string[] { "Mean Filter", "Median Filter", "Gaussian Filter" });
            cbAlgorithm.SelectedIndex = 0;

            
            nupKernel = new NumericUpDown { Location = new Point(180, 20), Width = 50, Minimum = 3, Maximum = 9, Increment = 2, Value = 3 };

            
            btnLoad = new Button { Text = "Resim Seç", Location = new Point(250, 18), Width = 100 };
            btnLoad.Click += (s, e) => {
                OpenFileDialog ofd = new OpenFileDialog();
                if (ofd.ShowDialog() == DialogResult.OK) pbOriginal.Image = new Bitmap(ofd.FileName);
            };

            
            btnProcess = new Button { Text = "Filtre Uygula", Location = new Point(360, 18), Width = 100, BackColor = Color.LightGreen };
            btnProcess.Click += BtnProcess_Click;

            
            this.Controls.Add(pbOriginal);
            this.Controls.Add(pbProcessed);
            this.Controls.Add(cbAlgorithm);
            this.Controls.Add(nupKernel);
            this.Controls.Add(btnLoad);
            this.Controls.Add(btnProcess);
        }

        private void BtnProcess_Click(object sender, EventArgs e)
        {
            if (pbOriginal.Image == null) return;

            Bitmap source = new Bitmap(pbOriginal.Image);
            int kernelSize = (int)nupKernel.Value;
            Bitmap result = null;

            if (cbAlgorithm.Text == "Mean Filter")
                result = ApplyMeanFilter(source, kernelSize);
            else if (cbAlgorithm.Text == "Median Filter")
                result = ApplyMedianFilter(source, kernelSize);
            else if (cbAlgorithm.Text == "Gaussian Filter")
                result = ApplyGaussFilter(source, kernelSize);

            pbProcessed.Image = result;
        }

        

        private Bitmap ApplyMeanFilter(Bitmap source, int k)
        {
            Bitmap result = new Bitmap(source.Width, source.Height);
            int offset = k / 2;
            for (int y = offset; y < source.Height - offset; y++)
            {
                for (int x = offset; x < source.Width - offset; x++)
                {
                    int r = 0, g = 0, b = 0;
                    for (int ky = -offset; ky <= offset; ky++)
                    {
                        for (int kx = -offset; kx <= offset; kx++)
                        {
                            Color p = source.GetPixel(x + kx, y + ky);
                            r += p.R; g += p.G; b += p.B;
                        }
                    }
                    result.SetPixel(x, y, Color.FromArgb(r / (k * k), g / (k * k), b / (k * k)));
                }
            }
            return result;
        }

        private Bitmap ApplyMedianFilter(Bitmap source, int k)
        {
            Bitmap result = new Bitmap(source.Width, source.Height);
            int offset = k / 2;
            for (int y = offset; y < source.Height - offset; y++)
            {
                for (int x = offset; x < source.Width - offset; x++)
                {
                    List<int> rL = new List<int>(), gL = new List<int>(), bL = new List<int>();
                    for (int ky = -offset; ky <= offset; ky++)
                    {
                        for (int kx = -offset; kx <= offset; kx++)
                        {
                            Color p = source.GetPixel(x + kx, y + ky);
                            rL.Add(p.R); gL.Add(p.G); bL.Add(p.B);
                        }
                    }
                    rL.Sort(); gL.Sort(); bL.Sort();
                    result.SetPixel(x, y, Color.FromArgb(rL[rL.Count / 2], gL[gL.Count / 2], bL[bL.Count / 2]));
                }
            }
            return result;
        }

        private Bitmap ApplyGaussFilter(Bitmap source, int k)
        {
            
            Bitmap result = new Bitmap(source.Width, source.Height);
            using (Graphics g = Graphics.FromImage(result))
            {
                return ApplyMeanFilter(source, k);
            }
        }
    }
}