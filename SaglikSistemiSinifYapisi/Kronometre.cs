using System;
using System.Collections.Generic;
using System.Text;

namespace SaglikSistemiSinifYapisi
{
    public class Kronometre : OdakOturumu
    {
        public string Konu { get; set; } = "Serbest Çalışma";

        public Kronometre() : base() { }

        public Kronometre(int uyeId, string konu = "Serbest Çalışma") : base(uyeId)
        {
            if (!string.IsNullOrWhiteSpace(konu))
            {
                Konu = konu.Trim();
            }
        }

        public override void SaniyeIlerle()
        {
            if (!AktifMi) return;
            GecenSureSaniye++;
        }

        public override string EkrandaGosterilecekSureGetir()
        {
            TimeSpan zaman = TimeSpan.FromSeconds(GecenSureSaniye);
            return $"{zaman.Hours:D2}:{zaman.Minutes:D2}:{zaman.Seconds:D2}";
        }

        public override string OzetBilgiGetir()
        {
            return $"'{Konu}' için {GecenSureDakika} dk kronometre kaydı tutuldu (+{OdakPuaniHesapla()} Puan).";
        }
    }
}
