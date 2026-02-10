namespace odev4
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
            this.lblThreshold = new System.Windows.Forms.Label();
            this.trackThreshold = new System.Windows.Forms.TrackBar();
            this.label1 = new System.Windows.Forms.Label();
            this.btnIsle = new System.Windows.Forms.Button();
            this.btnNesne = new System.Windows.Forms.Button();
            this.btnArkaPlan = new System.Windows.Forms.Button();
            this.picArkaPlan = new System.Windows.Forms.PictureBox();
            this.picNesne = new System.Windows.Forms.PictureBox();
            this.picSonuc = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblBilgi = new System.Windows.Forms.Label();
            this.panelMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackThreshold)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picArkaPlan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picNesne)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSonuc)).BeginInit();
            this.SuspendLayout();

           
            this.panelMenu.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelMenu.Controls.Add(this.lblBilgi);
            this.panelMenu.Controls.Add(this.lblThreshold);
            this.panelMenu.Controls.Add(this.trackThreshold);
            this.panelMenu.Controls.Add(this.label1);
            this.panelMenu.Controls.Add(this.btnIsle);
            this.panelMenu.Controls.Add(this.btnNesne);
            this.panelMenu.Controls.Add(this.btnArkaPlan);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(1100, 120);
            this.panelMenu.TabIndex = 0;

            this.btnArkaPlan.BackColor = System.Drawing.Color.Gray;
            this.btnArkaPlan.ForeColor = System.Drawing.Color.White;
            this.btnArkaPlan.Location = new System.Drawing.Point(12, 12);
            this.btnArkaPlan.Name = "btnArkaPlan";
            this.btnArkaPlan.Size = new System.Drawing.Size(120, 60);
            this.btnArkaPlan.TabIndex = 0;
            this.btnArkaPlan.Text = "1. Boş Zemin\r\n(Arka Plan)";
            this.btnArkaPlan.UseVisualStyleBackColor = false;

            this.btnNesne.BackColor = System.Drawing.Color.SteelBlue;
            this.btnNesne.ForeColor = System.Drawing.Color.White;
            this.btnNesne.Location = new System.Drawing.Point(140, 12);
            this.btnNesne.Name = "btnNesne";
            this.btnNesne.Size = new System.Drawing.Size(120, 60);
            this.btnNesne.TabIndex = 1;
            this.btnNesne.Text = "2. Ürünlü Resim\r\n(Nesne)";
            this.btnNesne.UseVisualStyleBackColor = false;

            this.btnIsle.BackColor = System.Drawing.Color.Crimson;
            this.btnIsle.ForeColor = System.Drawing.Color.White;
            this.btnIsle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnIsle.Location = new System.Drawing.Point(280, 12);
            this.btnIsle.Name = "btnIsle";
            this.btnIsle.Size = new System.Drawing.Size(150, 60);
            this.btnIsle.TabIndex = 2;
            this.btnIsle.Text = "FARK BUL \r\n(Ayıkla)";
            this.btnIsle.UseVisualStyleBackColor = false;

            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(450, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(109, 20);
            this.label1.TabIndex = 3;
            this.label1.Text = "Hassasiyet:";

            this.trackThreshold.Location = new System.Drawing.Point(450, 45);
            this.trackThreshold.Maximum = 100;
            this.trackThreshold.Minimum = 1;
            this.trackThreshold.Value = 30;
            this.trackThreshold.Name = "trackThreshold";
            this.trackThreshold.Size = new System.Drawing.Size(250, 69);
            this.trackThreshold.TabIndex = 4;

            this.lblThreshold.AutoSize = true;
            this.lblThreshold.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.lblThreshold.Location = new System.Drawing.Point(710, 45);
            this.lblThreshold.Name = "lblThreshold";
            this.lblThreshold.Size = new System.Drawing.Size(29, 20);
            this.lblThreshold.TabIndex = 5;
            this.lblThreshold.Text = "30";

            this.lblBilgi.AutoSize = true;
            this.lblBilgi.ForeColor = System.Drawing.Color.DimGray;
            this.lblBilgi.Location = new System.Drawing.Point(12, 85);
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Size = new System.Drawing.Size(500, 20);
            this.lblBilgi.Text = "İpucu: Arka planı ve nesneli resmi yükleyip 'Fark Bul' butonuna basın.";

            this.picArkaPlan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picArkaPlan.Location = new System.Drawing.Point(12, 150);
            this.picArkaPlan.Name = "picArkaPlan";
            this.picArkaPlan.Size = new System.Drawing.Size(350, 350);
            this.picArkaPlan.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picArkaPlan.TabIndex = 6;
            this.picArkaPlan.TabStop = false;

            this.picNesne.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picNesne.Location = new System.Drawing.Point(375, 150);
            this.picNesne.Name = "picNesne";
            this.picNesne.Size = new System.Drawing.Size(350, 350);
            this.picNesne.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picNesne.TabIndex = 7;
            this.picNesne.TabStop = false;

            this.picSonuc.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.picSonuc.Location = new System.Drawing.Point(740, 150);
            this.picSonuc.Name = "picSonuc";
            this.picSonuc.Size = new System.Drawing.Size(350, 350);
            this.picSonuc.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picSonuc.TabIndex = 8;
            this.picSonuc.TabStop = false;

            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 125);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(161, 20);
            this.label2.TabIndex = 9;
            this.label2.Text = "1. Boş Zemin (Referans)";

            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(375, 125);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(130, 20);
            this.label3.TabIndex = 10;
            this.label3.Text = "2. Ürün (Kaşık vb.)";

            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(740, 125);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(126, 20);
            this.label4.TabIndex = 11;
            this.label4.Text = "SONUÇ (Tespit)";

            this.ClientSize = new System.Drawing.Size(1100, 520);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.picSonuc);
            this.Controls.Add(this.picNesne);
            this.Controls.Add(this.picArkaPlan);
            this.Controls.Add(this.panelMenu);
            this.Name = "Form1";
            this.Text = "Ödev 4: Bant Üzerindeki Ürünü Ayırma";
            this.panelMenu.ResumeLayout(false);
            this.panelMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackThreshold)).EndInit();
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
        private System.Windows.Forms.Button btnIsle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TrackBar trackThreshold;
        private System.Windows.Forms.Label lblThreshold;
        private System.Windows.Forms.PictureBox picArkaPlan;
        private System.Windows.Forms.PictureBox picNesne;
        private System.Windows.Forms.PictureBox picSonuc;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblBilgi;
    }
}