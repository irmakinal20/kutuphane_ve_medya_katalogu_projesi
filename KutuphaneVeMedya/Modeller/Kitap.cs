
namespace KutuphaneVeMedya
{
    public class Kitap : Materyal
    {
        private string yazar = string.Empty;
        private int sayfaSayisi;

        public string Yazar
        {
            get { return yazar; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Yazar boş olamaz.");

                yazar = value;
            }
        }

        public int SayfaSayisi
        {
            get { return sayfaSayisi; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Sayfa sayısı pozitif olmalıdır.");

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
            if (SayfaSayisi > 500)
                return 21;

            return 15;
        }

        public override string ToString()
        {
            return base.ToString() +
                $" | Yazar: {Yazar} | Sayfa: {SayfaSayisi}";
        }
    }
}
