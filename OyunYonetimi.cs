using System;

namespace YMH219_FlappyBird
{
    public class OyunYonetimi
    {
        public int BoruHizi { get; set; }
        public int Yercekimi { get; set; }
        public int Skor { get; private set; }
        public bool OyunBittiMi { get; private set; }
        public bool Boru1GecildiMi { get; set; }
        public bool Boru2GecildiMi { get; set; }

        private Random rastgele;

        public OyunYonetimi()
        {
            rastgele = new Random();
            OyunuSifirla();
        }

        public void OyunuSifirla()
        {
            BoruHizi = 6;
            Yercekimi = 8;
            Skor = 0;
            OyunBittiMi = false;
            Boru1GecildiMi = false;
            Boru2GecildiMi = false;
        }

        public void SkorArtir()
        {
            Skor++;
            // Her 5 skorda bir oyun hafifçe hızlansın
            if (Skor % 5 == 0)
            {
                BoruHizi++;
            }
        }

        public void OyunuBitir()
        {
            OyunBittiMi = true;
        }

        public int YeniBoruYuksekligiUret()
        {
            return rastgele.Next(80, 280);
        }
    }
}