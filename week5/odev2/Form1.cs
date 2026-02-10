using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace odev2
{
    public partial class Form1 : Form
    {
        private PictureBox pbOriginal, pbProcessed;
        private ComboBox cbFilter;
        private NumericUpDown nupSize;
        private Button btnLoad, btnApply;

        public Form1()
        {
            InitializeComponent();
            SetupInterface();
        }

        private void SetupInterface()
        {
            this.Text = "Ödev 2 - Konservatif Yumuşatma";
            this.Size = new Size(1100, 700);

            pbOriginal = new PictureBox { Location = new Point(20, 100), Size = new Size(500, 500), SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.FixedSingle };
            pbProcessed = new PictureBox { Location = new Point(550, 100), Size = new Size(500, 500), SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.FixedSingle };

            cbFilter = new ComboBox { Location = new Point(20, 30), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cbFilter.Items.AddRange(new string[] { "Konservatif Yumuşatma", "Mean (Ortalama)", "Median (Orta Değer)" });
            cbFilter.SelectedIndex = 0;

            nupSize = new NumericUpDown { Location = new Point(230, 31), Width = 60, Minimum = 3, Maximum = 15, Increment = 2, Value = 3 };

            btnLoad = new Button { Text = "Resim Seç", Location = new Point(310, 28), Width = 100, Height = 30 };
            btnLoad.Click += (s, e) => {
                OpenFileDialog ofd = new OpenFileDialog();
                if (ofd.ShowDialog() == DialogResult.OK) pbOriginal.Image = new Bitmap(ofd.FileName);
            };

            btnApply = new Button { Text = "Uygula", Location = new Point(420, 28), Width = 100, Height = 30, BackColor = Color.LightGreen };
            btnApply.Click += ExecuteFilter;

            this.Controls.AddRange(new Control[] { pbOriginal, pbProcessed, cbFilter, nupSize, btnLoad, btnApply });
        }

        private void ExecuteFilter(object sender, EventArgs e)
        {
            if (pbOriginal.Image == null) return;
            Bitmap source = new Bitmap(pbOriginal.Image);
            int k = (int)nupSize.Value;

            if (cbFilter.SelectedIndex == 0) pbProcessed.Image = ConservativeBlur(source, k);
            else if (cbFilter.SelectedIndex == 1) pbProcessed.Image = MeanBlur(source, k);
            else pbProcessed.Image = MedianBlur(source, k);
        }

        private Bitmap ConservativeBlur(Bitmap source, int k)
        {
            Bitmap result = new Bitmap(source.Width, source.Height);
            int offset = k / 2;

            for (int x = offset; x < source.Width - offset; x++)
            {
                for (int y = offset; y < source.Height - offset; y++)
                {
                    List<int> RValues = new List<int>(), GValues = new List<int>(), BValues = new List<int>();
                    Color center = source.GetPixel(x, y);

                    for (int i = -offset; i <= offset; i++)
                    {
                        for (int j = -offset; j <= offset; j++)
                        {
                            if (i == 0 && j == 0) continue; 
                            Color p = source.GetPixel(x + i, y + j);
                            RValues.Add(p.R); GValues.Add(p.G); BValues.Add(p.B);
                        }
                    }

                    int newR = Math.Max(RValues.Min(), Math.Min(center.R, RValues.Max()));
                    int newG = Math.Max(GValues.Min(), Math.Min(center.G, GValues.Max()));
                    int newB = Math.Max(BValues.Min(), Math.Min(center.B, BValues.Max()));

                    result.SetPixel(x, y, Color.FromArgb(newR, newG, newB));
                }
            }
            return result;
        }

        private Bitmap MeanBlur(Bitmap src, int k)
        {
            Bitmap res = new Bitmap(src.Width, src.Height);
            int off = k / 2;
            for (int x = off; x < src.Width - off; x++)
                for (int y = off; y < src.Height - off; y++)
                {
                    int r = 0, g = 0, b = 0;
                    for (int i = -off; i <= off; i++)
                        for (int j = -off; j <= off; j++)
                        {
                            Color c = src.GetPixel(x + i, y + j);
                            r += c.R; g += c.G; b += c.B;
                        }
                    res.SetPixel(x, y, Color.FromArgb(r / (k * k), g / (k * k), b / (k * k)));
                }
            return res;
        }

        private Bitmap MedianBlur(Bitmap src, int k)
        {
            Bitmap res = new Bitmap(src.Width, src.Height);
            int off = k / 2;
            for (int x = off; x < src.Width - off; x++)
                for (int y = off; y < src.Height - off; y++)
                {
                    List<int> rL = new List<int>(), gL = new List<int>(), bL = new List<int>();
                    for (int i = -off; i <= off; i++)
                        for (int j = -off; j <= off; j++)
                        {
                            Color c = src.GetPixel(x + i, y + j);
                            rL.Add(c.R); gL.Add(c.G); bL.Add(c.B);
                        }
                    rL.Sort(); gL.Sort(); bL.Sort();
                    res.SetPixel(x, y, Color.FromArgb(rL[rL.Count / 2], gL[gL.Count / 2], bL[bL.Count / 2]));
                }
            return res;
        }
    }
}