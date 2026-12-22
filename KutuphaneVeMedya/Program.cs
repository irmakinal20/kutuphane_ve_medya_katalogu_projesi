using System;
using System.Linq;
using KutuphaneVeMedya.Servisler;

namespace KutuphaneVeMedya
{
    internal class Program
    {
        static Kutuphane kutuphane = new Kutuphane();
        static OduncIslemleri oduncIslemleri = new OduncIslemleri();

        static void Main(string[] args)
        {
            int secim;

            do
            {
                Console.WriteLine("\n================================");
                Console.WriteLine(" KÜTÜPHANE VE MEDYA KATALOĞU");
                Console.WriteLine("================================");
                Console.WriteLine("1. Kitap Ekle");
                Console.WriteLine("2. Dergi Ekle");
                Console.WriteLine("3. DVD Ekle");
                Console.WriteLine("4. Üye Ekle");
                Console.WriteLine("5. Materyalleri Listele");
                Console.WriteLine("6. Materyal Ara");
                Console.WriteLine("7. Üyeleri Listele");
                Console.WriteLine("8. Ödünç Ver");
                Console.WriteLine("9. İade Al");
                Console.WriteLine("10. Gecikme Cezası Görüntüle");
                Console.WriteLine("0. Çıkış");
                Console.Write("\nSeçiminiz: ");

                string giris = Console.ReadLine() ?? "";

              if (!int.TryParse(giris.Trim(), out secim))
              {
                Console.WriteLine("Lütfen geçerli bir sayı girin.");
                 continue;
              }

                try
                {
                    switch (secim)
                    {
                        case 1:
                            KitapEkle();
                            break;

                        case 2:
                            DergiEkle();
                            break;

                        case 3:
                            DvdEkle();
                            break;

                        case 4:
                            UyeEkle();
                            break;

                        case 5:
                            MateryalleriListele();
                            break;

                        case 6:
                            MateryalAra();
                            break;

                        case 7:
                            UyeleriListele();
                            break;

                        case 8:
                            OduncVer();
                            break;

                        case 9:
                            IadeAl();
                            break;

                        case 10:
                            GecikmeCezasiGoster();
                            break;

                        case 0:
                            Console.WriteLine("Programdan çıkılıyor...");
                            break;

                        default:
                            Console.WriteLine("Geçersiz seçim!");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("HATA: " + ex.Message);
                }

            } while (secim != 0);
        }

        // SAYI OKUMA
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

        // METİN OKUMA
        static string MetinOku(string mesaj)
        {
            while (true)
            {
                Console.Write(mesaj);
                string metin = Console.ReadLine() ?? "";

                if (!string.IsNullOrWhiteSpace(metin))
                    return metin.Trim();

                Console.WriteLine("Bu alan boş bırakılamaz.");
            }
        }

        // KİTAP EKLEME
        static void KitapEkle()
        {
            string baslik = MetinOku("Kitap başlığı: ");
            int yil = SayiOku("Yayın yılı: ");
            string yazar = MetinOku("Yazar: ");
            int sayfa = SayiOku("Sayfa sayısı: ");

            Kitap kitap = new Kitap(baslik, yil, yazar, sayfa);

            kutuphane.MateryalEkle(kitap);

            Console.WriteLine("Kitap başarıyla eklendi.");
            Console.WriteLine(kitap);
        }

        // DERGİ EKLEME
        static void DergiEkle()
        {
            string baslik = MetinOku("Dergi başlığı: ");
            int yil = SayiOku("Yayın yılı: ");
            int sayiNo = SayiOku("Sayı numarası: ");

            Dergi dergi = new Dergi(baslik, yil, sayiNo);

            kutuphane.MateryalEkle(dergi);

            Console.WriteLine("Dergi başarıyla eklendi.");
            Console.WriteLine(dergi);
        }

        // DVD EKLEME
        static void DvdEkle()
        {
            string baslik = MetinOku("DVD başlığı: ");
            int yil = SayiOku("Yayın yılı: ");
            int sure = SayiOku("DVD süresi (dakika): ");

            Dvd dvd = new Dvd(baslik, yil, sure);

            kutuphane.MateryalEkle(dvd);

            Console.WriteLine("DVD başarıyla eklendi.");
            Console.WriteLine(dvd);
        }

        // ÜYE EKLEME
        static void UyeEkle()
        {
            string ad = MetinOku("Üye adı soyadı: ");
            string telefon = MetinOku("Telefon: ");

            Uye uye = new Uye(ad, telefon);

            kutuphane.UyeEkle(uye);

            Console.WriteLine("Üye başarıyla eklendi.");
            Console.WriteLine(uye);
        }

        // MATERYALLERİ LİSTELEME
        static void MateryalleriListele()
        {
            if (kutuphane.Materyaller.Count == 0)
            {
                Console.WriteLine("Kayıtlı materyal bulunmuyor.");
                return;
            }

            Console.WriteLine("\n--- MATERYALLER ---");

            foreach (Materyal materyal in kutuphane.Materyaller)
            {
                Console.WriteLine(materyal);
            }
        }

        // MATERYAL ARAMA
        static void MateryalAra()
        {
            string aranan = MetinOku("Aranacak materyal başlığı: ");

            var sonuclar = kutuphane.MateryalAra(aranan);

            if (sonuclar.Count == 0)
            {
                Console.WriteLine("Materyal bulunamadı.");
                return;
            }

            foreach (Materyal materyal in sonuclar)
            {
                Console.WriteLine(materyal);
            }
        }

        // ÜYELERİ LİSTELEME
        static void UyeleriListele()
        {
            if (kutuphane.Uyeler.Count == 0)
            {
                Console.WriteLine("Kayıtlı üye bulunmuyor.");
                return;
            }

            Console.WriteLine("\n--- ÜYELER ---");

            foreach (Uye uye in kutuphane.Uyeler)
            {
                Console.WriteLine(uye);
            }
        }

        // ÖDÜNÇ VERME
        static void OduncVer()
        {
            UyeleriListele();

            int uyeId = SayiOku("Üye ID: ");

            Uye uye = kutuphane.Uyeler
                .FirstOrDefault(u => u.Id == uyeId);

            if (uye == null)
            {
                Console.WriteLine("Üye bulunamadı.");
                return;
            }

            MateryalleriListele();

            int materyalId = SayiOku("Materyal ID: ");

            Materyal materyal = kutuphane.Materyaller
                .FirstOrDefault(m => m.Id == materyalId);

            if (materyal == null)
            {
                Console.WriteLine("Materyal bulunamadı.");
                return;
            }

            oduncIslemleri.OduncVer(uye, materyal);
        }

        // İADE ALMA
        static void IadeAl()
        {
            UyeleriListele();

            int uyeId = SayiOku("Üye ID: ");

            Uye uye = kutuphane.Uyeler
                .FirstOrDefault(u => u.Id == uyeId);

            if (uye == null)
            {
                Console.WriteLine("Üye bulunamadı.");
                return;
            }

            if (uye.ElindekiMateryaller.Count == 0)
            {
                Console.WriteLine("Bu üyenin ödünç aldığı materyal bulunmuyor.");
                return;
            }

            Console.WriteLine("\nÜyenin elindeki materyaller:");

            foreach (Materyal materyal in uye.ElindekiMateryaller)
            {
                Console.WriteLine(materyal);
            }

            int materyalId = SayiOku("İade edilecek materyalin ID'si: ");

            Materyal secilen = uye.ElindekiMateryaller
                .FirstOrDefault(m => m.Id == materyalId);

            if (secilen == null)
            {
                Console.WriteLine("Bu materyal üyenin üzerinde kayıtlı değil.");
                return;
            }

            oduncIslemleri.IadeAl(uye, secilen);
        }

        // GECİKME CEZASI GÖRÜNTÜLEME
        static void GecikmeCezasiGoster()
        {
            MateryalleriListele();

            int id = SayiOku("Materyal ID: ");

            Materyal materyal = kutuphane.Materyaller
                .FirstOrDefault(m => m.Id == id);

            if (materyal == null)
            {
                Console.WriteLine("Materyal bulunamadı.");
                return;
            }

            decimal ceza = oduncIslemleri.GecikmeCezasiHesapla(materyal);

            Console.WriteLine("Gecikme cezası: " + ceza + " TL");
        }
    }
}
