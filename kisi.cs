using System;

namespace HastaneYonetimSistemi
{
    abstract class Kisi
    {
        private string ad;
        private string tcNo;

        public string Ad { get => ad; set => ad = value; }
        public string TcNo { get => tcNo; set => tcNo = value; }

        public Kisi(string ad, string tcNo)
        {
            this.ad = ad;
            this.tcNo = tcNo;
        }

        public abstract void KartYazdir();
    }
}