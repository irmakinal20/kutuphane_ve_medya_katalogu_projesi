
using System;
using KutuphaneVeMedya.Arayuzler;
using KutuphaneVeMedya.Hatalar;

namespace KutuphaneVeMedya
{
    public abstract class Materyal : IAranabilir
    {
        private static int sayac = 1;

        private int id;
        private string baslik = string.Empty;
        private int yayinYili;
        private MateryalDurumu durum;
        private Uye? oduncAlan;
        private DateTime? oduncTarihi;

        public int Id => id;

        public string Baslik
        {
            get => baslik;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new GecersizIslemException(
                        "Materyal başlığı boş olamaz.");

                baslik = value.Trim();
            }
        }

        public int YayinYili
        {
            get => yayinYili;
            set
            {
                if (value <= 0 || value > DateTime.Now.Year)
                    throw new GecersizIslemException(
                        "Geçersiz yayın yılı.");

                yayinYili = value;
            }
        }

        public MateryalDurumu Durum
        {
            get => durum;
            set => durum = value;
        }

        public Uye? OduncAlan
        {
            get => oduncAlan;
            set => oduncAlan = value;
        }

        public DateTime? OduncTarihi
        {
            get => oduncTarihi;
            set => oduncTarihi = value;
        }

        public DateTime? IadeTarihi =>
            OduncTarihi?.AddDays(OduncSuresiGun());

        protected Materyal(string baslik, int yayinYili)
        {
            id = sayac++;
            Baslik = baslik;
            YayinYili = yayinYili;
            durum = MateryalDurumu.Rafta;
            oduncAlan = null;
            oduncTarihi = null;
        }

        // Soyut metot
        public abstract int OduncSuresiGun();

        // GECİKME KONTROLÜ
        public bool GeciktiMi()
        {
            return Durum == MateryalDurumu.OduncVerildi
                && IadeTarihi.HasValue
                && DateTime.Now.Date > IadeTarihi.Value.Date;
        }

        // GECİKME CEZASI
        public decimal GecikmeCezasi()
        {
            if (!GeciktiMi() || !IadeTarihi.HasValue)
                return 0;

            int gecikenGun =
                (DateTime.Now.Date - IadeTarihi.Value.Date).Days;

            return gecikenGun * 5m;
        }

        // GECİKEN GÜN SAYISI
        public int GecikenGunSayisi()
        {
            if (!GeciktiMi() || !IadeTarihi.HasValue)
                return 0;

            return (
                DateTime.Now.Date - IadeTarihi.Value.Date
            ).Days;
        }

        // ARAMA
        public bool Eslesir(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
                return false;

            return Baslik.Contains(
                metin,
                StringComparison.OrdinalIgnoreCase);
        }

        // NESNEYİ YAZDIRMA
        public override string ToString()
        {
            return $"ID: {Id} | Başlık: {Baslik} | " +
                   $"Yayın Yılı: {YayinYili} | Durum: {Durum}";
        }
    }
}
