namespace KutuphaneVeMedya
{
    public class Medya
    {
        public string MedyaAdi { get; set; }
        public string Tur { get; set; }
        public int YayinYili { get; set; }
        public bool MevcutMu { get; set; }

        public Medya(string medyaAdi, string tur, int yayinYili)
        {
            MedyaAdi = medyaAdi;
            Tur = tur;
            YayinYili = yayinYili;
            MevcutMu = true;
        }
    }
}
