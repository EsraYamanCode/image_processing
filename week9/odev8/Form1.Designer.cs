namespace odev8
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
            this.label2 = new System.Windows.Forms.Label();
            this.trackOpacity = new System.Windows.Forms.TrackBar();
            this.label1 = new System.Windows.Forms.Label();
            this.txtWatermark = new System.Windows.Forms.TextBox();
            this.btnResimSec = new System.Windows.Forms.Button();
            this.btnUygula = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panelMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackOpacity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();

            this.panelMenu.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelMenu.Controls.Add(this.label2);
            this.panelMenu.Controls.Add(this.trackOpacity);
            this.panelMenu.Controls.Add(this.label1);
            this.panelMenu.Controls.Add(this.txtWatermark);
            this.panelMenu.Controls.Add(this.btnResimSec);
            this.panelMenu.Controls.Add(this.btnUygula);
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
            this.btnResimSec.Text = "Resim Seç";
            this.btnResimSec.UseVisualStyleBackColor = false;

            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(150, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(112, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Yazılacak Yazı:";

            this.txtWatermark.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtWatermark.Location = new System.Drawing.Point(150, 40);
            this.txtWatermark.Name = "txtWatermark";
            this.txtWatermark.Size = new System.Drawing.Size(200, 30);
            this.txtWatermark.TabIndex = 2;
            this.txtWatermark.Text = "Esra Yaman"; 

            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(370, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "Şeffaflık:";

            this.trackOpacity.Location = new System.Drawing.Point(370, 40);
            this.trackOpacity.Maximum = 255;
            this.trackOpacity.Minimum = 0;
            this.trackOpacity.Value = 100; 
            this.trackOpacity.Name = "trackOpacity";
            this.trackOpacity.Size = new System.Drawing.Size(200, 69);
            this.trackOpacity.TabIndex = 4;

            this.btnUygula.BackColor = System.Drawing.Color.Crimson;
            this.btnUygula.ForeColor = System.Drawing.Color.White;
            this.btnUygula.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnUygula.Location = new System.Drawing.Point(600, 12);
            this.btnUygula.Name = "btnUygula";
            this.btnUygula.Size = new System.Drawing.Size(150, 70);
            this.btnUygula.TabIndex = 5;
            this.btnUygula.Text = "YAZIYI EKLE\r\n(Çapraz & Saydam)";
            this.btnUygula.UseVisualStyleBackColor = false;

            this.pictureBox1.BackColor = System.Drawing.Color.Gray;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Location = new System.Drawing.Point(0, 100);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1000, 500);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;

            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.panelMenu);
            this.Name = "Form1";
            this.Text = "Ödev 8: Çapraz ve Saydam Yazı";
            this.panelMenu.ResumeLayout(false);
            this.panelMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackOpacity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Button btnResimSec;
        private System.Windows.Forms.Button btnUygula;
        private System.Windows.Forms.TextBox txtWatermark;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TrackBar trackOpacity;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}