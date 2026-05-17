using System;
using System.Collections.Generic;
using System.IO;

namespace HastaneYonetimSistemi
{
    class HastaneYonetimi
    {
        private List<Kisi> kisiler = new List<Kisi>();
        private string dosyaYolu = "hastane_veri.txt";

        public HastaneYonetimi()
        {
            VerileriDosyadanOku();
        }

        public void KisiEkle(Kisi k)
        {
            if (k.TcNo.Length != 11)
            {
                throw new GecersizTcException();
            }

            kisiler.Add(k);
            VerileriDosyayaKaydet();
            Console.WriteLine("✓ Kayıt başarıyla eklendi ve dosyaya yazıldı.");
        }

        public void KisileriListele()
        {
            Console.WriteLine("\n--- HASTANE KAYIT LISTESI ---");
            if (kisiler.Count == 0)
            {
                Console.WriteLine("Sistemde kayıtlı hiç kimse yok.");
                return;
            }

            foreach (var k in kisiler)
            {
                k.KartYazdir();
            }
        }

        public void KisiSil(string tcNo)
        {
            Kisi silinecek = kisiler.Find(x => x.TcNo == tcNo);
            if (silinecek != null)
            {
                kisiler.Remove(silinecek);
                VerileriDosyayaKaydet();
                Console.WriteLine("✓ Kayıt sistemden silindi.");
            }
            else
            {
                Console.WriteLine("X Belirtilen TC numarasına ait kayıt bulunamadı.");
            }
        }

        private void VerileriDosyayaKaydet()
        {
            using (StreamWriter sw = new StreamWriter(dosyaYolu))
            {
                foreach (var k in kisiler)
                {
                    if (k is Doktor d)
                        sw.WriteLine($"Doktor|{d.Ad}|{d.TcNo}|{d.UzmanlikAlani}");
                    else if (k is Hasta h)
                        sw.WriteLine($"Hasta|{h.Ad}|{h.TcNo}|{h.Sikayet}");
                }
            }
        }

        private void VerileriDosyadanOku()
        {
            if (!File.Exists(dosyaYolu)) return;

            string[] satirlar = File.ReadAllLines(dosyaYolu);
            foreach (var satir in satirlar)
            {
                string[] parcalar = satir.Split('|');
                if (parcalar[0] == "Doktor")
                    kisiler.Add(new Doktor(parcalar[1], parcalar[2], parcalar[3]));
                else if (parcalar[0] == "Hasta")
                    kisiler.Add(new Hasta(parcalar[1], parcalar[2], parcalar[3]));
            }
        }
    }
}