namespace odev3.c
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
            this.lblBilgi = new System.Windows.Forms.Label();
            this.btnNormalize = new System.Windows.Forms.Button();
            this.btnResim2 = new System.Windows.Forms.Button();
            this.btnResim1 = new System.Windows.Forms.Button();
            this.picResim1 = new System.Windows.Forms.PictureBox();
            this.picResim2 = new System.Windows.Forms.PictureBox();
            this.picSonuc = new System.Windows.Forms.PictureBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panelMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picResim1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picResim2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSonuc)).BeginInit();
            this.SuspendLayout();

            this.panelMenu.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelMenu.Controls.Add(this.lblBilgi);
            this.panelMenu.Controls.Add(this.btnNormalize);
            this.panelMenu.Controls.Add(this.btnResim2);
            this.panelMenu.Controls.Add(this.btnResim1);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(1100, 100);
            this.panelMenu.TabIndex = 0;

            this.btnResim1.BackColor = System.Drawing.Color.SteelBlue;
            this.btnResim1.ForeColor = System.Drawing.Color.White;
            this.btnResim1.Location = new System.Drawing.Point(12, 12);
            this.btnResim1.Name = "btnResim1";
            this.btnResim1.Size = new System.Drawing.Size(100, 50);
            this.btnResim1.TabIndex = 0;
            this.btnResim1.Text = "1. Resim";
            this.btnResim1.UseVisualStyleBackColor = false;

            this.btnResim2.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.btnResim2.ForeColor = System.Drawing.Color.White;
            this.btnResim2.Location = new System.Drawing.Point(120, 12);
            this.btnResim2.Name = "btnResim2";
            this.btnResim2.Size = new System.Drawing.Size(100, 50);
            this.btnResim2.TabIndex = 1;
            this.btnResim2.Text = "2. Resim";
            this.btnResim2.UseVisualStyleBackColor = false;

            this.btnNormalize.BackColor = System.Drawing.Color.Crimson;
            this.btnNormalize.ForeColor = System.Drawing.Color.White;
            this.btnNormalize.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnNormalize.Location = new System.Drawing.Point(250, 12);
            this.btnNormalize.Name = "btnNormalize";
            this.btnNormalize.Size = new System.Drawing.Size(180, 50);
            this.btnNormalize.TabIndex = 2;
            this.btnNormalize.Text = "TOPLA ve NORMALIZE ET";
            this.btnNormalize.UseVisualStyleBackColor = false;

            
            this.lblBilgi.AutoSize = true;
            this.lblBilgi.ForeColor = System.Drawing.Color.DimGray;
            this.lblBilgi.Location = new System.Drawing.Point(450, 25);
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Size = new System.Drawing.Size(273, 20);
            this.lblBilgi.TabIndex = 3;
            this.lblBilgi.Text = "Bilgi: Sonuç (0-255) arasına sıkıştırılır.";

            this.picResim1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picResim1.Location = new System.Drawing.Point(12, 130);
            this.picResim1.Name = "picResim1";
            this.picResim1.Size = new System.Drawing.Size(350, 350);
            this.picResim1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picResim1.TabIndex = 4;
            this.picResim1.TabStop = false;

            this.picResim2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picResim2.Location = new System.Drawing.Point(375, 130);
            this.picResim2.Name = "picResim2";
            this.picResim2.Size = new System.Drawing.Size(350, 350);
            this.picResim2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picResim2.TabIndex = 5;
            this.picResim2.TabStop = false;

            this.picSonuc.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.picSonuc.Location = new System.Drawing.Point(740, 130);
            this.picSonuc.Name = "picSonuc";
            this.picSonuc.Size = new System.Drawing.Size(350, 350);
            this.picSonuc.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picSonuc.TabIndex = 6;
            this.picSonuc.TabStop = false;

            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 105);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(71, 20);
            this.label3.TabIndex = 7;
            this.label3.Text = "1. Resim";

            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(375, 105);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 20);
            this.label4.TabIndex = 8;
            this.label4.Text = "2. Resim";

            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.Red;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(740, 105);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(186, 20);
            this.label5.TabIndex = 9;
            this.label5.Text = "SONUÇ (Normalize)";

            this.ClientSize = new System.Drawing.Size(1100, 500);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.picSonuc);
            this.Controls.Add(this.picResim2);
            this.Controls.Add(this.picResim1);
            this.Controls.Add(this.panelMenu);
            this.Name = "Form1";
            this.Text = "Ödev 3 (c): Toplama ve Normalizasyon";
            this.panelMenu.ResumeLayout(false);
            this.panelMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picResim1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picResim2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSonuc)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Button btnResim1;
        private System.Windows.Forms.Button btnResim2;
        private System.Windows.Forms.Button btnNormalize;
        private System.Windows.Forms.Label lblBilgi;
        private System.Windows.Forms.PictureBox picResim1;
        private System.Windows.Forms.PictureBox picResim2;
        private System.Windows.Forms.PictureBox picSonuc;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
    }
}