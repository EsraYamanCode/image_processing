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
            this.lblMatris = new System.Windows.Forms.Label();
            this.trackSize = new System.Windows.Forms.TrackBar();
            this.label1 = new System.Windows.Forms.Label();
            this.btnUygula = new System.Windows.Forms.Button();
            this.btnResimSec = new System.Windows.Forms.Button();
            this.picOrijinal = new System.Windows.Forms.PictureBox();
            this.picSonuc = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panelMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picOrijinal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSonuc)).BeginInit();
            this.SuspendLayout();

            
            this.panelMenu.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelMenu.Controls.Add(this.lblMatris);
            this.panelMenu.Controls.Add(this.trackSize);
            this.panelMenu.Controls.Add(this.label1);
            this.panelMenu.Controls.Add(this.btnUygula);
            this.panelMenu.Controls.Add(this.btnResimSec);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(1100, 110);
            this.panelMenu.TabIndex = 0;

            
            this.btnResimSec.BackColor = System.Drawing.Color.SteelBlue;
            this.btnResimSec.ForeColor = System.Drawing.Color.White;
            this.btnResimSec.Location = new System.Drawing.Point(12, 12);
            this.btnResimSec.Name = "btnResimSec";
            this.btnResimSec.Size = new System.Drawing.Size(120, 60);
            this.btnResimSec.TabIndex = 0;
            this.btnResimSec.Text = "Resim Seç";
            this.btnResimSec.UseVisualStyleBackColor = false;

            this.btnUygula.BackColor = System.Drawing.Color.Crimson;
            this.btnUygula.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnUygula.ForeColor = System.Drawing.Color.White;
            this.btnUygula.Location = new System.Drawing.Point(150, 12);
            this.btnUygula.Name = "btnUygula";
            this.btnUygula.Size = new System.Drawing.Size(150, 60);
            this.btnUygula.TabIndex = 1;
            this.btnUygula.Text = "PİRAMİT BULANIKLIĞI";
            this.btnUygula.UseVisualStyleBackColor = false;

            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(330, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(161, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "Bulanıklık (Matris Boyutu):";

            this.trackSize.Location = new System.Drawing.Point(330, 40);
            this.trackSize.Maximum = 21; 
            this.trackSize.Minimum = 3;  
            this.trackSize.SmallChange = 2; 
            this.trackSize.TickFrequency = 2;
            this.trackSize.Value = 5;
            this.trackSize.Name = "trackSize";
            this.trackSize.Size = new System.Drawing.Size(300, 69);
            this.trackSize.TabIndex = 3;

            this.lblMatris.AutoSize = true;
            this.lblMatris.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblMatris.Location = new System.Drawing.Point(640, 40);
            this.lblMatris.Name = "lblMatris";
            this.lblMatris.Size = new System.Drawing.Size(41, 22);
            this.lblMatris.TabIndex = 4;
            this.lblMatris.Text = "5x5";

            this.picOrijinal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picOrijinal.Location = new System.Drawing.Point(12, 140);
            this.picOrijinal.Name = "picOrijinal";
            this.picOrijinal.Size = new System.Drawing.Size(530, 450);
            this.picOrijinal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picOrijinal.TabIndex = 5;
            this.picOrijinal.TabStop = false;

            this.picSonuc.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.picSonuc.Location = new System.Drawing.Point(550, 140);
            this.picSonuc.Name = "picSonuc";
            this.picSonuc.Size = new System.Drawing.Size(530, 450);
            this.picSonuc.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picSonuc.TabIndex = 6;
            this.picSonuc.TabStop = false;

            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 115);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 20);
            this.label2.TabIndex = 7;
            this.label2.Text = "Orijinal";

            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.Red;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(550, 115);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(189, 20);
            this.label3.TabIndex = 8;
            this.label3.Text = "SONUÇ (Piramit Blur)";

            this.ClientSize = new System.Drawing.Size(1100, 600);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.picSonuc);
            this.Controls.Add(this.picOrijinal);
            this.Controls.Add(this.panelMenu);
            this.Name = "Form1";
            this.Text = "Ödev 8: Piramit Matris Filtresi";
            this.panelMenu.ResumeLayout(false);
            this.panelMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picOrijinal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSonuc)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Button btnResimSec;
        private System.Windows.Forms.Button btnUygula;
        private System.Windows.Forms.TrackBar trackSize;
        private System.Windows.Forms.Label lblMatris;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox picOrijinal;
        private System.Windows.Forms.PictureBox picSonuc;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}