namespace odev3.b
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
            this.btnAuto = new System.Windows.Forms.Button();
            this.lblOran2 = new System.Windows.Forms.Label();
            this.trackBar2 = new System.Windows.Forms.TrackBar();
            this.label2 = new System.Windows.Forms.Label();
            this.btnResim2 = new System.Windows.Forms.Button();
            this.lblOran1 = new System.Windows.Forms.Label();
            this.trackBar1 = new System.Windows.Forms.TrackBar();
            this.label1 = new System.Windows.Forms.Label();
            this.btnResim1 = new System.Windows.Forms.Button();
            this.picResim1 = new System.Windows.Forms.PictureBox();
            this.picResim2 = new System.Windows.Forms.PictureBox();
            this.picSonuc = new System.Windows.Forms.PictureBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panelMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picResim1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picResim2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSonuc)).BeginInit();
            this.SuspendLayout();

            
            this.panelMenu.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelMenu.Controls.Add(this.btnAuto);
            this.panelMenu.Controls.Add(this.lblOran2);
            this.panelMenu.Controls.Add(this.trackBar2);
            this.panelMenu.Controls.Add(this.label2);
            this.panelMenu.Controls.Add(this.btnResim2);
            this.panelMenu.Controls.Add(this.lblOran1);
            this.panelMenu.Controls.Add(this.trackBar1);
            this.panelMenu.Controls.Add(this.label1);
            this.panelMenu.Controls.Add(this.btnResim1);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(1100, 140);
            this.panelMenu.TabIndex = 0;

            
            this.btnResim1.BackColor = System.Drawing.Color.SteelBlue;
            this.btnResim1.ForeColor = System.Drawing.Color.White;
            this.btnResim1.Location = new System.Drawing.Point(12, 12);
            this.btnResim1.Name = "btnResim1";
            this.btnResim1.Size = new System.Drawing.Size(100, 50);
            this.btnResim1.TabIndex = 0;
            this.btnResim1.Text = "1. Resim";
            this.btnResim1.UseVisualStyleBackColor = false;

            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(130, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(102, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "1. Resim Gücü";

            this.trackBar1.Location = new System.Drawing.Point(130, 40);
            this.trackBar1.Maximum = 300;
            this.trackBar1.Value = 100; 
            this.trackBar1.Name = "trackBar1";
            this.trackBar1.Size = new System.Drawing.Size(250, 69);
            this.trackBar1.TabIndex = 2;

            this.lblOran1.AutoSize = true;
            this.lblOran1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.lblOran1.Location = new System.Drawing.Point(390, 40);
            this.lblOran1.Name = "lblOran1";
            this.lblOran1.Size = new System.Drawing.Size(54, 20);
            this.lblOran1.TabIndex = 3;
            this.lblOran1.Text = "%100";

            this.btnAuto.BackColor = System.Drawing.Color.Crimson;
            this.btnAuto.ForeColor = System.Drawing.Color.White;
            this.btnAuto.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnAuto.Location = new System.Drawing.Point(460, 25);
            this.btnAuto.Name = "btnAuto";
            this.btnAuto.Size = new System.Drawing.Size(120, 60);
            this.btnAuto.TabIndex = 8;
            this.btnAuto.Text = "OTOMATİK\r\nDENGELE";
            this.btnAuto.UseVisualStyleBackColor = false;

            this.btnResim2.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.btnResim2.ForeColor = System.Drawing.Color.White;
            this.btnResim2.Location = new System.Drawing.Point(600, 12);
            this.btnResim2.Name = "btnResim2";
            this.btnResim2.Size = new System.Drawing.Size(100, 50);
            this.btnResim2.TabIndex = 4;
            this.btnResim2.Text = "2. Resim";
            this.btnResim2.UseVisualStyleBackColor = false;

            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(720, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(102, 20);
            this.label2.TabIndex = 5;
            this.label2.Text = "2. Resim Gücü";

            this.trackBar2.Location = new System.Drawing.Point(720, 40);
            this.trackBar2.Maximum = 300;
            this.trackBar2.Value = 100;
            this.trackBar2.Name = "trackBar2";
            this.trackBar2.Size = new System.Drawing.Size(250, 69);
            this.trackBar2.TabIndex = 6;

            this.lblOran2.AutoSize = true;
            this.lblOran2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.lblOran2.Location = new System.Drawing.Point(980, 40);
            this.lblOran2.Name = "lblOran2";
            this.lblOran2.Size = new System.Drawing.Size(54, 20);
            this.lblOran2.TabIndex = 7;
            this.lblOran2.Text = "%100";

            this.picResim1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picResim1.Location = new System.Drawing.Point(12, 170);
            this.picResim1.Name = "picResim1";
            this.picResim1.Size = new System.Drawing.Size(350, 350);
            this.picResim1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picResim1.TabIndex = 1;
            this.picResim1.TabStop = false;

            this.picResim2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picResim2.Location = new System.Drawing.Point(375, 170);
            this.picResim2.Name = "picResim2";
            this.picResim2.Size = new System.Drawing.Size(350, 350);
            this.picResim2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picResim2.TabIndex = 2;
            this.picResim2.TabStop = false;

            this.picSonuc.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.picSonuc.Location = new System.Drawing.Point(740, 170);
            this.picSonuc.Name = "picSonuc";
            this.picSonuc.Size = new System.Drawing.Size(350, 350);
            this.picSonuc.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picSonuc.TabIndex = 3;
            this.picSonuc.TabStop = false;

            
            this.label3 = new System.Windows.Forms.Label();
            this.label3.Text = "1. Resim";
            this.label3.Location = new System.Drawing.Point(12, 145);
            this.label3.AutoSize = true;

            this.label4 = new System.Windows.Forms.Label();
            this.label4.Text = "2. Resim";
            this.label4.Location = new System.Drawing.Point(375, 145);
            this.label4.AutoSize = true;

            this.label5 = new System.Windows.Forms.Label();
            this.label5.ForeColor = System.Drawing.Color.Red;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.label5.Text = "SONUÇ (Dengelenmiş)";
            this.label5.Location = new System.Drawing.Point(740, 145);
            this.label5.AutoSize = true;

            this.ClientSize = new System.Drawing.Size(1100, 540);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.picSonuc);
            this.Controls.Add(this.picResim2);
            this.Controls.Add(this.picResim1);
            this.Controls.Add(this.panelMenu);
            this.Name = "Form1";
            this.Text = "Ödev 3 (b): Otomatik Ölçeklendirme";
            this.panelMenu.ResumeLayout(false);
            this.panelMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar2)).EndInit();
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
        private System.Windows.Forms.Button btnAuto;
        private System.Windows.Forms.TrackBar trackBar1;
        private System.Windows.Forms.TrackBar trackBar2;
        private System.Windows.Forms.Label lblOran1;
        private System.Windows.Forms.Label lblOran2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox picResim1;
        private System.Windows.Forms.PictureBox picResim2;
        private System.Windows.Forms.PictureBox picSonuc;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
    }
}