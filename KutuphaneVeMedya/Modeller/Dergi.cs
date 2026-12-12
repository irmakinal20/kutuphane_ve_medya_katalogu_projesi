
namespace KutuphaneVeMedya
{
    public class Dergi : Materyal
    {
        private int sayiNo;

        public int SayiNo
        {
            get { return sayiNo; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Sayı numarası pozitif olmalıdır.");

                sayiNo = value;
            }
        }

        public Dergi(string baslik, int yayinYili, int sayiNo)
            : base(baslik, yayinYili)
        {
            SayiNo = sayiNo;
        }

        public override int OduncSuresiGun()
        {
            return 7;
        }

        public override string ToString()
        {
            return base.ToString() + $" | Sayı No: {SayiNo}";
        }
    }
}
