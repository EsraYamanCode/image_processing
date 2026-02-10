using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace odev5
{
    public partial class Form1 : Form
    {
        private List<Point> points = new List<Point>();
        private Bitmap originalImage;
        private PictureBox pb;

        public Form1()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Ödev 5 - Nesne Odaklama (Bina Dışını Bulanıklaştır)";
            this.Size = new Size(1100, 800);

            
            Button btnLoad = new Button { Text = "Resim Yükle", Location = new Point(20, 20), Width = 120, Height = 40 };
            btnLoad.Click += (s, e) => {
                OpenFileDialog ofd = new OpenFileDialog { Filter = "Resimler|*.jpg;*.png;*.bmp" };
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    originalImage = new Bitmap(ofd.FileName);
                    pb.Image = (Bitmap)originalImage.Clone();
                    points.Clear();
                    MessageBox.Show("Binanın etrafına sol tıklayarak noktalar belirleyin. Bitince 'Filtreyi Uygula' butonuna basın.");
                }
            };

            
            Button btnApply = new Button { Text = "Filtreyi Uygula", Location = new Point(150, 20), Width = 120, Height = 40, BackColor = Color.LightGreen };
            btnApply.Click += (s, e) => ApplyFocusEffect();

            
            pb = new PictureBox { SizeMode = PictureBoxSizeMode.AutoSize, Location = new Point(0, 0), Cursor = Cursors.Cross };
            pb.MouseDown += (s, e) => {
                if (originalImage == null) return;
                if (e.Button == MouseButtons.Left)
                {
                    points.Add(e.Location);
                    using (Graphics g = pb.CreateGraphics()) g.FillEllipse(Brushes.Red, e.X - 3, e.Y - 3, 6, 6);
                }
            };

            
            Panel panel = new Panel { Location = new Point(20, 80), Size = new Size(1040, 660), AutoScroll = true, BorderStyle = BorderStyle.Fixed3D };
            panel.Controls.Add(pb);

            this.Controls.AddRange(new Control[] { btnLoad, btnApply, panel });
        }

        private void ApplyFocusEffect()
        {
            if (originalImage == null || points.Count < 3)
            {
                MessageBox.Show("Lütfen önce bir resim yükleyin ve en az 3 nokta ile bir alan belirleyin.");
                return;
            }

            Bitmap resultBmp = new Bitmap(originalImage.Width, originalImage.Height);

            
            GraphicsPath path = new GraphicsPath();
            path.AddPolygon(points.ToArray());
            Region region = new Region(path);

            
            int kSize = 15; 
            int offset = kSize / 2;

            for (int x = 0; x < originalImage.Width; x++)
            {
                for (int y = 0; y < originalImage.Height; y++)
                {
                    
                    if (region.IsVisible(x, y))
                    {
                        resultBmp.SetPixel(x, y, originalImage.GetPixel(x, y));
                    }
                    else
                    {
                        
                        if (x < offset || x >= originalImage.Width - offset || y < offset || y >= originalImage.Height - offset)
                        {
                            resultBmp.SetPixel(x, y, originalImage.GetPixel(x, y));
                            continue;
                        }

                        int tR = 0, tG = 0, tB = 0;
                        for (int i = -offset; i <= offset; i++)
                        {
                            for (int j = -offset; j <= offset; j++)
                            {
                                Color c = originalImage.GetPixel(x + i, y + j);
                                tR += c.R; tG += c.G; tB += c.B;
                            }
                        }
                        int div = kSize * kSize;
                        resultBmp.SetPixel(x, y, Color.FromArgb(tR / div, tG / div, tB / div));
                    }
                }
            }
            pb.Image = resultBmp;
            points.Clear();
            pb.Refresh();
        }
    }
}