
using System;
using KutuphaneVeMedya.Hatalar;

namespace KutuphaneVeMedya
{
    class Program
    {
        static Kutuphane kutuphane = new Kutuphane();

        static void Main(string[] args)
        {
            try
            {
                kutuphane.OrnekVerileriEkle();
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine(ex.Message);
            }

            bool devam = true;

            while (devam)
            {
                Console.WriteLine("\n================================");
                Console.WriteLine(" KÜTÜPHANE VE MEDYA KATALOĞU");
                Console.WriteLine("================================");
                Console.WriteLine("1. Üye Ekle");
                Console.WriteLine("2. Materyal Ekle");
                Console.WriteLine("3. Tümünü Listele");
                Console.WriteLine("4. Ara");
                Console.WriteLine("5. Ödünç Ver");
                Console.WriteLine("6. İade Al");
                Console.WriteLine("7. Gecikme Raporu");
                Console.WriteLine("0. Çıkış");

                int secim = SayiOku("Seçiminiz: ");

                try
                {
                    switch (secim)
                    {
                        case 1:
                            UyeEkle();
                            break;

                        case 2:
                            MateryalEkle();
                            break;

                        case 3:
                            TumunuListele();
                            break;

                        case 4:
                            Ara();
                            break;

                        case 5:
                            OduncVer();
                            break;

                        case 6:
                            IadeAl();
                            break;

                        case 7:
                            GecikmeRaporu();
                            break;

                        case 0:
                            devam = false;
                            Console.WriteLine("Programdan çıkılıyor...");
                            break;

                        default:
                            Console.WriteLine("Geçersiz seçim.");
                            break;
                    }
                }
                catch (GecersizIslemException ex)
                {
                    Console.WriteLine("İşlem hatası: " + ex.Message);
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine("Geçersiz bilgi: " + ex.Message);
                }
            }
        }

        static int SayiOku(string mesaj)
        {
            int sayi;

            while (true)
            {
                Console.Write(mesaj);

                if (int.TryParse(Console.ReadLine(), out sayi))
                    return sayi;

                Console.WriteLine("Lütfen geçerli bir sayı girin.");
            }
        }

        static void UyeEkle()
        {
            Console.Write("Ad Soyad: ");
            string ad = Console.ReadLine() ?? "";

            Console.Write("Telefon: ");
            string telefon = Console.ReadLine() ?? "";

            Uye uye = new Uye(ad, telefon);
            kutuphane.UyeEkle(uye);

            Console.WriteLine("Üye eklendi. ID: " + uye.Id);
        }

        static void MateryalEkle()
        {
            Console.WriteLine("\n1. Kitap");
            Console.WriteLine("2. Dergi");
            Console.WriteLine("3. DVD");

            int tur = SayiOku("Materyal türü: ");

            Console.Write("Başlık: ");
            string baslik = Console.ReadLine() ?? "";

            int yil = SayiOku("Yayın yılı: ");

            Materyal materyal;

            switch (tur)
            {
                case 1:
                    Console.Write("Yazar: ");
                    string yazar = Console.ReadLine() ?? "";

                    int sayfa = SayiOku("Sayfa sayısı: ");

                    materyal = new Kitap(baslik, yil, yazar, sayfa);
                    break;

                case 2:
                    int sayiNo = SayiOku("Sayı numarası: ");

                    materyal = new Dergi(baslik, yil, sayiNo);
                    break;

                case 3:
                    int sure = SayiOku("Süre (dakika): ");

                    materyal = new Dvd(baslik, yil, sure);
                    break;

                default:
                    Console.WriteLine("Geçersiz materyal türü.");
                    return;
            }

            kutuphane.MateryalEkle(materyal);

            Console.WriteLine("Materyal eklendi. ID: " + materyal.Id);
        }

        static void TumunuListele()
        {
            Console.WriteLine("\n--- MATERYALLER ---");

            foreach (Materyal materyal in kutuphane.Materyaller)
                Console.WriteLine(materyal);

            Console.WriteLine("\n--- ÜYELER ---");

            foreach (Uye uye in kutuphane.Uyeler)
                Console.WriteLine(uye);
        }

        static void Ara()
        {
            Console.Write("Aranacak kelime: ");
            string metin = Console.ReadLine() ?? "";

            var sonuclar = kutuphane.Ara(metin);

            if (sonuclar.Count == 0)
            {
                Console.WriteLine("Sonuç bulunamadı.");
                return;
            }

            foreach (object sonuc in sonuclar)
                Console.WriteLine(sonuc);
        }

        static void OduncVer()
        {
            int materyalId = SayiOku("Materyal ID: ");
            int uyeId = SayiOku("Üye ID: ");

            kutuphane.OduncVer(materyalId, uyeId);

            Console.WriteLine("Materyal ödünç verildi.");
        }

        static void IadeAl()
        {
            int materyalId = SayiOku("İade edilecek materyal ID: ");

            decimal ceza = kutuphane.IadeAl(materyalId);

            Console.WriteLine("Materyal iade alındı.");
            Console.WriteLine("Gecikme cezası: " + ceza + " TL");
        }

        static void GecikmeRaporu()
        {
            var gecikenler = kutuphane.GecikmisleriGetir();

            Console.WriteLine("\n--- GECİKME RAPORU ---");

            if (gecikenler.Count == 0)
            {
                Console.WriteLine("Gecikmiş materyal bulunmuyor.");
                return;
            }

            foreach (Materyal materyal in gecikenler)
            {
                Console.WriteLine("----------------------------");
                Console.WriteLine("Tür: " + materyal.GetType().Name);
                Console.WriteLine("Başlık: " + materyal.Baslik);
                Console.WriteLine("Üye: " + materyal.OduncAlan?.AdSoyad);
                Console.WriteLine("Geciken gün: " + materyal.GecikenGunSayisi());
                Console.WriteLine("Ceza: " + materyal.GecikmeCezasi() + " TL");
            }
        }
    }
}
