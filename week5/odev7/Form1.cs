using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace odev7
{
    public partial class Form1 : Form
    {
        private Bitmap girisResmi;
        private PictureBox pbOrijinal, pbSonuc;
        private NumericUpDown nupSablon;

        public Form1()
        {
            InitializeComponent();
            ArayuzHazirla();
        }

        private void ArayuzHazirla()
        {
            this.Text = "Ödev 7 - En Fazla Tekrar Eden Renk (Mod) Filtresi";
            this.Size = new Size(1100, 700);

            pbOrijinal = new PictureBox { Location = new Point(20, 100), Size = new Size(500, 500), SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.FixedSingle };
            pbSonuc = new PictureBox { Location = new Point(550, 100), Size = new Size(500, 500), SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.FixedSingle };

            Label lblSablon = new Label { Text = "Şablon Boyutu:", Location = new Point(20, 35), AutoSize = true };
            nupSablon = new NumericUpDown { Location = new Point(120, 33), Width = 60, Minimum = 3, Maximum = 15, Increment = 2, Value = 3 };

            Button btnYukle = new Button { Text = "Resim Seç", Location = new Point(200, 30), Width = 100, Height = 30 };
            btnYukle.Click += (s, e) => {
                OpenFileDialog ofd = new OpenFileDialog();
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    girisResmi = new Bitmap(ofd.FileName);
                    pbOrijinal.Image = girisResmi;
                }
            };

            Button btnUygula = new Button { Text = "Filtre Uygula", Location = new Point(310, 30), Width = 100, Height = 30, BackColor = Color.LightBlue };
            btnUygula.Click += (s, e) => {
                if (girisResmi != null) pbSonuc.Image = EnFazlaTekrarEdenRenkFiltresi(girisResmi, (int)nupSablon.Value);
            };

            this.Controls.AddRange(new Control[] { pbOrijinal, pbSonuc, lblSablon, nupSablon, btnYukle, btnUygula });
        }

        private Bitmap EnFazlaTekrarEdenRenkFiltresi(Bitmap kaynak, int sablonBoyutu)
        {
            Bitmap cikis = new Bitmap(kaynak.Width, kaynak.Height);
            int offset = sablonBoyutu / 2;

            for (int x = offset; x < kaynak.Width - offset; x++)
            {
                for (int y = offset; y < kaynak.Height - offset; y++)
                {
                    List<int> griListe = new List<int>();
                    List<Color> renkListe = new List<Color>();

                    for (int i = -offset; i <= offset; i++)
                    {
                        for (int j = -offset; j <= offset; j++)
                        {
                            Color renk = kaynak.GetPixel(x + i, y + j);
                            renkListe.Add(renk);
                            int gri = (int)(renk.R * 0.299 + renk.G * 0.587 + renk.B * 0.114);
                            griListe.Add(gri);
                        }
                    }

                    
                    var gruplar = griListe.GroupBy(v => v);
                    int enYuksekFrekans = gruplar.Max(g => g.Count());
                    int modGri = gruplar.First(g => g.Count() == enYuksekFrekans).Key;

                    
                    Color sonucRenk = renkListe.First(c => (int)(c.R * 0.299 + c.G * 0.587 + c.B * 0.114) == modGri);

                    cikis.SetPixel(x, y, sonucRenk);
                }
            }
            return cikis;
        }
    }
}