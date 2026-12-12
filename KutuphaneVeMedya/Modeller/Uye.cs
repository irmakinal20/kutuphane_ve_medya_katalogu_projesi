using System;
using System.Collections.Generic;
using KutuphaneVeMedya.Arayuzler;
using KutuphaneVeMedya.Hatalar;

namespace KutuphaneVeMedya.Modeller
{
    public class Uye : IAranabilir
    {
        private static int _sayac = 1;

        private int _id;
        private string _adSoyad = string.Empty;
        private string _telefon = string.Empty;
        private List<Materyal> _elindekiMateryaller;

        public int Id => _id;

        public string AdSoyad
        {
            get => _adSoyad;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new GecersizIslemException("Üye adı ve soyadı boş olamaz.");
                _adSoyad = value.Trim();
            }
        }

        public string Telefon
        {
            get => _telefon;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new GecersizIslemException("Telefon numarası boş olamaz.");
                _telefon = value.Trim();
            }
        }

        public IReadOnlyList<Materyal> ElindekiMateryaller => _elindekiMateryaller.AsReadOnly();

        public Uye(string adSoyad, string telefon)
        {
            _id = _sayac++;
            AdSoyad = adSoyad;
            Telefon = telefon;
            _elindekiMateryaller = new List<Materyal>();
        }

        public void MateryalEkle(Materyal materyal)
        {
            if (materyal == null)
                throw new GecersizIslemException("Geçersiz materyal.");
            _elindekiMateryaller.Add(materyal);
        }

        public void MateryalCikar(Materyal materyal)
        {
            _elindekiMateryaller.Remove(materyal);
        }

        public bool Eslesir(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
                return false;

            return AdSoyad.Contains(metin, StringComparison.OrdinalIgnoreCase) ||
                   Telefon.Contains(metin, StringComparison.OrdinalIgnoreCase);
        }

        public override string ToString()
        {
            return $"[Üye #{Id}] {AdSoyad} | Tel: {Telefon} | Elindeki Materyal: {_elindekiMateryaller.Count}/3";
        }
    }
}