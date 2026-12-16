using System;
using System.Collections.Generic;
using System.Text;

namespace SaglikSistemiSinifYapisi
{
    public class Uye : Kullanici
    {
        private double _Boy;
        public double Boy 
        {
            get { return _Boy; }

            set 
            {
                double KontrolEdilecekBoy = value;
                if (KontrolEdilecekBoy < 1 || KontrolEdilecekBoy > 3)
                {
                    throw new ArgumentException("Boy 1 ile 3 metre arasında olmalıdır.");
                }
                else { _Boy = KontrolEdilecekBoy;}
            }
        }
        private double _HedefKilo;
        public double HedefKilo 
        {
            get { return _HedefKilo; }
            set 
            {
                double KontrolEdilecekDeger = value;
                if (KontrolEdilecekDeger < 30 || KontrolEdilecekDeger > 300)
                {
                    throw new ArgumentException("Hedef kilo 30 ile 300 kg arasında olmalıdır.");
                }
                else { _HedefKilo = KontrolEdilecekDeger; }
            }
        }
        // NullReferenceException önlemek için listeleri boş olarak başlatıyoruz
        public List<KiloKaydi> KiloGecmisi { get; set; } = new List<KiloKaydi>();
        public List<Aliskanlik> AliskanlikGecmisi { get; set; } = new List<Aliskanlik>();
        public List<OdakOturumu> OdakOturumlari { get; set; } = new List<OdakOturumu>();
        //GuncelKilo değeri Kilogeçmişi listesindeki son veriyi çekecek
        public double GuncelKilo
        {
            get
            {
                if (KiloGecmisi == null || KiloGecmisi.Count == 0)
                {
                    return 0;
                }
                return KiloGecmisi.OrderByDescending(k => k.Tarih).First().Kilo;
            }
        }
        // Boy sıfırsa veya kilo girilmemişse 0 döner, aksi halde VKİ hesaplar
        public double VucutKitleEndeksi
        {
            get
            {
                if (Boy <= 0 || GuncelKilo <= 0) return 0;
                return Math.Round(GuncelKilo / (Boy * Boy), 2);
            }
        }
        // Hem kilo verme hem kilo alma hedeflerinde net kalan miktarı verir
        public double HedefeKalanKilo
        {
            get
            {
                if (GuncelKilo <= 0) return 0;
                return Math.Round(Math.Abs(GuncelKilo - HedefKilo), 2);
            }
        }

        // Veritabanından veri okurken kullanılacak boş yapıcı metot
        public Uye() : base() { }

        // Yeni üye kaydı oluşturulurken kullanılacak yapıcı metot
        public Uye(string kullaniciAdi, string sifre, DateTime dogumTarihi, CinsiyetTipi cinsiyet, double boy, double hedefKilo)
            : base(kullaniciAdi, sifre, dogumTarihi, cinsiyet)
        {
            Boy = boy;
            HedefKilo = hedefKilo;
        }
        //Sınıf dosyaları ana projeyi referans almadığı için Form nesnelerine erişemiyoruz. Bu yüzden static Action ile panel açma işini ana projeye bırakıyoruz.
        public static Action<Uye> PanelAcmaAksiyonu { get; set; }

        //Program.cs içerisinde new FrmGiris komutunun hemen üstüne Uye.PanelAcmaAksiyonu = (uye) => new FrmUyePaneli(uye).Show(); ekledik. Böylece panel açma işini ana projeye bıraktık
        public override void PanelAc()
        {
            if (PanelAcmaAksiyonu == null)
            {
                throw new InvalidOperationException("Üye paneli yönlendirmesi tanımlanmamış.");
            }

            PanelAcmaAksiyonu(this);
        }

        public List<IRaporlanabilir> TumAktiviteleriGetir()
        {
            // 1. Ortak arayüz tipinde boş bir ana liste açıyoruz
            List<IRaporlanabilir> tumAktiviteler = new List<IRaporlanabilir>();

            // 2. Üç farklı listeyi tek sepette topluyoruz (Polimorfizm burada devreye giriyor)
            if (KiloGecmisi != null) tumAktiviteler.AddRange(KiloGecmisi);
            if (AliskanlikGecmisi != null) tumAktiviteler.AddRange(AliskanlikGecmisi);
            if (OdakOturumlari != null) tumAktiviteler.AddRange(OdakOturumlari);

            // 3. Hepsinin ortak özelliği olan IslemTarihi'ne göre en yeniden en eskiye sıralıyoruz
            return tumAktiviteler.OrderByDescending(aktivite => aktivite.IslemTarihi).ToList();
        }

    }
}
