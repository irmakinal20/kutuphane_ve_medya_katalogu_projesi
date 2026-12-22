using System;
using KutuphaneVeMedya.Hatalar;

namespace KutuphaneVeMedya
{
    class Program
    {
        static Kutuphane kutuphane = new Kutuphane();

        static void Main(string[] args)
        {
            OrnekVerileriEkle();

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
                Console.Write("Seçiminiz: ");

                string secim = Console.ReadLine() ?? "";

                try
                {
                    switch (secim)
                    {
                        case "1":
                            UyeEkle();
                            break;

                        case "2":
                            MateryalEkle();
                            break;

                        case "3":
                            TumunuListele();
                            break;

                        case "4":
                            Ara();
                            break;

                        case "5":
                            OduncVer();
                            break;

                        case "6":
                            IadeAl();
                            break;

                        case "7":
                            GecikmeRaporu();
                            break;

                        case "0":
                            devam = false;
                            Console.WriteLine("Programdan çıkılıyor...");
                            break;

                        default:
                            Console.WriteLine("Geçersiz seçim yaptınız.");
                            break;
                    }
                }
                catch (GecersizIslemException ex)
                {
                    Console.WriteLine("İşlem gerçekleştirilemedi: " + ex.Message);
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine("Geçersiz bilgi: " + ex.Message);
                }
                catch (FormatException)
                {
                    Console.WriteLine("Lütfen geçerli bir sayı girin.");
                }
            }
        }

        static void OrnekVerileriEkle()
        {
            Uye uye1 = new Uye("Ahmet Yılmaz", "05551112233");
            Uye uye2 = new Uye("Ayşe Demir", "05554445566");

            kutuphane.UyeEkle(uye1);
            kutuphane.UyeEkle(uye2);

            Kitap kitap = new Kitap("Suç ve Ceza", 1866, "Dostoyevski", 687);
            Dergi dergi = new Dergi("Bilim Çocuk", 2024, 15);
            Dvd dvd = new Dvd("Doğa Belgeseli", 2023, 90);

            kutuphane.MateryalEkle(kitap);
            kutuphane.MateryalEkle(dergi);
            kutuphane.MateryalEkle(dvd);

            // Gecikme raporunda örnek gösterebilmek için geçmiş tarihli ödünç.
            kutuphane.OduncVer(kitap.Id, uye1.Id, DateTime.Now.AddDays(-50));
        }

        static void UyeEkle()
        {
            Console.Write("Ad Soyad: ");
            string ad = Console.ReadLine() ?? "";

            Console.Write("Telefon: ");
            string telefon = Console.ReadLine() ?? "";

            Uye uye = new Uye(ad, telefon);
            kutuphane.UyeEkle(uye);

            Console.WriteLine("Üye başarıyla eklendi. Üye ID: " + uye.Id);
        }

        static void MateryalEkle()
        {
            Console.WriteLine("\n1. Kitap");
            Console.WriteLine("2. Dergi");
            Console.WriteLine("3. DVD");
            Console.Write("Materyal türü: ");

            string tur = Console.ReadLine() ?? "";

            Console.Write("Başlık: ");
            string baslik = Console.ReadLine() ?? "";

            Console.Write("Yayın yılı: ");
            int yil = int.Parse(Console.ReadLine() ?? "");

            Materyal materyal;

            switch (tur)
            {
                case "1":
                    Console.Write("Yazar: ");
                    string yazar = Console.ReadLine() ?? "";

                    Console.Write("Sayfa sayısı: ");
                    int sayfa = int.Parse(Console.ReadLine() ?? "");

                    materyal = new Kitap(baslik, yil, yazar, sayfa);
                    break;

                case "2":
                    Console.Write("Sayı numarası: ");
                    int sayiNo = int.Parse(Console.ReadLine() ?? "");

                    materyal = new Dergi(baslik, yil, sayiNo);
                    break;

                case "3":
                    Console.Write("Süre (dakika): ");
                    int sure = int.Parse(Console.ReadLine() ?? "");

                    materyal = new Dvd(baslik, yil, sure);
                    break;

                default:
                    Console.WriteLine("Geçersiz materyal türü.");
                    return;
            }

            kutuphane.MateryalEkle(materyal);
            Console.WriteLine("Materyal eklendi. Materyal ID: " + materyal.Id);
        }

        static void TumunuListele()
        {
            Console.WriteLine("\n--- MATERYALLER ---");

            if (kutuphane.Materyaller.Count == 0)
                Console.WriteLine("Kayıtlı materyal bulunmuyor.");

            foreach (Materyal materyal in kutuphane.Materyaller)
                Console.WriteLine(materyal);

            Console.WriteLine("\n--- ÜYELER ---");

            if (kutuphane.Uyeler.Count == 0)
                Console.WriteLine("Kayıtlı üye bulunmuyor.");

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
                Console.WriteLine("Aramayla eşleşen kayıt bulunamadı.");
                return;
            }

            foreach (object sonuc in sonuclar)
                Console.WriteLine(sonuc);
        }

        static void OduncVer()
        {
            Console.Write("Materyal ID: ");
            int materyalId = int.Parse(Console.ReadLine() ?? "");

            Console.Write("Üye ID: ");
            int uyeId = int.Parse(Console.ReadLine() ?? "");

            kutuphane.OduncVer(materyalId, uyeId);

            Console.WriteLine("Materyal başarıyla ödünç verildi.");
        }

        static void IadeAl()
        {
            Console.Write("İade edilecek materyalin ID'si: ");
            int materyalId = int.Parse(Console.ReadLine() ?? "");

            decimal ceza = kutuphane.IadeAl(materyalId);

            Console.WriteLine("Materyal başarıyla iade alındı.");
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
                int gecikenGun =
                    (DateTime.Now.Date - materyal.IadeTarihi!.Value.Date).Days;

                Console.WriteLine("--------------------------------");
                Console.WriteLine("Tür: " + materyal.GetType().Name);
                Console.WriteLine("Başlık: " + materyal.Baslik);
                Console.WriteLine("Üye: " + materyal.OduncAlan?.AdSoyad);
                Console.WriteLine("Geciken gün: " + gecikenGun);
                Console.WriteLine("Ceza: " + materyal.GecikmeCezasi() + " TL");
            }
        }
    }
}