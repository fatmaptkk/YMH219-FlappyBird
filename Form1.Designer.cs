namespace YMH219_FlappyBird
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pbBoruUst1 = new PictureBox();
            pbBoruAlt1 = new PictureBox();
            pbBoruUst2 = new PictureBox();
            pbBoruAlt2 = new PictureBox();
            pbZemin = new PictureBox();
            pbKus = new PictureBox();
            lblSkor = new Label();
            lblDurum = new Label();
            btnYenidenBaslat = new Button();
            tmrOyun = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)pbBoruUst1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbBoruAlt1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbBoruUst2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbBoruAlt2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbZemin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbKus).BeginInit();
            SuspendLayout();
            // 
            // pbBoruUst1
            // 
            pbBoruUst1.BackColor = Color.ForestGreen;
            pbBoruUst1.Location = new Point(350, 0);
            pbBoruUst1.Name = "pbBoruUst1";
            pbBoruUst1.Size = new Size(70, 200);
            pbBoruUst1.TabIndex = 0;
            pbBoruUst1.TabStop = false;
            // 
            // pbBoruAlt1
            // 
            pbBoruAlt1.BackColor = Color.ForestGreen;
            pbBoruAlt1.Location = new Point(350, 380);
            pbBoruAlt1.Name = "pbBoruAlt1";
            pbBoruAlt1.Size = new Size(70, 220);
            pbBoruAlt1.TabIndex = 1;
            pbBoruAlt1.TabStop = false;
            // 
            // pbBoruUst2
            // 
            pbBoruUst2.BackColor = Color.ForestGreen;
            pbBoruUst2.Location = new Point(600, 0);
            pbBoruUst2.Name = "pbBoruUst2";
            pbBoruUst2.Size = new Size(70, 150);
            pbBoruUst2.TabIndex = 2;
            pbBoruUst2.TabStop = false;
            // 
            // pbBoruAlt2
            // 
            pbBoruAlt2.BackColor = Color.ForestGreen;
            pbBoruAlt2.Location = new Point(600, 330);
            pbBoruAlt2.Name = "pbBoruAlt2";
            pbBoruAlt2.Size = new Size(70, 270);
            pbBoruAlt2.TabIndex = 3;
            pbBoruAlt2.TabStop = false;
            // 
            // pbZemin
            // 
            pbZemin.BackColor = Color.SaddleBrown;
            pbZemin.Location = new Point(0, 600);
            pbZemin.Name = "pbZemin";
            pbZemin.Size = new Size(500, 70);
            pbZemin.TabIndex = 4;
            pbZemin.TabStop = false;
            // 
            // pbKus
            // 
            pbKus.BackColor = Color.Gold;
            pbKus.Location = new Point(80, 250);
            pbKus.Name = "pbKus";
            pbKus.Size = new Size(40, 40);
            pbKus.TabIndex = 5;
            pbKus.TabStop = false;
            // 
            // lblSkor
            // 
            lblSkor.AutoSize = true;
            lblSkor.Location = new Point(15, 15);
            lblSkor.Name = "lblSkor";
            lblSkor.Size = new Size(53, 20);
            lblSkor.TabIndex = 6;
            lblSkor.Text = "Skor: 0";
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(140, 220);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(90, 20);
            lblDurum.TabIndex = 7;
            lblDurum.Text = "OYUN BİTTİ!";
            lblDurum.Visible = false;
            // 
            // btnYenidenBaslat
            // 
            btnYenidenBaslat.Location = new Point(160, 270);
            btnYenidenBaslat.Name = "btnYenidenBaslat";
            btnYenidenBaslat.Size = new Size(160, 45);
            btnYenidenBaslat.TabIndex = 8;
            btnYenidenBaslat.Text = "Yeniden Başlat";
            btnYenidenBaslat.UseVisualStyleBackColor = true;
            btnYenidenBaslat.Visible = false;
            btnYenidenBaslat.Click += btnYenidenBaslat_Click;
            // 
            // tmrOyun
            // 
            tmrOyun.Enabled = true;
            tmrOyun.Interval = 20;
            tmrOyun.Tick += tmrOyun_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SkyBlue;
            ClientSize = new Size(482, 653);
            Controls.Add(btnYenidenBaslat);
            Controls.Add(lblDurum);
            Controls.Add(lblSkor);
            Controls.Add(pbKus);
            Controls.Add(pbZemin);
            Controls.Add(pbBoruAlt2);
            Controls.Add(pbBoruUst2);
            Controls.Add(pbBoruAlt1);
            Controls.Add(pbBoruUst1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Flappy Bird - YMH 219";
            KeyDown += Form1_KeyDown;
            KeyUp += Form1_KeyUp;
            ((System.ComponentModel.ISupportInitialize)pbBoruUst1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbBoruAlt1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbBoruUst2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbBoruAlt2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbZemin).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbKus).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbBoruUst1;
        private PictureBox pbBoruAlt1;
        private PictureBox pbBoruUst2;
        private PictureBox pbBoruAlt2;
        private PictureBox pbZemin;
        private PictureBox pbKus;
        private Label lblSkor;
        private Label lblDurum;
        private Button btnYenidenBaslat;
        private System.Windows.Forms.Timer tmrOyun;
    }
}
