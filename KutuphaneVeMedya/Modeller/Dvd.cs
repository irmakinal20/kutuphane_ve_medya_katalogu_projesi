namespace KutuphaneVeMedya
{
    public class Dvd : Materyal
    {
        public string Yonetmen { get; set; }
        public int Sure { get; set; }

        public Dvd(string baslik, int yayinYili, string yonetmen, int sure)
            : base(baslik, yayinYili)
        {
            Yonetmen = yonetmen;
            Sure = sure;
        }

        public override int OduncSuresiGun()
        {
            return 3;
        }
    }
}