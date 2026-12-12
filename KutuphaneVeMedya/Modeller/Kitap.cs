namespace KutuphaneVeMedya
{
    public class Kitap : Materyal
    {
        public string Yazar { get; set; }
        public string ISBN { get; set; }

        public Kitap(string baslik, int yayinYili, string yazar, string isbn)
            : base(baslik, yayinYili)
        {
            Yazar = yazar;
            ISBN = isbn;
        }

        public override int OduncSuresiGun()
        {
            return 15;
        }
    }
}