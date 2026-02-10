using System;
using System.Drawing;
using System.Drawing.Drawing2D; 
using System.Windows.Forms;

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
        }

        private void BtnResimSec_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resimler|*.jpg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                originalImage = new Bitmap(ofd.FileName);
                pictureBox1.Image = originalImage;
            }
        }

        private void BtnUygula_Click(object sender, EventArgs e)
        {
            if (originalImage == null)
            {
                MessageBox.Show("Lütfen önce bir resim yükleyin.");
                return;
            }

            Bitmap resultImage = (Bitmap)originalImage.Clone();
            string text = txtWatermark.Text;
            int opacity = trackOpacity.Value; 

            using (Graphics g = Graphics.FromImage(resultImage))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

                g.TranslateTransform(resultImage.Width / 2, resultImage.Height / 2);
                g.RotateTransform(-45);

                int fontSize = resultImage.Width / 10;
                Font font = new Font("Arial", fontSize, FontStyle.Bold);

                SizeF textSize = g.MeasureString(text, font);
                Color color = Color.FromArgb(opacity, Color.White); 
                SolidBrush brush = new SolidBrush(color);

                SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(opacity, Color.Black));
                g.DrawString(text, font, shadowBrush, -(textSize.Width / 2) + 2, -(textSize.Height / 2) + 2);

                g.DrawString(text, font, brush, -(textSize.Width / 2), -(textSize.Height / 2));
            }

            pictureBox1.Image = resultImage;
        }
    }
}