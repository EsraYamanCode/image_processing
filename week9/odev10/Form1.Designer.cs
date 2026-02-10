namespace odev10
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
            this.components = new System.ComponentModel.Container();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnBaslat = new System.Windows.Forms.Button();
            this.btnArkaPlan = new System.Windows.Forms.Button();
            this.picAnaEkran = new System.Windows.Forms.PictureBox();
            this.picZoom = new System.Windows.Forms.PictureBox();
            this.lblDurum = new System.Windows.Forms.Label();
            this.lblZoomBaslik = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.panelMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAnaEkran)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picZoom)).BeginInit();
            this.SuspendLayout();

            this.panelMenu.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelMenu.Controls.Add(this.label2);
            this.panelMenu.Controls.Add(this.label1);
            this.panelMenu.Controls.Add(this.btnBaslat);
            this.panelMenu.Controls.Add(this.btnArkaPlan);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(1100, 100);
            this.panelMenu.TabIndex = 0;

            this.btnArkaPlan.BackColor = System.Drawing.Color.Gray;
            this.btnArkaPlan.ForeColor = System.Drawing.Color.White;
            this.btnArkaPlan.Location = new System.Drawing.Point(12, 12);
            this.btnArkaPlan.Name = "btnArkaPlan";
            this.btnArkaPlan.Size = new System.Drawing.Size(120, 70);
            this.btnArkaPlan.TabIndex = 0;
            this.btnArkaPlan.Text = "1. Boş Sahne\r\n(Referans)";
            this.btnArkaPlan.UseVisualStyleBackColor = false;

            this.btnBaslat.BackColor = System.Drawing.Color.SteelBlue;
            this.btnBaslat.ForeColor = System.Drawing.Color.White;
            this.btnBaslat.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnBaslat.Location = new System.Drawing.Point(150, 12);
            this.btnBaslat.Name = "btnBaslat";
            this.btnBaslat.Size = new System.Drawing.Size(150, 70);
            this.btnBaslat.TabIndex = 1;
            this.btnBaslat.Text = "2. FOTO KAPANI BAŞLAT\r\n(Klasör Seç)";
            this.btnBaslat.UseVisualStyleBackColor = false;

            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.Location = new System.Drawing.Point(320, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(430, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "Adım 1: Boş odanın resmini yükle.\r\n";

            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.DimGray;
            this.label2.Location = new System.Drawing.Point(320, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(400, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "Adım 2: İçinde hareket olan resimlerin klasörünü seç.";

            this.picAnaEkran.BackColor = System.Drawing.Color.Black;
            this.picAnaEkran.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picAnaEkran.Location = new System.Drawing.Point(12, 140);
            this.picAnaEkran.Name = "picAnaEkran";
            this.picAnaEkran.Size = new System.Drawing.Size(640, 480);
            this.picAnaEkran.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picAnaEkran.TabIndex = 1;
            this.picAnaEkran.TabStop = false;

            this.picZoom.BackColor = System.Drawing.Color.Black;
            this.picZoom.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.picZoom.Location = new System.Drawing.Point(670, 140);
            this.picZoom.Name = "picZoom";
            this.picZoom.Size = new System.Drawing.Size(400, 300);
            this.picZoom.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picZoom.TabIndex = 2;
            this.picZoom.TabStop = false;

            this.lblDurum.AutoSize = true;
            this.lblDurum.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblDurum.ForeColor = System.Drawing.Color.Red;
            this.lblDurum.Location = new System.Drawing.Point(12, 110);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(163, 25);
            this.lblDurum.TabIndex = 4;
            this.lblDurum.Text = "Durum: Bekliyor";

            this.lblZoomBaslik.AutoSize = true;
            this.lblZoomBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblZoomBaslik.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblZoomBaslik.Location = new System.Drawing.Point(670, 110);
            this.lblZoomBaslik.Name = "lblZoomBaslik";
            this.lblZoomBaslik.Size = new System.Drawing.Size(207, 25);
            this.lblZoomBaslik.TabIndex = 5;
            this.lblZoomBaslik.Text = "HEDEF ZOOM (x2):";

            this.timer1.Interval = 100; 
            this.ClientSize = new System.Drawing.Size(1100, 640);
            this.Controls.Add(this.lblZoomBaslik);
            this.Controls.Add(this.lblDurum);
            this.Controls.Add(this.picZoom);
            this.Controls.Add(this.picAnaEkran);
            this.Controls.Add(this.panelMenu);
            this.Name = "Form1";
            this.Text = "Ödev 10: Foto-Kapan ve Otomatik Zoom";
            this.panelMenu.ResumeLayout(false);
            this.panelMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAnaEkran)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picZoom)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Button btnArkaPlan;
        private System.Windows.Forms.Button btnBaslat;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox picAnaEkran;
        private System.Windows.Forms.PictureBox picZoom;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.Label lblZoomBaslik;
        private System.Windows.Forms.Timer timer1;
    }
}