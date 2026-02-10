namespace _5.odev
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panelControls = new System.Windows.Forms.Panel();
            this.btnResimSec = new System.Windows.Forms.Button();
            this.grpAyarlar = new System.Windows.Forms.GroupBox();
            this.lblAlgo = new System.Windows.Forms.Label();
            this.cmbAlgo = new System.Windows.Forms.ComboBox();
            this.lblIntensity = new System.Windows.Forms.Label();
            this.trackIntensity = new System.Windows.Forms.TrackBar();
            this.lblEdge = new System.Windows.Forms.Label();
            this.trackEdge = new System.Windows.Forms.TrackBar();
            this.grpSekil = new System.Windows.Forms.GroupBox();
            this.rbDaire = new System.Windows.Forms.RadioButton();
            this.rbKare = new System.Windows.Forms.RadioButton();
            this.lblSize = new System.Windows.Forms.Label();
            this.numSize = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelControls.SuspendLayout();
            this.grpAyarlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackIntensity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackEdge)).BeginInit();
            this.grpSekil.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSize)).BeginInit();
            this.SuspendLayout();

            
            this.pictureBox1.BackColor = System.Drawing.Color.DimGray;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Location = new System.Drawing.Point(250, 0); 
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(730, 650);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
           
            this.panelControls.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelControls.Controls.Add(this.grpAyarlar);
            this.panelControls.Controls.Add(this.btnResimSec);
            this.panelControls.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelControls.Location = new System.Drawing.Point(0, 0);
            this.panelControls.Name = "panelControls";
            this.panelControls.Size = new System.Drawing.Size(250, 650);
            this.panelControls.TabIndex = 1;

            this.btnResimSec.BackColor = System.Drawing.Color.SteelBlue;
            this.btnResimSec.ForeColor = System.Drawing.Color.White;
            this.btnResimSec.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnResimSec.Location = new System.Drawing.Point(12, 12);
            this.btnResimSec.Name = "btnResimSec";
            this.btnResimSec.Size = new System.Drawing.Size(220, 50);
            this.btnResimSec.TabIndex = 0;
            this.btnResimSec.Text = "Resim Yükle";
            this.btnResimSec.UseVisualStyleBackColor = false;
          
            this.grpAyarlar.Controls.Add(this.lblAlgo);
            this.grpAyarlar.Controls.Add(this.cmbAlgo);
            this.grpAyarlar.Controls.Add(this.lblIntensity);
            this.grpAyarlar.Controls.Add(this.trackIntensity);
            this.grpAyarlar.Controls.Add(this.lblEdge);
            this.grpAyarlar.Controls.Add(this.trackEdge);
            this.grpAyarlar.Controls.Add(this.grpSekil);
            this.grpAyarlar.Controls.Add(this.lblSize);
            this.grpAyarlar.Controls.Add(this.numSize);
            this.grpAyarlar.Location = new System.Drawing.Point(12, 80);
            this.grpAyarlar.Name = "grpAyarlar";
            this.grpAyarlar.Size = new System.Drawing.Size(220, 520);
            this.grpAyarlar.TabIndex = 1;
            this.grpAyarlar.TabStop = false;
            this.grpAyarlar.Text = "Araç Ayarları";

            this.lblSize.Text = "Boyut (Size):";
            this.lblSize.Location = new System.Drawing.Point(10, 30);

            this.numSize.Location = new System.Drawing.Point(10, 50);
            this.numSize.Minimum = new decimal(new int[] { 20, 0, 0, 0 });
            this.numSize.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            this.numSize.Value = new decimal(new int[] { 100, 0, 0, 0 });
            this.numSize.Size = new System.Drawing.Size(200, 26);

            this.grpSekil.Controls.Add(this.rbDaire);
            this.grpSekil.Controls.Add(this.rbKare);
            this.grpSekil.Location = new System.Drawing.Point(10, 90);
            this.grpSekil.Name = "grpSekil";
            this.grpSekil.Size = new System.Drawing.Size(200, 80);
            this.grpSekil.Text = "Şekil (Shape)";

            this.rbKare.Text = "Kare";
            this.rbKare.Location = new System.Drawing.Point(15, 30);
            this.rbKare.Checked = true;
            this.rbKare.AutoSize = true;

            this.rbDaire.Text = "Daire";
            this.rbDaire.Location = new System.Drawing.Point(100, 30);
            this.rbDaire.AutoSize = true;

            this.lblEdge.Text = "Kenar Yumuşaklığı (Edge):";
            this.lblEdge.Location = new System.Drawing.Point(10, 190);
            this.lblEdge.AutoSize = true;

            this.trackEdge.Location = new System.Drawing.Point(5, 215);
            this.trackEdge.Maximum = 100;
            this.trackEdge.Size = new System.Drawing.Size(200, 69);
            this.trackEdge.Value = 20;

            this.lblIntensity.Text = "Şiddet (Intensity):";
            this.lblIntensity.Location = new System.Drawing.Point(10, 280);
            this.lblIntensity.AutoSize = true;

            this.trackIntensity.Location = new System.Drawing.Point(5, 305);
            this.trackIntensity.Maximum = 100;
            this.trackIntensity.Minimum = 1;
            this.trackIntensity.Value = 80;
            this.trackIntensity.Size = new System.Drawing.Size(200, 69);

            this.lblAlgo.Text = "Algoritma:";
            this.lblAlgo.Location = new System.Drawing.Point(10, 370);
            this.lblAlgo.AutoSize = true;

            this.cmbAlgo.Location = new System.Drawing.Point(10, 395);
            this.cmbAlgo.Size = new System.Drawing.Size(200, 28);
            this.cmbAlgo.Items.AddRange(new object[] { "Matris (Sharpen)", "Kenar Bulma (Edge)" });
            this.cmbAlgo.SelectedIndex = 0;

            this.ClientSize = new System.Drawing.Size(980, 650);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.panelControls);
            this.Name = "Form1";
            this.Text = "Ödev 5: Sihirli Netleştirme Aracı";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelControls.ResumeLayout(false);
            this.grpAyarlar.ResumeLayout(false);
            this.grpAyarlar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackIntensity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackEdge)).EndInit();
            this.grpSekil.ResumeLayout(false);
            this.grpSekil.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSize)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panelControls;
        private System.Windows.Forms.Button btnResimSec;
        private System.Windows.Forms.GroupBox grpAyarlar;
        private System.Windows.Forms.NumericUpDown numSize;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.GroupBox grpSekil;
        private System.Windows.Forms.RadioButton rbDaire;
        private System.Windows.Forms.RadioButton rbKare;
        private System.Windows.Forms.Label lblEdge;
        private System.Windows.Forms.TrackBar trackEdge;
        private System.Windows.Forms.Label lblIntensity;
        private System.Windows.Forms.TrackBar trackIntensity;
        private System.Windows.Forms.ComboBox cmbAlgo;
        private System.Windows.Forms.Label lblAlgo;
    }
}