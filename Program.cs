using System;

namespace HastaneYonetimSistemi
{
    class Program
    {
        static void Main(string[] args)
        {
            HastaneYonetimi yonetim = new HastaneYonetimi();
            bool calisiyor = true;

            while (calisiyor)
            {
                Console.WriteLine("\n=== HASTANE YÖNETİM SİSTEMİ ===");
                Console.WriteLine("1 - Doktor Ekle");
                Console.WriteLine("2 - Hasta Ekle");
                Console.WriteLine("3 - Tüm Kayıtları Listele");
                Console.WriteLine("4 - Kayıt Sil (TC ile)");
                Console.WriteLine("5 - Çıkış");
                Console.Write("Seçiminiz: ");
                string secim = Console.ReadLine();

                try
                {
                    switch (secim)
                    {
                        case "1":
                            Console.Write("Doktor Adı: "); string dAd = Console.ReadLine();
                            Console.Write("TC No: "); string dTc = Console.ReadLine();
                            Console.Write("Uzmanlık Alanı: "); string dUzmanlik = Console.ReadLine();
                            yonetim.KisiEkle(new Doktor(dAd, dTc, dUzmanlik));
                            break;

                        case "2":
                            Console.Write("Hasta Adı: "); string hAd = Console.ReadLine();
                            Console.Write("TC No: "); string hTc = Console.ReadLine();
                            Console.Write("Şikayeti: "); string hSikayet = Console.ReadLine();
                            yonetim.KisiEkle(new Hasta(hAd, hTc, hSikayet));
                            break;

                        case "3":
                            yonetim.KisileriListele();
                            break;

                        case "4":
                            Console.Write("Silinecek TC No: "); string silTc = Console.ReadLine();
                            yonetim.KisiSil(silTc);
                            break;

                        case "5":
                            calisiyor = false;
                            Console.WriteLine("Sistemden çıkılıyor... Başarılar!");
                            break;

                        default:
                            Console.WriteLine("Geçersiz seçim, tekrar deneyin.");
                            break;
                    }
                }
                catch (GecersizTcException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ex.Message);
                    Console.ResetColor();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Beklenmedik bir hata oluştu: {ex.Message}");
                }
            }
        }
    }
}
