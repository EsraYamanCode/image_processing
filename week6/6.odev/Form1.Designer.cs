namespace _6.odev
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
            this.panelMenu = new System.Windows.Forms.Panel();
            this.btnResimSec = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnUygula = new System.Windows.Forms.Button();
            this.grpIcAyarlar = new System.Windows.Forms.GroupBox();
            this.cmbIc = new System.Windows.Forms.ComboBox();
            this.grpDisAyarlar = new System.Windows.Forms.GroupBox();
            this.cmbDis = new System.Windows.Forms.ComboBox();
            this.lblBilgi = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelMenu.SuspendLayout();
            this.grpIcAyarlar.SuspendLayout();
            this.grpDisAyarlar.SuspendLayout();
            this.SuspendLayout();

            
            this.pictureBox1.BackColor = System.Drawing.Color.LightGray;
            this.pictureBox1.Location = new System.Drawing.Point(12, 130);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(800, 500);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            
            this.panelMenu.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelMenu.Controls.Add(this.lblBilgi);
            this.panelMenu.Controls.Add(this.grpDisAyarlar);
            this.panelMenu.Controls.Add(this.grpIcAyarlar);
            this.panelMenu.Controls.Add(this.btnUygula);
            this.panelMenu.Controls.Add(this.btnTemizle);
            this.panelMenu.Controls.Add(this.btnResimSec);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(984, 120);
            this.panelMenu.TabIndex = 1;

            this.btnResimSec.Location = new System.Drawing.Point(12, 12);
            this.btnResimSec.Name = "btnResimSec";
            this.btnResimSec.Size = new System.Drawing.Size(120, 50);
            this.btnResimSec.TabIndex = 0;
            this.btnResimSec.Text = "Resim Seç";
            this.btnResimSec.UseVisualStyleBackColor = true;
            this.btnResimSec.Click += new System.EventHandler(this.btnResimSec_Click);

            this.btnTemizle.Location = new System.Drawing.Point(138, 12);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(100, 50);
            this.btnTemizle.TabIndex = 1;
            this.btnTemizle.Text = "Sıfırla";
            this.btnTemizle.UseVisualStyleBackColor = true;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);

            this.grpIcAyarlar.Controls.Add(this.cmbIc);
            this.grpIcAyarlar.Location = new System.Drawing.Point(260, 12);
            this.grpIcAyarlar.Name = "grpIcAyarlar";
            this.grpIcAyarlar.Size = new System.Drawing.Size(200, 60);
            this.grpIcAyarlar.TabIndex = 2;
            this.grpIcAyarlar.TabStop = false;
            this.grpIcAyarlar.Text = "İç Bölge Efekti";

            this.cmbIc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIc.FormattingEnabled = true;
            this.cmbIc.Items.AddRange(new object[] {
            "Orijinal (İşlemsiz)",
            "Netleştirme (3x3)",
            "Sert Netleştirme (5x5)",
            "Mean Bulanıklaştırma",
            "Gauss Bulanıklaştırma"});
            this.cmbIc.Location = new System.Drawing.Point(6, 25);
            this.cmbIc.Name = "cmbIc";
            this.cmbIc.Size = new System.Drawing.Size(188, 28);
            this.cmbIc.TabIndex = 0;
            this.cmbIc.SelectedIndex = 1; 

             
            this.grpDisAyarlar.Controls.Add(this.cmbDis);
            this.grpDisAyarlar.Location = new System.Drawing.Point(470, 12);
            this.grpDisAyarlar.Name = "grpDisAyarlar";
            this.grpDisAyarlar.Size = new System.Drawing.Size(200, 60);
            this.grpDisAyarlar.TabIndex = 3;
            this.grpDisAyarlar.TabStop = false;
            this.grpDisAyarlar.Text = "Dış Bölge Efekti";

            this.cmbDis.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDis.FormattingEnabled = true;
            this.cmbDis.Items.AddRange(new object[] {
            "Orijinal (İşlemsiz)",
            "Netleştirme (3x3)",
            "Sert Netleştirme (5x5)",
            "Mean Bulanıklaştırma",
            "Gauss Bulanıklaştırma"});
            this.cmbDis.Location = new System.Drawing.Point(6, 25);
            this.cmbDis.Name = "cmbDis";
            this.cmbDis.Size = new System.Drawing.Size(188, 28);
            this.cmbDis.TabIndex = 0;
            this.cmbDis.SelectedIndex = 3; 

            this.btnUygula.BackColor = System.Drawing.Color.SteelBlue;
            this.btnUygula.ForeColor = System.Drawing.Color.White;
            this.btnUygula.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnUygula.Location = new System.Drawing.Point(690, 18);
            this.btnUygula.Name = "btnUygula";
            this.btnUygula.Size = new System.Drawing.Size(150, 50);
            this.btnUygula.TabIndex = 4;
            this.btnUygula.Text = "UYGULA";
            this.btnUygula.UseVisualStyleBackColor = false;
            this.btnUygula.Click += new System.EventHandler(this.btnUygula_Click);

            this.lblBilgi.AutoSize = true;
            this.lblBilgi.ForeColor = System.Drawing.Color.Red;
            this.lblBilgi.Location = new System.Drawing.Point(12, 85);
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Size = new System.Drawing.Size(564, 20);
            this.lblBilgi.TabIndex = 5;
            this.lblBilgi.Text = "Resim seçtikten sonra, nokta koyarak alanı belirleyin ve UYGULA butonuna basın.";

            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(984, 661);
            this.Controls.Add(this.panelMenu);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Form1";
            this.Text = "Ödev 6: Esnek Bölgesel İşleme";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelMenu.ResumeLayout(false);
            this.panelMenu.PerformLayout();
            this.grpIcAyarlar.ResumeLayout(false);
            this.grpDisAyarlar.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Button btnResimSec;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Button btnUygula;
        private System.Windows.Forms.GroupBox grpIcAyarlar;
        private System.Windows.Forms.ComboBox cmbIc;
        private System.Windows.Forms.GroupBox grpDisAyarlar;
        private System.Windows.Forms.ComboBox cmbDis;
        private System.Windows.Forms.Label lblBilgi;
    }
}