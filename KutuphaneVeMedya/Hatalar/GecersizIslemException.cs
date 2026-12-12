using System;

namespace KutuphaneVeMedya.Hatalar
{
    public class GecersizIslemException : Exception
    {
        public GecersizIslemException(string mesaj) : base(mesaj)
        {
        }
    }
}