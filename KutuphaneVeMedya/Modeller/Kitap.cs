
using KutuphaneVeMedya.Hatalar;

namespace KutuphaneVeMedya
{
    public class Kitap : Materyal
    {
        private string yazar = string.Empty;
        private int sayfaSayisi;

        public string Yazar
        {
            get => yazar;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new GecersizIslemException("Yazar adı boş olamaz.");

                yazar = value.Trim();
            }
        }

        public int SayfaSayisi
        {
            get => sayfaSayisi;
            set
            {
                if (value <= 0)
                    throw new GecersizIslemException("Sayfa sayısı pozitif olmalıdır.");

                sayfaSayisi = value;
            }
        }

        public Kitap(string baslik, int yayinYili, string yazar, int sayfaSayisi)
            : base(baslik, yayinYili)
        {
            Yazar = yazar;
            SayfaSayisi = sayfaSayisi;
        }

        public override int OduncSuresiGun()
        {
            return SayfaSayisi > 500 ? 21 : 15;
        }

        public override string ToString()
        {
            return base.ToString() +
                   $" | Yazar: {Yazar} | Sayfa: {SayfaSayisi}";
        }
    }
}