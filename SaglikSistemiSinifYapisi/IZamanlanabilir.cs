using System;
using System.Collections.Generic;
using System.Text;

namespace SaglikSistemiSinifYapisi
{
    internal interface IZamanlanabilir
    {
        bool AktifMi { get; }
        void Baslat();
        void Durdur();
        void Sifirla();
        void SaniyeIlerle();
        string EkrandaGosterilecekSureGetir();

    }
}
