using System;
using KutuphaneVeMedya.Arayuzler;

namespace KutuphaneVeMedya
{
    public abstract class Materyal : IAranabilir
    {
        private static int sayac = 0;

        private int id;
        private string baslik = string.Empty;
        private int yayinYili;
        private MateryalDurumu durum;
        private Uye? oduncAlan = null;
        private DateTime? oduncTarihi;

        public int Id
        {
            get { return id; }
        }

        public string Baslik
        {
            get { return baslik; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Başlık boş olamaz.");

                baslik = value;
            }
        }

        public int YayinYili
        {
            get { return yayinYili; }
            set
            {
                if (value > DateTime.Now.Year)
                    throw new ArgumentException("Yayın yılı gelecekte olamaz.");

                yayinYili = value;
            }
        }

        public MateryalDurumu Durum
        {
            get { return durum; }
            set { durum = value; }
        }

        public Uye? OduncAlan
        {
            get { return oduncAlan; }
            set { oduncAlan = value; }
        }

        public DateTime? OduncTarihi
        {
            get { return oduncTarihi; }
            set { oduncTarihi = value; }
        }

        public DateTime? IadeTarihi
        {
            get
            {
                if (OduncTarihi == null)
                    return null;

                return OduncTarihi.Value.AddDays(OduncSuresiGun());
            }
        }

        protected Materyal(string baslik, int yayinYili)
        {
            id = ++sayac;
            Baslik = baslik;
            YayinYili = yayinYili;
            Durum = MateryalDurumu.Rafta;
            OduncAlan = null;
            OduncTarihi = null;
        }

        public abstract int OduncSuresiGun();

        public bool GeciktiMi()
        {
            return Durum == MateryalDurumu.OduncVerildi
                && IadeTarihi.HasValue
                && DateTime.Now > IadeTarihi.Value;
        }

        public decimal GecikmeCezasi()
        {
            if (!GeciktiMi() || !IadeTarihi.HasValue)
        return 0;

        int gecikenGun = (DateTime.Now.Date - IadeTarihi.Value.Date).Days;

        return gecikenGun * 5m;
        }

        public bool Eslesir(string metin)
        {
            return Baslik.Contains(
                metin,
                StringComparison.OrdinalIgnoreCase
            );
        }

        public override string ToString()
        {
            return $"ID: {Id} | Başlık: {Baslik} | Yayın Yılı: {YayinYili} | Durum: {Durum}";
        }
    }
}
