using System;
using System.Drawing;
using System.Windows.Forms;

namespace odev3
{
    public partial class Form1 : Form
    {
        private Bitmap originalBmp;
        private Point p1, p2;
        private bool isFirstClick = true;
        private PictureBox pb;

        public Form1()
        {
            InitializeComponent();
            InitializeMyUI();
        }

        private void InitializeMyUI()
        {
            this.Text = "Görüntü İşleme - Ödev 3 (Reklam Gizleme)";
            this.Size = new Size(1000, 750);

            Button btnLoad = new Button { Text = "Resim Yükle", Location = new Point(20, 20), Size = new Size(120, 40) };
            btnLoad.Click += BtnLoad_Click;

            Panel pnl = new Panel { Location = new Point(20, 80), Size = new Size(940, 600), AutoScroll = true, BorderStyle = BorderStyle.Fixed3D };

            pb = new PictureBox { Location = new Point(0, 0), SizeMode = PictureBoxSizeMode.AutoSize, Cursor = Cursors.Cross };
            pb.MouseClick += Pb_MouseClick;

            pnl.Controls.Add(pb);
            this.Controls.Add(btnLoad);
            this.Controls.Add(pnl);
        }

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "Resim Dosyaları|*.jpg;*.png;*.bmp" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                originalBmp = new Bitmap(ofd.FileName);
                pb.Image = (Bitmap)originalBmp.Clone();
                isFirstClick = true;
                MessageBox.Show("Reklamın sol üst ve sağ alt köşesine sırayla tıklayın.");
            }
        }

        private void Pb_MouseClick(object sender, MouseEventArgs e)
        {
            if (pb.Image == null) return;

            if (isFirstClick)
            {
                p1 = e.Location;
                isFirstClick = false;
                using (Graphics g = pb.CreateGraphics())
                {
                    g.DrawRectangle(Pens.Red, e.X - 2, e.Y - 2, 4, 4);
                }
            }
            else
            {
                p2 = e.Location;
                ApplyRegionalBlur();
                isFirstClick = true;
            }
        }

        private void ApplyRegionalBlur()
        {
            Bitmap currentBmp = (Bitmap)pb.Image;

            int startX = Math.Min(p1.X, p2.X);
            int startY = Math.Min(p1.Y, p2.Y);
            int width = Math.Abs(p1.X - p2.X);
            int height = Math.Abs(p1.Y - p2.Y);

            if (startX + width > currentBmp.Width) width = currentBmp.Width - startX;
            if (startY + height > currentBmp.Height) height = currentBmp.Height - startY;

            int kSize = 15;
            int offset = kSize / 2;

            for (int x = startX; x < startX + width; x++)
            {
                for (int y = startY; y < startY + height; y++)
                {
                    if (x < offset || x >= currentBmp.Width - offset || y < offset || y >= currentBmp.Height - offset) continue;

                    int totalR = 0, totalG = 0, totalB = 0;

                    for (int i = -offset; i <= offset; i++)
                    {
                        for (int j = -offset; j <= offset; j++)
                        {
                            Color c = currentBmp.GetPixel(x + i, y + j);
                            totalR += c.R;
                            totalG += c.G;
                            totalB += c.B;
                        }
                    }

                    int div = kSize * kSize;
                    currentBmp.SetPixel(x, y, Color.FromArgb(totalR / div, totalG / div, totalB / div));
                }
            }
            pb.Image = currentBmp;
            pb.Refresh();
        }
    }
}