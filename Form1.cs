using System;
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_FlappyBird
{
    public partial class Form1 : Form
    {
        private OyunYonetimi oyun;
        private const int BORU_BOSLUGU = 160;

        public Form1()
        {
            InitializeComponent();
            oyun = new OyunYonetimi();
        }

        private void tmrOyun_Tick(object sender, EventArgs e)
        {
            if (oyun.OyunBittiMi) return;

            // Kuþa yer çekimi uygula
            pbKus.Top += oyun.Yercekimi;

            // Borularý sola doðru hareket ettir
            pbBoruUst1.Left -= oyun.BoruHizi;
            pbBoruAlt1.Left -= oyun.BoruHizi;
            pbBoruUst2.Left -= oyun.BoruHizi;
            pbBoruAlt2.Left -= oyun.BoruHizi;

            // 1. Boru ekran dýþýna çýktýysa saðdan yeniden getir
            if (pbBoruUst1.Right < 0)
            {
                int yeniUstYukseklik = oyun.YeniBoruYuksekligiUret();
                pbBoruUst1.Height = yeniUstYukseklik;
                pbBoruUst1.Left = 520;

                pbBoruAlt1.Top = yeniUstYukseklik + BORU_BOSLUGU;
                pbBoruAlt1.Height = pbZemin.Top - pbBoruAlt1.Top;
                pbBoruAlt1.Left = 520;

                oyun.Boru1GecildiMi = false;
            }

            // 2. Boru ekran dýþýna çýktýysa saðdan yeniden getir
            if (pbBoruUst2.Right < 0)
            {
                int yeniUstYukseklik = oyun.YeniBoruYuksekligiUret();
                pbBoruUst2.Height = yeniUstYukseklik;
                pbBoruUst2.Left = 520;

                pbBoruAlt2.Top = yeniUstYukseklik + BORU_BOSLUGU;
                pbBoruAlt2.Height = pbZemin.Top - pbBoruAlt2.Top;
                pbBoruAlt2.Left = 520;

                oyun.Boru2GecildiMi = false;
            }

            // Skor kontrolü
            if (!oyun.Boru1GecildiMi && pbBoruUst1.Right < pbKus.Left)
            {
                oyun.Boru1GecildiMi = true;
                oyun.SkorArtir();
                lblSkor.Text = "Skor: " + oyun.Skor;
            }

            if (!oyun.Boru2GecildiMi && pbBoruUst2.Right < pbKus.Left)
            {
                oyun.Boru2GecildiMi = true;
                oyun.SkorArtir();
                lblSkor.Text = "Skor: " + oyun.Skor;
            }

            // Çarpýþma kontrolü (Borular, zemin veya tavan)
            if (pbKus.Bounds.IntersectsWith(pbBoruUst1.Bounds) ||
                pbKus.Bounds.IntersectsWith(pbBoruAlt1.Bounds) ||
                pbKus.Bounds.IntersectsWith(pbBoruUst2.Bounds) ||
                pbKus.Bounds.IntersectsWith(pbBoruAlt2.Bounds) ||
                pbKus.Bounds.IntersectsWith(pbZemin.Bounds) ||
                pbKus.Top < 0)
            {
                OyunuBitir();
            }
        }

        private void OyunuBitir()
        {
            tmrOyun.Stop();
            oyun.OyunuBitir();
            lblDurum.Visible = true;
            btnYenidenBaslat.Visible = true;
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space && !oyun.OyunBittiMi)
            {
                oyun.Yercekimi = -12;
            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space && !oyun.OyunBittiMi)
            {
                oyun.Yercekimi = 8;
            }
        }

        private void btnYenidenBaslat_Click(object sender, EventArgs e)
        {
            oyun.OyunuSifirla();
            lblSkor.Text = "Skor: 0";
            lblDurum.Visible = false;
            btnYenidenBaslat.Visible = false;

            // Kuþu ve borularý baþlangýç konumuna al
            pbKus.Location = new Point(80, 250);

            pbBoruUst1.Height = 200;
            pbBoruUst1.Location = new Point(350, 0);
            pbBoruAlt1.Height = 220;
            pbBoruAlt1.Location = new Point(350, 380);

            pbBoruUst2.Height = 150;
            pbBoruUst2.Location = new Point(600, 0);
            pbBoruAlt2.Height = 270;
            pbBoruAlt2.Location = new Point(600, 330);

            tmrOyun.Start();
        }
    }
}