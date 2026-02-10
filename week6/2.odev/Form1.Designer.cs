namespace _2.odev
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
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.button3 = new System.Windows.Forms.Button();
            this.btn3x3 = new System.Windows.Forms.Button();
            this.btn5x5 = new System.Windows.Forms.Button();
            this.btn9x9 = new System.Windows.Forms.Button();
            this.btn13x13 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            this.SuspendLayout();

            
            this.pictureBox3.Location = new System.Drawing.Point(485, 120);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(350, 350);
            this.pictureBox3.TabIndex = 0;
            this.pictureBox3.TabStop = false;
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            this.pictureBox4.Location = new System.Drawing.Point(47, 120);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(350, 350);
            this.pictureBox4.TabIndex = 3;
            this.pictureBox4.TabStop = false;
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            this.button3.Location = new System.Drawing.Point(47, 40);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(120, 50);
            this.button3.TabIndex = 5;
            this.button3.Text = "Resim Seç";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);

            this.btn3x3.Location = new System.Drawing.Point(200, 40);
            this.btn3x3.Name = "btn3x3";
            this.btn3x3.Size = new System.Drawing.Size(100, 50);
            this.btn3x3.TabIndex = 6;
            this.btn3x3.Text = "Matris 3x3 (Hafif)";
            this.btn3x3.UseVisualStyleBackColor = true;
            this.btn3x3.Click += new System.EventHandler(this.btn3x3_Click);

            this.btn5x5.Location = new System.Drawing.Point(310, 40);
            this.btn5x5.Name = "btn5x5";
            this.btn5x5.Size = new System.Drawing.Size(100, 50);
            this.btn5x5.TabIndex = 7;
            this.btn5x5.Text = "Matris 5x5";
            this.btn5x5.UseVisualStyleBackColor = true;
            this.btn5x5.Click += new System.EventHandler(this.btn5x5_Click);

            this.btn9x9.Location = new System.Drawing.Point(420, 40);
            this.btn9x9.Name = "btn9x9";
            this.btn9x9.Size = new System.Drawing.Size(100, 50);
            this.btn9x9.TabIndex = 8;
            this.btn9x9.Text = "Matris 9x9";
            this.btn9x9.UseVisualStyleBackColor = true;
            this.btn9x9.Click += new System.EventHandler(this.btn9x9_Click);

            this.btn13x13.Location = new System.Drawing.Point(530, 40);
            this.btn13x13.Name = "btn13x13";
            this.btn13x13.Size = new System.Drawing.Size(100, 50);
            this.btn13x13.TabIndex = 9;
            this.btn13x13.Text = "Matris 13x13 (Sert)";
            this.btn13x13.UseVisualStyleBackColor = true;
            this.btn13x13.Click += new System.EventHandler(this.btn13x13_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 550);
            this.Controls.Add(this.btn13x13);
            this.Controls.Add(this.btn9x9);
            this.Controls.Add(this.btn5x5);
            this.Controls.Add(this.btn3x3);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.pictureBox4);
            this.Controls.Add(this.pictureBox3);
            this.Name = "Form1";
            this.Text = "Ödev 2: Matris Boyutu Etkisi";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btn3x3;
        private System.Windows.Forms.Button btn5x5;
        private System.Windows.Forms.Button btn9x9;
        private System.Windows.Forms.Button btn13x13;
    }
}