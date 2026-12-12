namespace KutuphaneVeMedya
{
    public class Dergi : Materyal
    {
        public int Sayi { get; set; }
        public string YayinAraligi { get; set; }

        public Dergi(string baslik, int yayinYili, int sayi, string yayinAraligi)
            : base(baslik, yayinYili)
        {
            Sayi = sayi;
            YayinAraligi = yayinAraligi;
        }

        public override int OduncSuresiGun()
        {
            return 7;
        }
    }
}