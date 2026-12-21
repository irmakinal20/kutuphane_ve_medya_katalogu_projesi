using System;
using System.Collections.Generic;
using System.Linq;

namespace KutuphaneVeMedya
{
    public class Kutuphane
    {
        private List<Materyal> materyaller;
        private List<Uye> uyeler;

        public IReadOnlyList<Materyal> Materyaller
        {
            get { return materyaller.AsReadOnly(); }
        }

        public IReadOnlyList<Uye> Uyeler
        {
            get { return uyeler.AsReadOnly(); }
        }

        public Kutuphane()
        {
            materyaller = new List<Materyal>();
            uyeler = new List<Uye>();
        }

        // Kütüphaneye materyal ekleme
        public void MateryalEkle(Materyal materyal)
        {
            if (materyal == null)
                throw new ArgumentException("Materyal boş olamaz.");

            if (materyaller.Any(m => m.Id == materyal.Id))
                throw new ArgumentException("Bu materyal zaten kayıtlı.");

            materyaller.Add(materyal);
        }

        // Kütüphaneden materyal silme
        public void MateryalSil(int id)
        {
            Materyal materyal = materyaller.FirstOrDefault(m => m.Id == id);

            if (materyal == null)
                throw new ArgumentException("Materyal bulunamadı.");

            if (materyal.Durum == MateryalDurumu.OduncVerildi)
                throw new InvalidOperationException(
                    "Ödünç verilmiş materyal silinemez.");

            materyaller.Remove(materyal);
        }

        // Yeni üye ekleme
        public void UyeEkle(Uye uye)
        {
            if (uye == null)
                throw new ArgumentException("Üye boş olamaz.");

            if (uyeler.Any(u => u.Id == uye.Id))
                throw new ArgumentException("Bu üye zaten kayıtlı.");

            uyeler.Add(uye);
        }

        // Üye silme
        public void UyeSil(int id)
        {
            Uye uye = uyeler.FirstOrDefault(u => u.Id == id);

            if (uye == null)
                throw new ArgumentException("Üye bulunamadı.");

            if (uye.ElindekiMateryaller.Count > 0)
                throw new InvalidOperationException(
                    "Üzerinde materyal bulunan üye silinemez.");

            uyeler.Remove(uye);
        }

        // Materyal arama
        public List<Materyal> MateryalAra(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
                return new List<Materyal>();

            return materyaller
                .Where(m => m.Eslesir(metin))
                .ToList();
        }

        // Üye arama
        public List<Uye> UyeAra(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
                return new List<Uye>();

            return uyeler
                .Where(u => u.Eslesir(metin))
                .ToList();
        }
    }
}