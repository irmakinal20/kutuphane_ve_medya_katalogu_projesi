
using System;
using System.Collections.Generic;
using System.Linq;
using KutuphaneVeMedya.Hatalar;

namespace KutuphaneVeMedya
{
    public class Kutuphane
    {
        private List<Materyal> materyaller;
        private List<Uye> uyeler;

        public IReadOnlyList<Materyal> Materyaller =>
            materyaller.AsReadOnly();

        public IReadOnlyList<Uye> Uyeler =>
            uyeler.AsReadOnly();

        public Kutuphane()
        {
            materyaller = new List<Materyal>();
            uyeler = new List<Uye>();
        }

        // ÜYE EKLEME
        public void UyeEkle(Uye uye)
        {
            if (uye == null)
                throw new GecersizIslemException("Üye bilgisi boş olamaz.");

            if (uyeler.Any(u => u.Id == uye.Id))
                throw new GecersizIslemException("Bu üye zaten kayıtlı.");

            uyeler.Add(uye);
        }

        // MATERYAL EKLEME
        public void MateryalEkle(Materyal materyal)
        {
            if (materyal == null)
                throw new GecersizIslemException("Materyal boş olamaz.");

            if (materyaller.Any(m => m.Id == materyal.Id))
                throw new GecersizIslemException("Bu materyal zaten kayıtlı.");

            materyaller.Add(materyal);
        }

        // GENEL ARAMA
        public List<object> Ara(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
                return new List<object>();

            List<object> sonuclar = new List<object>();

            sonuclar.AddRange(
                materyaller.Where(m => m.Eslesir(metin)));

            sonuclar.AddRange(
                uyeler.Where(u => u.Eslesir(metin)));

            return sonuclar;
        }

        // ÖDÜNÇ VERME
        public void OduncVer(
            int materyalId,
            int uyeId,
            DateTime? oduncTarihi = null)
        {
            Materyal? materyal =
                materyaller.FirstOrDefault(m => m.Id == materyalId);

            Uye? uye =
                uyeler.FirstOrDefault(u => u.Id == uyeId);

            if (materyal == null)
                throw new GecersizIslemException("Materyal bulunamadı.");

            if (uye == null)
                throw new GecersizIslemException("Üye bulunamadı.");

            if (materyal.Durum != MateryalDurumu.Rafta)
                throw new GecersizIslemException(
                    "Materyal rafta olmadığı için ödünç verilemez.");

            if (uye.ElindekiMateryaller.Count >= 3)
                throw new GecersizIslemException(
                    "Bir üye en fazla 3 materyal alabilir.");

            if (uye.ElindekiMateryaller.Any(m => m.GeciktiMi()))
                throw new GecersizIslemException(
                    "Gecikmiş materyaliniz bulunduğu için yeni materyal alamazsınız.");

            materyal.Durum = MateryalDurumu.OduncVerildi;
            materyal.OduncAlan = uye;
            materyal.OduncTarihi = oduncTarihi ?? DateTime.Now;

            uye.MateryalEkle(materyal);
        }

        // İADE ALMA
        public decimal IadeAl(int materyalId)
        {
            Materyal? materyal =
                materyaller.FirstOrDefault(m => m.Id == materyalId);

            if (materyal == null)
                throw new GecersizIslemException("Materyal bulunamadı.");

            if (materyal.Durum != MateryalDurumu.OduncVerildi)
                throw new GecersizIslemException(
                    "Ödünçte olmayan materyal iade alınamaz.");

            Uye? uye = materyal.OduncAlan;

            if (uye == null)
                throw new GecersizIslemException(
                    "Materyalin ödünç alan üye bilgisi bulunamadı.");

            decimal ceza = materyal.GecikmeCezasi();

            uye.MateryalCikar(materyal);

            materyal.Durum = MateryalDurumu.Rafta;
            materyal.OduncAlan = null;
            materyal.OduncTarihi = null;

            return ceza;
        }

        // GECİKMİŞ MATERYALLERİ GETİR
        public List<Materyal> GecikmisleriGetir()
        {
            return materyaller
                .Where(m => m.GeciktiMi())
                .ToList();
        }

        // ÖRNEK VERİLERİ EKLE
        public void OrnekVerileriEkle()
        {
            Uye uye1 = new Uye("Ahmet Yılmaz", "05551112233");
            Uye uye2 = new Uye("Ayşe Demir", "05554445566");

            UyeEkle(uye1);
            UyeEkle(uye2);

            Kitap kitap = new Kitap(
                "Suç ve Ceza", 1866, "Dostoyevski", 687);

            Dergi dergi = new Dergi(
                "Bilim Çocuk", 2024, 15);

            Dvd dvd = new Dvd(
                "Doğa Belgeseli", 2023, 90);

            MateryalEkle(kitap);
            MateryalEkle(dergi);
            MateryalEkle(dvd);

            // Gecikme raporu için geçmiş tarihli ödünç.
            OduncVer(
                kitap.Id,
                uye1.Id,
                DateTime.Now.AddDays(-50));
        }
    }
}
