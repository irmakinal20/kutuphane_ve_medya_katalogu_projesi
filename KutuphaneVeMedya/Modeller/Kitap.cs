namespace KutuphaneVeMedya
{
    public class Kitap
    {
        public string KitapAdi { get; set; }
        public string Yazar { get; set; }
        public string ISBN { get; set; }
        public int YayinYili { get; set; }
        public bool OduncteMi { get; set; }

        public Kitap(string kitapAdi, string yazar, string isbn, int yayinYili)
        {
            KitapAdi = kitapAdi;
            Yazar = yazar;
            ISBN = isbn;
            YayinYili = yayinYili;
            OduncteMi = false;
        }
    }
}