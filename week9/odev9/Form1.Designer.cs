namespace odev9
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
            this.lblGamma = new System.Windows.Forms.Label();
            this.trackGamma = new System.Windows.Forms.TrackBar();
            this.label1 = new System.Windows.Forms.Label();
            this.btnIsle = new System.Windows.Forms.Button();
            this.btnZemin = new System.Windows.Forms.Button();
            this.btnYazili = new System.Windows.Forms.Button();
            this.picYazili = new System.Windows.Forms.PictureBox();
            this.picZemin = new System.Windows.Forms.PictureBox();
            this.picSonuc = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panelMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackGamma)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picYazili)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picZemin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSonuc)).BeginInit();
            this.SuspendLayout();

            this.panelMenu.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelMenu.Controls.Add(this.lblGamma);
            this.panelMenu.Controls.Add(this.trackGamma);
            this.panelMenu.Controls.Add(this.label1);
            this.panelMenu.Controls.Add(this.btnIsle);
            this.panelMenu.Controls.Add(this.btnZemin);
            this.panelMenu.Controls.Add(this.btnYazili);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(1100, 110);
            this.panelMenu.TabIndex = 0;

            this.btnYazili.BackColor = System.Drawing.Color.SteelBlue;
            this.btnYazili.ForeColor = System.Drawing.Color.White;
            this.btnYazili.Location = new System.Drawing.Point(12, 12);
            this.btnYazili.Name = "btnYazili";
            this.btnYazili.Size = new System.Drawing.Size(120, 60);
            this.btnYazili.TabIndex = 0;
            this.btnYazili.Text = "1. Yazılı Resim\r\n(Gölgeli)";
            this.btnYazili.UseVisualStyleBackColor = false;

            this.btnZemin.BackColor = System.Drawing.Color.Gray;
            this.btnZemin.ForeColor = System.Drawing.Color.White;
            this.btnZemin.Location = new System.Drawing.Point(140, 12);
            this.btnZemin.Name = "btnZemin";
            this.btnZemin.Size = new System.Drawing.Size(120, 60);
            this.btnZemin.TabIndex = 1;
            this.btnZemin.Text = "2. Zemin Resmi\r\n(Boş)";
            this.btnZemin.UseVisualStyleBackColor = false;

            this.btnIsle.BackColor = System.Drawing.Color.Crimson;
            this.btnIsle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnIsle.ForeColor = System.Drawing.Color.White;
            this.btnIsle.Location = new System.Drawing.Point(280, 12);
            this.btnIsle.Name = "btnIsle";
            this.btnIsle.Size = new System.Drawing.Size(150, 60);
            this.btnIsle.TabIndex = 2;
            this.btnIsle.Text = "GÖLGEYİ SİL\r\n(Division Method)";
            this.btnIsle.UseVisualStyleBackColor = false;

            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(450, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(126, 20);
            this.label1.TabIndex = 3;
            this.label1.Text = "Koyuluk (Gamma):";

            this.trackGamma.Location = new System.Drawing.Point(450, 40);
            this.trackGamma.Maximum = 30; 
            this.trackGamma.Minimum = 1;
            this.trackGamma.Value = 10; 
            this.trackGamma.Name = "trackGamma";
            this.trackGamma.Size = new System.Drawing.Size(250, 69);
            this.trackGamma.TabIndex = 4;

            this.lblGamma.AutoSize = true;
            this.lblGamma.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.lblGamma.Location = new System.Drawing.Point(710, 40);
            this.lblGamma.Name = "lblGamma";
            this.lblGamma.Size = new System.Drawing.Size(34, 20);
            this.lblGamma.TabIndex = 5;
            this.lblGamma.Text = "1.0";

            this.picYazili.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picYazili.Location = new System.Drawing.Point(12, 140);
            this.picYazili.Name = "picYazili";
            this.picYazili.Size = new System.Drawing.Size(350, 350);
            this.picYazili.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picYazili.TabIndex = 6;
            this.picYazili.TabStop = false;

            this.picZemin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picZemin.Location = new System.Drawing.Point(375, 140);
            this.picZemin.Name = "picZemin";
            this.picZemin.Size = new System.Drawing.Size(350, 350);
            this.picZemin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picZemin.TabIndex = 7;
            this.picZemin.TabStop = false;

            this.picSonuc.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.picSonuc.Location = new System.Drawing.Point(740, 140);
            this.picSonuc.Name = "picSonuc";
            this.picSonuc.Size = new System.Drawing.Size(350, 350);
            this.picSonuc.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picSonuc.TabIndex = 8;
            this.picSonuc.TabStop = false;

            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 115);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 20);
            this.label2.TabIndex = 9;
            this.label2.Text = "Yazılı Resim";

            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(375, 115);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 20);
            this.label3.TabIndex = 10;
            this.label3.Text = "Zemin (Gölge)";

            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(740, 115);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(188, 20);
            this.label4.TabIndex = 11;
            this.label4.Text = "SONUÇ (Temizlenmiş)";

            this.ClientSize = new System.Drawing.Size(1100, 500);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.picSonuc);
            this.Controls.Add(this.picZemin);
            this.Controls.Add(this.picYazili);
            this.Controls.Add(this.panelMenu);
            this.Name = "Form1";
            this.Text = "Ödev 9: Gelişmiş Aydınlatma Düzeltme (Shading Correction)";
            this.panelMenu.ResumeLayout(false);
            this.panelMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackGamma)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picYazili)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picZemin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSonuc)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Button btnYazili;
        private System.Windows.Forms.Button btnZemin;
        private System.Windows.Forms.Button btnIsle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TrackBar trackGamma;
        private System.Windows.Forms.Label lblGamma;
        private System.Windows.Forms.PictureBox picYazili;
        private System.Windows.Forms.PictureBox picZemin;
        private System.Windows.Forms.PictureBox picSonuc;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}