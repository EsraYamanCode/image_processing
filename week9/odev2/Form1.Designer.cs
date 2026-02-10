namespace odev2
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
            this.btnResimSec = new System.Windows.Forms.Button();
            this.pictureBoxOriginal = new System.Windows.Forms.PictureBox();
            this.pictureBoxResult = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panelMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackThreshold)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxOriginal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxResult)).BeginInit();
            this.SuspendLayout();

           
            this.panelMenu.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelMenu.Controls.Add(this.lblThreshold);
            this.panelMenu.Controls.Add(this.trackThreshold);
            this.panelMenu.Controls.Add(this.label1);
            this.panelMenu.Controls.Add(this.btnIsle);
            this.panelMenu.Controls.Add(this.btnResimSec);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(1000, 100);
            this.panelMenu.TabIndex = 0;

            this.btnResimSec.BackColor = System.Drawing.Color.SteelBlue;
            this.btnResimSec.ForeColor = System.Drawing.Color.White;
            this.btnResimSec.Location = new System.Drawing.Point(12, 12);
            this.btnResimSec.Name = "btnResimSec";
            this.btnResimSec.Size = new System.Drawing.Size(120, 70);
            this.btnResimSec.TabIndex = 0;
            this.btnResimSec.Text = "Fotoğraf Yükle";
            this.btnResimSec.UseVisualStyleBackColor = false;
            
            this.btnIsle.BackColor = System.Drawing.Color.DarkGreen;
            this.btnIsle.ForeColor = System.Drawing.Color.White;
            this.btnIsle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnIsle.Location = new System.Drawing.Point(140, 12);
            this.btnIsle.Name = "btnIsle";
            this.btnIsle.Size = new System.Drawing.Size(120, 70);
            this.btnIsle.TabIndex = 1;
            this.btnIsle.Text = "TARAMA YAP\r\n(Gölgeyi Sil)";
            this.btnIsle.UseVisualStyleBackColor = false;
           
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(280, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(123, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "Siyahlık Eşiği:";
            
            this.trackThreshold.Location = new System.Drawing.Point(280, 45);
            this.trackThreshold.Maximum = 255;
            this.trackThreshold.Value = 200;
            this.trackThreshold.Name = "trackThreshold";
            this.trackThreshold.Size = new System.Drawing.Size(300, 69);
            this.trackThreshold.TabIndex = 3;
            
            this.lblThreshold.AutoSize = true;
            this.lblThreshold.Location = new System.Drawing.Point(590, 45);
            this.lblThreshold.Name = "lblThreshold";
            this.lblThreshold.Size = new System.Drawing.Size(36, 20);
            this.lblThreshold.TabIndex = 4;
            this.lblThreshold.Text = "200";
 
            this.pictureBoxOriginal.BackColor = System.Drawing.Color.Gray;
            this.pictureBoxOriginal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxOriginal.Location = new System.Drawing.Point(12, 130);
            this.pictureBoxOriginal.Name = "pictureBoxOriginal";
            this.pictureBoxOriginal.Size = new System.Drawing.Size(480, 500);
            this.pictureBoxOriginal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxOriginal.TabIndex = 1;
            this.pictureBoxOriginal.TabStop = false;

            
            this.pictureBoxResult.BackColor = System.Drawing.Color.White;
            this.pictureBoxResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxResult.Location = new System.Drawing.Point(500, 130);
            this.pictureBoxResult.Name = "pictureBoxResult";
            this.pictureBoxResult.Size = new System.Drawing.Size(480, 500);
            this.pictureBoxResult.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxResult.TabIndex = 2;
            this.pictureBoxResult.TabStop = false;

            
            this.label2 = new System.Windows.Forms.Label();
            this.label2.Text = "Orijinal (Gölgeli)";
            this.label2.Location = new System.Drawing.Point(12, 105);
            this.label2.AutoSize = true;

            this.label3 = new System.Windows.Forms.Label();
            this.label3.Text = "Sonuç (Temizlenmiş)";
            this.label3.Location = new System.Drawing.Point(500, 105);
            this.label3.AutoSize = true;

            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBoxResult);
            this.Controls.Add(this.pictureBoxOriginal);
            this.Controls.Add(this.panelMenu);
            this.Name = "Form1";
            this.Text = "Ödev 2: Gölge Kaldırma ve Yazı Okuma";
            this.panelMenu.ResumeLayout(false);
            this.panelMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackThreshold)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxOriginal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxResult)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Button btnIsle;
        private System.Windows.Forms.Button btnResimSec;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TrackBar trackThreshold;
        private System.Windows.Forms.Label lblThreshold;
        private System.Windows.Forms.PictureBox pictureBoxOriginal;
        private System.Windows.Forms.PictureBox pictureBoxResult;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}