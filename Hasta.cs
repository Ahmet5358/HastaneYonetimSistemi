using System;

namespace HastaneYonetimSistemi
{
    class Hasta : Kisi
    {
        public string Sikayet { get; set; }

        public Hasta(string ad, string tcNo, string sikayet) : base(ad, tcNo)
        {
            this.Sikayet = sikayet;
        }

        public override void KartYazdir()
        {
            Console.WriteLine($"[HASTA]  Ad: {Ad} | TC: {TcNo} | Şikayet: {Sikayet}");
        }
    }
}