using System;
using System.Collections.Generic;
using System.Text;

namespace SaglikSistemiSinifYapisi
{
    public abstract class OdakOturumu : IRaporlanabilir, IZamanlanabilir
    {
        //Kaçıncı Odak oturumu olduğunu tutan ID
        public int ID { get; set; }
        //Oturumun haagni üyeye ait olduğunu tutan ID
        public int UyeID { get; set; }
        //Oturumun başlangıç zamanı
        public DateTime BaslangicZamani { get; set; } = DateTime.Now;
        //Kronometre ve pomodoro için ortak olan özellik
        public int GecenSureSaniye { get; internal set; }
        //Kronometre ve pomodoronun açık olduğunu soran özellik
        public bool AktifMi { get; internal set; }

        // Veritabanına kaydederken veya raporlarken dakika cinsinden kolay erişim
        public int GecenSureDakika => GecenSureSaniye / 60;

        // IRaporlanabilir zorunluluğu
        public DateTime IslemTarihi => BaslangicZamani;
        //Veritabanı için boş constructor
        protected OdakOturumu() { }

        // Yeni bir odak oturumu başlatırken kullanılacak constructor
        //Kimin başlattığını ve ne zaman başlattığını soruyoruz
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
