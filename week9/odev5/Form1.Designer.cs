namespace odev5
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelMenu = new System.Windows.Forms.Panel();
            this.lblKomut = new System.Windows.Forms.Label();
            this.lblKoordinat = new System.Windows.Forms.Label();
            this.btnTespit = new System.Windows.Forms.Button();
            this.btnNesne = new System.Windows.Forms.Button();
            this.btnArkaPlan = new System.Windows.Forms.Button();
            this.picArkaPlan = new System.Windows.Forms.PictureBox();
            this.picNesne = new System.Windows.Forms.PictureBox();
            this.picSonuc = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panelMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picArkaPlan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picNesne)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSonuc)).BeginInit();
            this.SuspendLayout();

            this.panelMenu.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelMenu.Controls.Add(this.lblKomut);
            this.panelMenu.Controls.Add(this.lblKoordinat);
            this.panelMenu.Controls.Add(this.btnTespit);
            this.panelMenu.Controls.Add(this.btnNesne);
            this.panelMenu.Controls.Add(this.btnArkaPlan);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(1100, 130);
            this.panelMenu.TabIndex = 0;

            this.btnArkaPlan.BackColor = System.Drawing.Color.Gray;
            this.btnArkaPlan.ForeColor = System.Drawing.Color.White;
            this.btnArkaPlan.Location = new System.Drawing.Point(12, 12);
            this.btnArkaPlan.Name = "btnArkaPlan";
            this.btnArkaPlan.Size = new System.Drawing.Size(120, 60);
            this.btnArkaPlan.TabIndex = 0;
            this.btnArkaPlan.Text = "1. Arka Plan\r\n(Boş)";
            this.btnArkaPlan.UseVisualStyleBackColor = false;

            this.btnNesne.BackColor = System.Drawing.Color.SteelBlue;
            this.btnNesne.ForeColor = System.Drawing.Color.White;
            this.btnNesne.Location = new System.Drawing.Point(140, 12);
            this.btnNesne.Name = "btnNesne";
            this.btnNesne.Size = new System.Drawing.Size(120, 60);
            this.btnNesne.TabIndex = 1;
            this.btnNesne.Text = "2. Hedefli Resim";
            this.btnNesne.UseVisualStyleBackColor = false;

            this.btnTespit.BackColor = System.Drawing.Color.Crimson;
            this.btnTespit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnTespit.ForeColor = System.Drawing.Color.White;
            this.btnTespit.Location = new System.Drawing.Point(280, 12);
            this.btnTespit.Name = "btnTespit";
            this.btnTespit.Size = new System.Drawing.Size(150, 60);
            this.btnTespit.TabIndex = 2;
            this.btnTespit.Text = "HEDEFİ KİLİTLE\r\n(Merkezi Bul)";
            this.btnTespit.UseVisualStyleBackColor = false;

            this.lblKoordinat.AutoSize = true;
            this.lblKoordinat.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblKoordinat.Location = new System.Drawing.Point(450, 20);
            this.lblKoordinat.Name = "lblKoordinat";
            this.lblKoordinat.Size = new System.Drawing.Size(175, 23);
            this.lblKoordinat.TabIndex = 3;
            this.lblKoordinat.Text = "Merkez: (0, 0)";

            this.lblKomut.AutoSize = true;
            this.lblKomut.Font = new System.Drawing.Font("Consolas", 11F, System.Drawing.FontStyle.Bold);
            this.lblKomut.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblKomut.Location = new System.Drawing.Point(450, 50);
            this.lblKomut.Name = "lblKomut";
            this.lblKomut.Size = new System.Drawing.Size(228, 26);
            this.lblKomut.TabIndex = 4;
            this.lblKomut.Text = "Motor: Bekleniyor...";

            this.picArkaPlan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picArkaPlan.Location = new System.Drawing.Point(12, 160);
            this.picArkaPlan.Name = "picArkaPlan";
            this.picArkaPlan.Size = new System.Drawing.Size(350, 350);
            this.picArkaPlan.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picArkaPlan.TabIndex = 5;
            this.picArkaPlan.TabStop = false;

            this.picNesne.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picNesne.Location = new System.Drawing.Point(375, 160);
            this.picNesne.Name = "picNesne";
            this.picNesne.Size = new System.Drawing.Size(350, 350);
            this.picNesne.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picNesne.TabIndex = 6;
            this.picNesne.TabStop = false;

            this.picSonuc.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.picSonuc.BackColor = System.Drawing.Color.Black;
            this.picSonuc.Location = new System.Drawing.Point(740, 160);
            this.picSonuc.Name = "picSonuc";
            this.picSonuc.Size = new System.Drawing.Size(350, 350);
            this.picSonuc.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picSonuc.TabIndex = 7;
            this.picSonuc.TabStop = false;

            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 135);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 20);
            this.label1.TabIndex = 8;
            this.label1.Text = "Arka Plan";

            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(375, 135);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(103, 20);
            this.label2.TabIndex = 9;
            this.label2.Text = "Hedef Görüntü";

            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Red;
            this.label3.Location = new System.Drawing.Point(740, 135);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(200, 20);
            this.label3.TabIndex = 10;
            this.label3.Text = "Hedef Takibi (Tracking)";

            this.ClientSize = new System.Drawing.Size(1100, 530);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.picSonuc);
            this.Controls.Add(this.picNesne);
            this.Controls.Add(this.picArkaPlan);
            this.Controls.Add(this.panelMenu);
            this.Name = "Form1";
            this.Text = "Ödev 5: Hareket Sensörü ve Merkez Yakalama";
            this.panelMenu.ResumeLayout(false);
            this.panelMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picArkaPlan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picNesne)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSonuc)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Button btnArkaPlan;
        private System.Windows.Forms.Button btnNesne;
        private System.Windows.Forms.Button btnTespit;
        private System.Windows.Forms.Label lblKoordinat;
        private System.Windows.Forms.Label lblKomut;
        private System.Windows.Forms.PictureBox picArkaPlan;
        private System.Windows.Forms.PictureBox picNesne;
        private System.Windows.Forms.PictureBox picSonuc;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}