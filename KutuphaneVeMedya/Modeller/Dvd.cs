
namespace KutuphaneVeMedya
{
    public class Dvd : Materyal
    {
        private int sureDakika;

        public int SureDakika
        {
            get { return sureDakika; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("DVD süresi pozitif olmalıdır.");

                sureDakika = value;
            }
        }

        public Dvd(string baslik, int yayinYili, int sureDakika)
            : base(baslik, yayinYili)
        {
            SureDakika = sureDakika;
        }

        public override int OduncSuresiGun()
        {
            return 3;
        }

        public override string ToString()
        {
            return base.ToString() + $" | Süre: {SureDakika} dakika";
        }
    }
}
