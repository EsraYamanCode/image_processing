namespace odev12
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
            this.lblMinSize = new System.Windows.Forms.Label();
            this.trackMinSize = new System.Windows.Forms.TrackBar();
            this.label1 = new System.Windows.Forms.Label();
            this.btnBaslat = new System.Windows.Forms.Button();
            this.btnReferans = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblDurum = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.panelMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackMinSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();

            this.panelMenu.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelMenu.Controls.Add(this.lblMinSize);
            this.panelMenu.Controls.Add(this.trackMinSize);
            this.panelMenu.Controls.Add(this.label1);
            this.panelMenu.Controls.Add(this.btnBaslat);
            this.panelMenu.Controls.Add(this.btnReferans);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(1100, 120);
            this.panelMenu.TabIndex = 0;

            this.btnReferans.BackColor = System.Drawing.Color.Gray;
            this.btnReferans.ForeColor = System.Drawing.Color.White;
            this.btnReferans.Location = new System.Drawing.Point(12, 12);
            this.btnReferans.Name = "btnReferans";
            this.btnReferans.Size = new System.Drawing.Size(120, 70);
            this.btnReferans.TabIndex = 0;
            this.btnReferans.Text = "1. Boş Oda\r\n(Referans)";
            this.btnReferans.UseVisualStyleBackColor = false;

            this.btnBaslat.BackColor = System.Drawing.Color.SteelBlue;
            this.btnBaslat.ForeColor = System.Drawing.Color.White;
            this.btnBaslat.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnBaslat.Location = new System.Drawing.Point(140, 12);
            this.btnBaslat.Name = "btnBaslat";
            this.btnBaslat.Size = new System.Drawing.Size(150, 70);
            this.btnBaslat.TabIndex = 1;
            this.btnBaslat.Text = "2. KLASÖR SEÇ\r\n(Başlat)";
            this.btnBaslat.UseVisualStyleBackColor = false;

            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(320, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(163, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "Filtre (Minimum Boyut):";

            this.trackMinSize.Location = new System.Drawing.Point(320, 45);
            this.trackMinSize.Maximum = 2000; 
            this.trackMinSize.Minimum = 10;
            this.trackMinSize.Value = 100; 
            this.trackMinSize.Name = "trackMinSize";
            this.trackMinSize.Size = new System.Drawing.Size(300, 69);
            this.trackMinSize.TabIndex = 3;

            
            this.lblMinSize.AutoSize = true;
            this.lblMinSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblMinSize.ForeColor = System.Drawing.Color.DarkRed;
            this.lblMinSize.Location = new System.Drawing.Point(630, 45);
            this.lblMinSize.Name = "lblMinSize";
            this.lblMinSize.Size = new System.Drawing.Size(117, 22);
            this.lblMinSize.TabIndex = 4;
            this.lblMinSize.Text = "100 px Kare";

            this.pictureBox1.BackColor = System.Drawing.Color.Black;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Location = new System.Drawing.Point(0, 120);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1100, 500);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;

            this.lblDurum.AutoSize = true;
            this.lblDurum.BackColor = System.Drawing.Color.White;
            this.lblDurum.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.lblDurum.Location = new System.Drawing.Point(12, 130);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(207, 28);
            this.lblDurum.TabIndex = 5;
            this.lblDurum.Text = "Durum: Bekliyor";

            this.timer1.Interval = 50;

            this.ClientSize = new System.Drawing.Size(1100, 620);
            this.Controls.Add(this.lblDurum);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.panelMenu);
            this.Name = "Form1";
            this.Text = "Ödev 12: Boyut Filtreli Hareket Algılama (Sinek vs İnsan)";
            this.panelMenu.ResumeLayout(false);
            this.panelMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackMinSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Button btnReferans;
        private System.Windows.Forms.Button btnBaslat;
        private System.Windows.Forms.TrackBar trackMinSize;
        private System.Windows.Forms.Label lblMinSize;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.Timer timer1;
    }
}