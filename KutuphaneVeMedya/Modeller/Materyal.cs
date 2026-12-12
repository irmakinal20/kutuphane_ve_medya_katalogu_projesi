namespace KutuphaneVeMedya
{
    public abstract class Materyal
    {
        public int Id { get; set; }
        public string Baslik { get; set; }
        public int YayinYili { get; set; }

        protected Materyal(string baslik, int yayinYili)
        {
            Baslik = baslik;
            YayinYili = yayinYili;
        }

        public abstract int OduncSuresiGun();
    }
}