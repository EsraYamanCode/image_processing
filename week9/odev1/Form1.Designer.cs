namespace odev1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (videoSource != null && videoSource.IsRunning)
            {
                videoSource.SignalToStop();
                videoSource.WaitForStop();
            }
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.btnVideoSec = new System.Windows.Forms.Button();
            this.grpYontemB = new System.Windows.Forms.GroupBox();
            this.lblAltSinir = new System.Windows.Forms.Label();
            this.trackBarB = new System.Windows.Forms.TrackBar();
            this.rbYontemB = new System.Windows.Forms.RadioButton();
            this.grpYontemA = new System.Windows.Forms.GroupBox();
            this.lblParlaklik = new System.Windows.Forms.Label();
            this.trackBarA = new System.Windows.Forms.TrackBar();
            this.rbYontemA = new System.Windows.Forms.RadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelMenu.SuspendLayout();
            this.grpYontemB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarB)).BeginInit();
            this.grpYontemA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarA)).BeginInit();
            this.SuspendLayout();

            // pictureBox1
            this.pictureBox1.BackColor = System.Drawing.Color.Black;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Location = new System.Drawing.Point(0, 140);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(984, 521);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;

            // panelMenu
            this.panelMenu.Controls.Add(this.grpYontemB);
            this.panelMenu.Controls.Add(this.grpYontemA);
            this.panelMenu.Controls.Add(this.btnVideoSec);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(984, 140);
            this.panelMenu.TabIndex = 1;

            // btnVideoSec
            this.btnVideoSec.BackColor = System.Drawing.Color.SteelBlue;
            this.btnVideoSec.ForeColor = System.Drawing.Color.White;
            this.btnVideoSec.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnVideoSec.Location = new System.Drawing.Point(12, 12);
            this.btnVideoSec.Name = "btnVideoSec";
            this.btnVideoSec.Size = new System.Drawing.Size(150, 110);
            this.btnVideoSec.TabIndex = 0;
            this.btnVideoSec.Text = "VİDEO SEÇ\r\nVE BAŞLAT";
            this.btnVideoSec.UseVisualStyleBackColor = false;
            // Kod tarafında bağlanacak

            // grpYontemA
            this.grpYontemA.Controls.Add(this.lblParlaklik);
            this.grpYontemA.Controls.Add(this.trackBarA);
            this.grpYontemA.Controls.Add(this.rbYontemA);
            this.grpYontemA.Location = new System.Drawing.Point(180, 12);
            this.grpYontemA.Name = "grpYontemA";
            this.grpYontemA.Size = new System.Drawing.Size(380, 110);
            this.grpYontemA.TabIndex = 1;
            this.grpYontemA.TabStop = false;
            this.grpYontemA.Text = "Yöntem A: Sabit Işık (Parlaklık)";

            this.rbYontemA.AutoSize = true;
            this.rbYontemA.Checked = true;
            this.rbYontemA.Location = new System.Drawing.Point(15, 30);
            this.rbYontemA.Name = "rbYontemA";
            this.rbYontemA.Size = new System.Drawing.Size(107, 24);
            this.rbYontemA.TabIndex = 0;
            this.rbYontemA.TabStop = true;
            this.rbYontemA.Text = "Parlaklık Artır";

            this.trackBarA.Location = new System.Drawing.Point(15, 60);
            this.trackBarA.Maximum = 150;
            this.trackBarA.Name = "trackBarA";
            this.trackBarA.Size = new System.Drawing.Size(350, 69);
            this.trackBarA.TabIndex = 1;

            this.lblParlaklik.AutoSize = true;
            this.lblParlaklik.Location = new System.Drawing.Point(300, 25);
            this.lblParlaklik.Name = "lblParlaklik";
            this.lblParlaklik.Size = new System.Drawing.Size(18, 20);
            this.lblParlaklik.TabIndex = 2;
            this.lblParlaklik.Text = "0";

            // grpYontemB
            this.grpYontemB.Controls.Add(this.lblAltSinir);
            this.grpYontemB.Controls.Add(this.trackBarB);
            this.grpYontemB.Controls.Add(this.rbYontemB);
            this.grpYontemB.Location = new System.Drawing.Point(580, 12);
            this.grpYontemB.Name = "grpYontemB";
            this.grpYontemB.Size = new System.Drawing.Size(380, 110);
            this.grpYontemB.TabIndex = 2;
            this.grpYontemB.TabStop = false;
            this.grpYontemB.Text = "Yöntem B: Normalizasyon (Gece Görüşü)";

            this.rbYontemB.AutoSize = true;
            this.rbYontemB.Location = new System.Drawing.Point(15, 30);
            this.rbYontemB.Name = "rbYontemB";
            this.rbYontemB.Size = new System.Drawing.Size(105, 24);
            this.rbYontemB.TabIndex = 0;
            this.rbYontemB.Text = "Normalize";

            this.trackBarB.Location = new System.Drawing.Point(15, 60);
            this.trackBarB.Maximum = 150;
            this.trackBarB.Minimum = 0;
            this.trackBarB.Value = 50;
            this.trackBarB.Name = "trackBarB";
            this.trackBarB.Size = new System.Drawing.Size(350, 69);
            this.trackBarB.TabIndex = 1;

            this.lblAltSinir.AutoSize = true;
            this.lblAltSinir.Location = new System.Drawing.Point(300, 25);
            this.lblAltSinir.Name = "lblAltSinir";
            this.lblAltSinir.Size = new System.Drawing.Size(27, 20);
            this.lblAltSinir.TabIndex = 2;
            this.lblAltSinir.Text = "50";

            // Form1
            this.ClientSize = new System.Drawing.Size(984, 661);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.panelMenu);
            this.Name = "Form1";
            this.Text = "Video Dosyası İşleme - Gece Görüşü";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelMenu.ResumeLayout(false);
            this.grpYontemB.ResumeLayout(false);
            this.grpYontemB.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarB)).EndInit();
            this.grpYontemA.ResumeLayout(false);
            this.grpYontemA.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarA)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Button btnVideoSec;
        private System.Windows.Forms.GroupBox grpYontemA;
        private System.Windows.Forms.TrackBar trackBarA;
        private System.Windows.Forms.RadioButton rbYontemA;
        private System.Windows.Forms.GroupBox grpYontemB;
        private System.Windows.Forms.TrackBar trackBarB;
        private System.Windows.Forms.RadioButton rbYontemB;
        private System.Windows.Forms.Label lblParlaklik;
        private System.Windows.Forms.Label lblAltSinir;
        // Dosya Oynatıcı Değişkeni
        private AForge.Video.DirectShow.FileVideoSource videoSource;
    }
}