using System;
using System.Collections.Generic;
using System.Text;

namespace SaglikSistemiSinifYapisi
{
    public class Kronometre : OdakOturumu
    {
        //Kronometrede yazacak konu başlığı
        public string Konu { get; set; } = "Serbest Çalışma";

        //Verştabanı için boş constructor
        public Kronometre() : base() { }


        public Kronometre(int uyeId, string konu = "Serbest Çalışma") : base(uyeId)
        {
            if (!string.IsNullOrWhiteSpace(konu))
            {
                Konu = konu.Trim();
            }
        }
        //Eğer ki kronometre durdulurmadıysa süre ilerler (absract olan özelliği override ediyor)
        public override void SaniyeIlerle()
        {
            if (!AktifMi) return;
            GecenSureSaniye++;
        }
        //Ekranda gösterilecek süreyi formatlayıp döndürür (absract olan özelliği override ediliyor)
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
