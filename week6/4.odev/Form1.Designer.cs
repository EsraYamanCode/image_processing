namespace _4.odev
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
            this.btnResimSec = new System.Windows.Forms.Button();
            this.btnUygula = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.grpBulanik = new System.Windows.Forms.GroupBox();
            this.rbGauss = new System.Windows.Forms.RadioButton();
            this.rbMean = new System.Windows.Forms.RadioButton();
            this.grpNetlik = new System.Windows.Forms.GroupBox();
            this.rbNetSert = new System.Windows.Forms.RadioButton();
            this.rbNetHafif = new System.Windows.Forms.RadioButton();
            this.lblBilgi = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.grpBulanik.SuspendLayout();
            this.grpNetlik.SuspendLayout();
            this.SuspendLayout();
          
            this.pictureBox1.BackColor = System.Drawing.Color.LightGray;
            this.pictureBox1.Location = new System.Drawing.Point(30, 150);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(800, 500);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBox1_Paint);
            this.pictureBox1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseClick);
          
            this.btnResimSec.Location = new System.Drawing.Point(30, 20);
            this.btnResimSec.Name = "btnResimSec";
            this.btnResimSec.Size = new System.Drawing.Size(120, 50);
            this.btnResimSec.TabIndex = 1;
            this.btnResimSec.Text = "Resim Seç";
            this.btnResimSec.UseVisualStyleBackColor = true;
            this.btnResimSec.Click += new System.EventHandler(this.btnResimSec_Click);
           
            this.btnUygula.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnUygula.Location = new System.Drawing.Point(680, 20);
            this.btnUygula.Name = "btnUygula";
            this.btnUygula.Size = new System.Drawing.Size(150, 50);
            this.btnUygula.TabIndex = 2;
            this.btnUygula.Text = "Çizimi Bitir ve Uygula";
            this.btnUygula.UseVisualStyleBackColor = true;
            this.btnUygula.Click += new System.EventHandler(this.btnUygula_Click);
           
            this.btnTemizle.Location = new System.Drawing.Point(160, 20);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(100, 50);
            this.btnTemizle.TabIndex = 3;
            this.btnTemizle.Text = "Seçimi Sıfırla";
            this.btnTemizle.UseVisualStyleBackColor = true;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            
            this.grpBulanik.Controls.Add(this.rbGauss);
            this.grpBulanik.Controls.Add(this.rbMean);
            this.grpBulanik.Location = new System.Drawing.Point(280, 12);
            this.grpBulanik.Name = "grpBulanik";
            this.grpBulanik.Size = new System.Drawing.Size(180, 80);
            this.grpBulanik.TabIndex = 4;
            this.grpBulanik.TabStop = false;
            this.grpBulanik.Text = "Dış Bölge (Bulanıklık)";
          
            this.rbGauss.AutoSize = true;
            this.rbGauss.Location = new System.Drawing.Point(15, 50);
            this.rbGauss.Name = "rbGauss";
            this.rbGauss.Size = new System.Drawing.Size(114, 24);
            this.rbGauss.TabIndex = 1;
            this.rbGauss.Text = "Gauss Filter";
            this.rbGauss.UseVisualStyleBackColor = true;
          
            this.rbMean.AutoSize = true;
            this.rbMean.Checked = true;
            this.rbMean.Location = new System.Drawing.Point(15, 25);
            this.rbMean.Name = "rbMean";
            this.rbMean.Size = new System.Drawing.Size(109, 24);
            this.rbMean.TabIndex = 0;
            this.rbMean.TabStop = true;
            this.rbMean.Text = "Mean Filter";
            this.rbMean.UseVisualStyleBackColor = true;
          
            this.grpNetlik.Controls.Add(this.rbNetSert);
            this.grpNetlik.Controls.Add(this.rbNetHafif);
            this.grpNetlik.Location = new System.Drawing.Point(480, 12);
            this.grpNetlik.Name = "grpNetlik";
            this.grpNetlik.Size = new System.Drawing.Size(180, 80);
            this.grpNetlik.TabIndex = 5;
            this.grpNetlik.TabStop = false;
            this.grpNetlik.Text = "İç Bölge (Netlik)";
            
            this.rbNetSert.AutoSize = true;
            this.rbNetSert.Location = new System.Drawing.Point(15, 50);
            this.rbNetSert.Name = "rbNetSert";
            this.rbNetSert.Size = new System.Drawing.Size(95, 24);
            this.rbNetSert.TabIndex = 1;
            this.rbNetSert.Text = "Sert (5x5)";
            this.rbNetSert.UseVisualStyleBackColor = true;
           
            this.rbNetHafif.AutoSize = true;
            this.rbNetHafif.Checked = true;
            this.rbNetHafif.Location = new System.Drawing.Point(15, 25);
            this.rbNetHafif.Name = "rbNetHafif";
            this.rbNetHafif.Size = new System.Drawing.Size(100, 24);
            this.rbNetHafif.TabIndex = 0;
            this.rbNetHafif.TabStop = true;
            this.rbNetHafif.Text = "Hafif (3x3)";
            this.rbNetHafif.UseVisualStyleBackColor = true;
            
            this.lblBilgi.AutoSize = true;
            this.lblBilgi.ForeColor = System.Drawing.Color.Blue;
            this.lblBilgi.Location = new System.Drawing.Point(30, 110);
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Size = new System.Drawing.Size(512, 20);
            this.lblBilgi.TabIndex = 6;
            this.lblBilgi.Text = "İPUCU: Resim seçtikten sonra mouse ile resim üzerine noktalar koyun.";
          
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(980, 700);
            this.Controls.Add(this.lblBilgi);
            this.Controls.Add(this.grpNetlik);
            this.Controls.Add(this.grpBulanik);
            this.Controls.Add(this.btnTemizle);
            this.Controls.Add(this.btnUygula);
            this.Controls.Add(this.btnResimSec);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Form1";
            this.Text = "Ödev 4: Bölgesel İşleme";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.grpBulanik.ResumeLayout(false);
            this.grpBulanik.PerformLayout();
            this.grpNetlik.ResumeLayout(false);
            this.grpNetlik.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnResimSec;
        private System.Windows.Forms.Button btnUygula;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.GroupBox grpBulanik;
        private System.Windows.Forms.RadioButton rbGauss;
        private System.Windows.Forms.RadioButton rbMean;
        private System.Windows.Forms.GroupBox grpNetlik;
        private System.Windows.Forms.RadioButton rbNetSert;
        private System.Windows.Forms.RadioButton rbNetHafif;
        private System.Windows.Forms.Label lblBilgi;
    }
}