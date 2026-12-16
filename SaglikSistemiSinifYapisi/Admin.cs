using System;
using System.Collections.Generic;
using System.Text;

namespace SaglikSistemiSinifYapisi
{
    public class Admin : Kullanici
    {
        public Admin() : base() { }

        public Admin(string kullaniciAdi, string sifre, DateTime dogumTarihi, CinsiyetTipi cinsiyet)
            : base(kullaniciAdi, sifre, dogumTarihi, cinsiyet)
        {
        }

        // Kadın ve Erkek yüzdelerini Tuple olarak döndürür
        public (double KadinYuzde, double ErkekYuzde) CinsiyetDagilimiGetir()
        {
            // VeritabaniYoneticisi üzerinden hesaplanıp return edilecek
            return (0, 0);
        }

        // Grafik (Chart) çizimi için yaş aralıklarını ve kişi sayılarını döndürür
        public Dictionary<string, int> YasDagilimiGetir()
        {
            return new Dictionary<string, int>();
        }

        public double OrtalamaYasGetir()
        {
            return 0;
        }

        // Varsayılan 7 günlük kesintisiz alışkanlık serisi yapan üye sayısı
        public int HaftalikSeriUyeSayisiGetir(int gunSayisi = 7)
        {
            return 0;
        }

        // Son X gün içinde en az 1 işlem yapmış aktif üye sayısı
        public int AktifUyeSayisiGetir(int sonKacGun = 7)
        {
            return 0;
        }

        // Belirli bir üyenin toplam odaklanma süresini (dakika) döndürür
        public int UyeOdakSuresiGetir(int uyeId)
        {
            return 0;
        }

        // En çok veri girişi yapılan modülün adını döndürür
        public string EnCokKullanilanModulGetir()
        {
            return string.Empty;
        }

        public int HedefeUlasanKisiSayisiGetir()
        {
            return 0;
        }

        public int YeniKayitOlanKullaniciSayisiGetir(int sonKacGun = 30)
        {
            return 0;
        }

        // DataGridView'a bağlanmak üzere tüm üyeleri liste olarak döndürür
        public List<Uye> UyeleriListele()
        {
            return new List<Uye>();
        }

        // Seçili üyeyi siler, işlem başarılıysa true döner
        public bool UyeSil(int uyeId)
        {
            return false;
        }
        // Admin paneli açma aksiyonu, FrmAdminPaneli formunu açmak için ana projeye bırakılıyor. Class library projeleri WinForms form nesnelerine erişemediği için burada sadece Action tanımlıyoruz.
        //Program.cs içerisinde new FrmGiris komutunun hemen üstüne Admin.PanelAcmaAksiyonu = (admin) => new FrmAdminPaneli(admin).Show(); ekledik. Böylece panel açma işini ana projeye bıraktık
        public static Action<Admin> PanelAcmaAksiyonu { get; set; }

        public override void PanelAc()
        {
            if (PanelAcmaAksiyonu == null)
            {
                throw new InvalidOperationException("Admin paneli yönlendirmesi tanımlanmamış.");
            }

            PanelAcmaAksiyonu(this);
        }
    }
}