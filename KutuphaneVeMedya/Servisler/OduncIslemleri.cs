using System;
using KutuphaneVeMedya;
using KutuphaneVeMedya.Hatalar;

namespace KutuphaneVeMedya.Servisler
{
    public class OduncIslemleri
    {
        // 1. ÖDÜNÇ VERME
        public void OduncVer(Uye uye, Materyal materyal)
        {
            if (uye == null)
                throw new GecersizIslemException("Üye bilgisi boş olamaz.");

            if (materyal == null)
                throw new GecersizIslemException("Materyal bilgisi boş olamaz.");

            if (materyal.Durum == MateryalDurumu.OduncVerildi)
                throw new GecersizIslemException($"'{materyal.Baslik}' zaten ödünç verilmiş.");

            if (uye.ElindekiMateryaller.Count >= 3)
            throw new GecersizIslemException(
                "Bir üye en fazla 3 materyal ödünç alabilir.");
            


            materyal.Durum = MateryalDurumu.OduncVerildi;
            materyal.OduncAlan = uye;
            materyal.OduncTarihi = DateTime.Now;
            uye.MateryalEkle(materyal);

            Console.WriteLine($"'{materyal.Baslik}' adlı materyal, {uye.AdSoyad} adlı üyeye ödünç verildi.");
            Console.WriteLine($"Son iade tarihi: {materyal.IadeTarihi:dd.MM.yyyy}");
        }

        // 2. İADE ALMA
        public void IadeAl(Uye uye, Materyal materyal)
        {
            if (uye == null)
                throw new GecersizIslemException("Üye bilgisi boş olamaz.");

            if (materyal == null)
                throw new GecersizIslemException("Materyal bilgisi boş olamaz.");

            if (materyal.Durum == MateryalDurumu.Rafta)
                throw new GecersizIslemException($"'{materyal.Baslik}' zaten rafta görünüyor.");

            if (materyal.OduncAlan != null && materyal.OduncAlan.Id != uye.Id)
                throw new GecersizIslemException($"'{materyal.Baslik}' adlı materyal {uye.AdSoyad} üzerine kayıtlı değil.");

            // İade sırasında gecikme ve ceza kontrolü
            if (GecikmeKontrolEt(materyal))
            {
                decimal ceza = GecikmeCezasiHesapla(materyal);
                Console.WriteLine($"Uyarı: '{materyal.Baslik}' gecikmeli iade edildi! Gecikme cezası: {ceza} TL");
            }
            else
            {
                Console.WriteLine($"'{materyal.Baslik}' zamanında iade edildi.");
            }

            materyal.Durum = MateryalDurumu.Rafta;
            materyal.OduncAlan = null;
            materyal.OduncTarihi = null;
            uye.MateryalCikar(materyal);
        }

        // 3. GECİKME KONTROLÜ
        public bool GecikmeKontrolEt(Materyal materyal)
        {
            if (materyal == null)
                throw new GecersizIslemException("Materyal bilgisi boş olamaz.");

            return materyal.GeciktiMi();
        }

        // 4. GECİKME CEZASI HESAPLAMA
        public decimal GecikmeCezasiHesapla(Materyal materyal)
        {
            if (materyal == null)
                throw new GecersizIslemException("Materyal bilgisi boş olamaz.");

            return materyal.GecikmeCezasi();
        }
    }
}