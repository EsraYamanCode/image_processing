using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace odev6
{
    public partial class Form1 : Form
    {
        private Bitmap originalBmp; 
        private Bitmap processedBmp; 
        private bool isDrawing = false;
        private PictureBox pb;

        
        private ComboBox cbSize, cbIntensity, cbEdge, cbAlgorithm;
        private RadioButton rbCircle, rbSquare;

        public Form1()
        {
            InitializeComponent();
            SetupInterface();
        }

        private void SetupInterface()
        {
            this.Text = "Ödev 6 - Gelişmiş Bulanıklaştırma Fırçası";
            this.Size = new Size(1200, 850);

            
            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.FromArgb(230, 230, 230) };

            Button btnLoad = new Button { Text = "Resim Yükle", Location = new Point(10, 10), Size = new Size(100, 30) };
            btnLoad.Click += (s, e) => {
                OpenFileDialog ofd = new OpenFileDialog { Filter = "Resimler|*.jpg;*.png;*.bmp" };
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    originalBmp = new Bitmap(ofd.FileName);
                    processedBmp = new Bitmap(originalBmp);
                    pb.Image = processedBmp;
                }
            };

            
            Label lblSize = new Label { Text = "Boyut (Size):", Location = new Point(120, 15), AutoSize = true };
            cbSize = new ComboBox { Location = new Point(190, 12), Width = 50, DropDownStyle = ComboBoxStyle.DropDownList };
            cbSize.Items.AddRange(new object[] { 20, 40, 60, 80, 100 });
            cbSize.SelectedIndex = 2;

            
            Label lblShape = new Label { Text = "Şekil:", Location = new Point(260, 15), AutoSize = true };
            rbCircle = new RadioButton { Text = "Daire", Location = new Point(300, 12), Checked = true, Width = 60 };
            rbSquare = new RadioButton { Text = "Kare", Location = new Point(360, 12), Width = 60 };

            
            Label lblEdge = new Label { Text = "Kenar (Edge):", Location = new Point(430, 15), AutoSize = true };
            cbEdge = new ComboBox { Location = new Point(510, 12), Width = 50, DropDownStyle = ComboBoxStyle.DropDownList };
            cbEdge.Items.AddRange(new object[] { 0, 25, 50, 75, 100 });
            cbEdge.SelectedIndex = 4; 

            
            Label lblInt = new Label { Text = "Yoğunluk (Intensity):", Location = new Point(580, 15), AutoSize = true };
            cbIntensity = new ComboBox { Location = new Point(690, 12), Width = 50, DropDownStyle = ComboBoxStyle.DropDownList };
            cbIntensity.Items.AddRange(new object[] { 3, 5, 7, 9, 11, 15 });
            cbIntensity.SelectedIndex = 1; 

            
            Label lblAlgo = new Label { Text = "Algoritma:", Location = new Point(760, 15), AutoSize = true };
            cbAlgorithm = new ComboBox { Location = new Point(825, 12), Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
            cbAlgorithm.Items.AddRange(new string[] { "Mean", "Median", "Gaussian" });
            cbAlgorithm.SelectedIndex = 0;

            pnlHeader.Controls.AddRange(new Control[] { btnLoad, lblSize, cbSize, lblShape, rbCircle, rbSquare, lblEdge, cbEdge, lblInt, cbIntensity, lblAlgo, cbAlgorithm });

            
            pb = new PictureBox { Location = new Point(0, 0), SizeMode = PictureBoxSizeMode.AutoSize };
            pb.MouseDown += (s, e) => isDrawing = true;
            pb.MouseUp += (s, e) => isDrawing = false;
            pb.MouseMove += Pb_MouseMove;

            Panel pnlMain = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
            pnlMain.Controls.Add(pb);

            this.Controls.Add(pnlMain);
            this.Controls.Add(pnlHeader);
        }

        private void Pb_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDrawing && processedBmp != null)
            {
                ApplyBlurBrush(e.Location);
                pb.Refresh();
            }
        }

        private void ApplyBlurBrush(Point mPos)
        {
            int bSize = Convert.ToInt32(cbSize.SelectedItem);
            int kSize = Convert.ToInt32(cbIntensity.SelectedItem);
            int edgeFactor = Convert.ToInt32(cbEdge.SelectedItem);
            int radius = bSize / 2;
            int offset = kSize / 2;

            
            int xStart = Math.Max(offset, mPos.X - radius);
            int yStart = Math.Max(offset, mPos.Y - radius);
            int xEnd = Math.Min(processedBmp.Width - offset, mPos.X + radius);
            int yEnd = Math.Min(processedBmp.Height - offset, mPos.Y + radius);

            for (int x = xStart; x < xEnd; x++)
            {
                for (int y = yStart; y < yEnd; y++)
                {
                    double dist = Math.Sqrt(Math.Pow(x - mPos.X, 2) + Math.Pow(y - mPos.Y, 2));
                    bool inRange = rbCircle.Checked ? (dist <= radius) : true;

                    if (inRange)
                    {
                        
                        double strength = 1.0;
                        if (edgeFactor > 0 && rbCircle.Checked)
                        {
                            double boundary = radius * (1 - (double)edgeFactor / 100.0);
                            if (dist > boundary)
                                strength = 1.0 - ((dist - boundary) / (radius - boundary));
                        }

                        
                        Color result;
                        if (cbAlgorithm.SelectedIndex == 0) result = CalcMean(x, y, kSize);
                        else if (cbAlgorithm.SelectedIndex == 1) result = CalcMedian(x, y, kSize);
                        else result = CalcMean(x, y, kSize); 

                        
                        if (strength < 1.0)
                        {
                            Color old = processedBmp.GetPixel(x, y);
                            int r = (int)(result.R * strength + old.R * (1 - strength));
                            int g = (int)(result.G * strength + old.G * (1 - strength));
                            int b = (int)(result.B * strength + old.B * (1 - strength));
                            processedBmp.SetPixel(x, y, Color.FromArgb(r, g, b));
                        }
                        else
                        {
                            processedBmp.SetPixel(x, y, result);
                        }
                    }
                }
            }
        }

        private Color CalcMean(int x, int y, int k)
        {
            int r = 0, g = 0, b = 0, off = k / 2;
            for (int i = -off; i <= off; i++)
                for (int j = -off; j <= off; j++)
                {
                    Color c = originalBmp.GetPixel(x + i, y + j);
                    r += c.R; g += c.G; b += c.B;
                }
            return Color.FromArgb(r / (k * k), g / (k * k), b / (k * k));
        }

        private Color CalcMedian(int x, int y, int k)
        {
            List<int> rL = new List<int>(), gL = new List<int>(), bL = new List<int>();
            int off = k / 2;
            for (int i = -off; i <= off; i++)
                for (int j = -off; j <= off; j++)
                {
                    Color c = originalBmp.GetPixel(x + i, y + j);
                    rL.Add(c.R); gL.Add(c.G); bL.Add(c.B);
                }
            rL.Sort(); gL.Sort(); bL.Sort();
            return Color.FromArgb(rL[rL.Count / 2], gL[gL.Count / 2], bL[bL.Count / 2]);
        }
    }
}