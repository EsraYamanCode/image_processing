namespace odev6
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
            this.lblDurum = new System.Windows.Forms.Label();
            this.btnVideoSec = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.panelMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();

            this.panelMenu.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelMenu.Controls.Add(this.lblDurum);
            this.panelMenu.Controls.Add(this.btnVideoSec);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(1000, 100);
            this.panelMenu.TabIndex = 0;

            this.btnVideoSec.BackColor = System.Drawing.Color.SteelBlue;
            this.btnVideoSec.ForeColor = System.Drawing.Color.White;
            this.btnVideoSec.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnVideoSec.Location = new System.Drawing.Point(12, 12);
            this.btnVideoSec.Name = "btnVideoSec";
            this.btnVideoSec.Size = new System.Drawing.Size(150, 70);
            this.btnVideoSec.TabIndex = 0;
            this.btnVideoSec.Text = "VİDEO SEÇ\r\n(Dosya)";
            this.btnVideoSec.UseVisualStyleBackColor = false;

            this.lblDurum.AutoSize = true;
            this.lblDurum.Font = new System.Drawing.Font("Consolas", 14F, System.Drawing.FontStyle.Bold);
            this.lblDurum.ForeColor = System.Drawing.Color.DarkRed;
            this.lblDurum.Location = new System.Drawing.Point(200, 30);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(255, 33);
            this.lblDurum.TabIndex = 1;
            this.lblDurum.Text = "TESPİT: Bekliyor";

            this.pictureBox1.BackColor = System.Drawing.Color.Black;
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
            this.Text = "Ödev 6: İnsan ve Ağaç Ayrımı (Şekil Analizi)";
            this.panelMenu.ResumeLayout(false);
            this.panelMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.timer1.Interval = 40;
        }

        #endregion

        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Button btnVideoSec;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Timer timer1;
    }
}