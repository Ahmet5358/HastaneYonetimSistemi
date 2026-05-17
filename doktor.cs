using System;

namespace HastaneYonetimSistemi
{
    class Doktor : Kisi
    {
        public string UzmanlikAlani { get; set; }

        public Doktor(string ad, string tcNo, string uzmanlik) : base(ad, tcNo)
        {
            this.UzmanlikAlani = uzmanlik;
        }

        public override void KartYazdir()
        {
            Console.WriteLine($"[DOKTOR] Ad: {Ad} | TC: {TcNo} | Uzmanlık: {UzmanlikAlani}");
        }
    }
}