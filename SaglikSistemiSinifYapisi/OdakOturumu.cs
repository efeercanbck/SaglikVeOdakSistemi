using System;
using System.Collections.Generic;
using System.Text;

namespace SaglikSistemiSinifYapisi
{
    public abstract class OdakOturumu : IRaporlanabilir, IZamanlanabilir
    {
        public int ID { get; set; }
        public int UyeID { get; set; }
        public DateTime BaslangicZamani { get; set; } = DateTime.Now;
        public int GecenSureSaniye { get; protected set; }
        public bool AktifMi { get; private set; }

        // Veritabanına kaydederken veya raporlarken dakika cinsinden kolay erişim
        public int GecenSureDakika => GecenSureSaniye / 60;

        // IRaporlanabilir zorunluluğu
        public DateTime IslemTarihi => BaslangicZamani;

        protected OdakOturumu() { }

        protected OdakOturumu(int uyeId)
        {
            UyeID = uyeId;
            BaslangicZamani = DateTime.Now;
        }

        public void Baslat()
        {
            AktifMi = true;
        }

        public void Durdur()
        {
            AktifMi = false;
        }

        public virtual void Sifirla()
        {
            AktifMi = false;
            GecenSureSaniye = 0;
        }

        // Polimorfizm 1: Her alt sınıf saniye ilerleyişini kendi kuralına göre yapar
        public abstract void SaniyeIlerle();

        // Polimorfizm 2: Form ekranındaki Label'a basılacak formatı alt sınıf belirler
        public abstract string EkrandaGosterilecekSureGetir();

        // Polimorfizm 3: Odak puanı hesabı (Pomodoro bonus verir, Kronometre düz hesaplar)
        public virtual int OdakPuaniHesapla()
        {
            return GecenSureDakika * 10;
        }

        public abstract string OzetBilgiGetir();
    }
}
