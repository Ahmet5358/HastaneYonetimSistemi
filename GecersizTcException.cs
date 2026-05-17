using System;

namespace HastaneYonetimSistemi
{
    class GecersizTcException : Exception
    {
        public GecersizTcException() : base("HATA: TC Kimlik Numarası tam 11 haneli olmalıdır!") { }
    }
}