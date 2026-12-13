using System;
using System.Collections.Generic;
using System.Text;

namespace SaglikSistemiSinifYapisi
{
    public class Aliskanlik : IRaporlanabilir
    {
        //Alışkanlığın ID'si
        public int ID { get; set; }
        //Yapan kişinin ID'si
        public int UyeID { get; set; }

        //Alışkanlığın adı
        private string _aliskanlikAdi;
        public string AliskanlikAdi
        {
            get { return _aliskanlikAdi; }
            set
            {
                //Alışkanlık adının yazıldığı yer boş mu değil mi kontrolü
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Alışkanlık adı boş bırakılamaz.");
                }
                //Boş değilse alışkanlık adındaki fazla boşluklar siliniyor ve kontrol ediliyor
                string temizAd = value.Trim();
                if (temizAd.Length < 2 || temizAd.Length > 40)
                {
                    throw new ArgumentException("Alışkanlık adı 2 ile 40 karakter arasında olmalıdır.");
                }
                _aliskanlikAdi = temizAd;
            }
        }
        //Serinin başlangıcı, gün gün arttıkça bu artıcak ve ekrana basacağız
        public int SeriSayaci { get; set; } = 0;

        // İlk oluşturulduğunda henüz yapılmadığı için nullable (DateTime?)
        public DateTime? SonYapilmaTarihi { get; set; }

        // IRaporlanabilir sözleşmesi: Aktivite akışında en son yapılma tarihini kullanır
        //Son yapılma tarihi null dönebilir ve İslemTarihine ekle anlamına geliyor
        public DateTime IslemTarihi => SonYapilmaTarihi ?? DateTime.Now;

        // Veritabanından okuma için boş constructor
        public Aliskanlik() { }

        // Yeni alışkanlık tanımlarken kullanılacak constructor
        public Aliskanlik(int uyeId, string aliskanlikAdi)
        {
            UyeID = uyeId;
            AliskanlikAdi = aliskanlikAdi;
            SeriSayaci = 0;
            SonYapilmaTarihi = null;
        }

        
        public void BugunTamamla()
        {
            DateTime bugun = DateTime.Now.Date;

            if (SonYapilmaTarihi == null)
            {
                // İlk kez yapılıyor
                SeriSayaci = 1;
            }
            else
            {
                int gunFarki = (bugun - SonYapilmaTarihi.Value.Date).Days;

                if (gunFarki == 0)
                {
                    throw new InvalidOperationException("Bu alışkanlık bugün zaten tamamlandı.");
                }
                else if (gunFarki == 1)
                {
                    // Dün yapılmış, zincir bozulmamış
                    SeriSayaci++;
                }
                else
                {
                    // 1 günden fazla ara verilmiş, seri sıfırlanır ve yeniden 1'den başlar
                    SeriSayaci = 1;
                }
            }

            SonYapilmaTarihi = DateTime.Now;
        }

        // Admin panelindeki "7 günlük seriye ulaşanlar" kontrolü için yardımcı özellik
        public bool HaftalikSeriTamamlandiMi => SeriSayaci >= 7 &&
            SonYapilmaTarihi.HasValue &&
            (DateTime.Now.Date - SonYapilmaTarihi.Value.Date).Days <= 1;

        // IRaporlanabilir arayüzünün polimorfik özeti
        public string OzetBilgiGetir()
        {
            return $"'{AliskanlikAdi}' alışkanlığı tamamlandı (Güncel Seri: {SeriSayaci} gün).";
        }
    }
}