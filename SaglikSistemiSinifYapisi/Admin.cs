using System;
using System.Collections.Generic;
using System.Linq;

namespace SaglikSistemiSinifYapisi
{
    public class Admin : Kullanici
    {
        // Döngüsel bağımlılığı önlemek için WinForms katmanından enjekte edilen delegate
        public static Action<Admin>? PanelAcmaAksiyonu { get; set; }

        public Admin() : base() { }

        public Admin(string kullaniciAdi, string sifre, DateTime dogumTarihi, CinsiyetTipi cinsiyet)
            : base(kullaniciAdi, sifre, dogumTarihi, cinsiyet)
        {
        }

        // Kadın ve Erkek yüzdelerini Tuple olarak döndürür
        public (double KadinYuzde, double ErkekYuzde) CinsiyetDagilimiGetir()
        {
            var (kadin, erkek, toplam) = VeritabaniYoneticisi.CinsiyetSayilariniGetir();
            if (toplam == 0) return (0, 0);

            double kadinYuzde = Math.Round((kadin * 100.0) / toplam, 1);
            double erkekYuzde = Math.Round((erkek * 100.0) / toplam, 1);
            return (kadinYuzde, erkekYuzde);
        }

        // Yaş gruplarına göre üye sayılarını döndürür
        public Dictionary<string, int> YasDagilimiGetir()
        {
            var gruplar = new Dictionary<string, int>
            {
                { "18 Altı", 0 },
                { "18-24", 0 },
                { "25-34", 0 },
                { "35-44", 0 },
                { "45+", 0 }
            };

            List<Uye> uyeler = VeritabaniYoneticisi.TumUyeleriGetir();
            foreach (var uye in uyeler)
            {
                int yas = uye.Yas;
                if (yas < 18) gruplar["18 Altı"]++;
                else if (yas <= 24) gruplar["18-24"]++;
                else if (yas <= 34) gruplar["25-34"]++;
                else if (yas <= 44) gruplar["35-44"]++;
                else gruplar["45+"]++;
            }

            return gruplar;
        }

        public double OrtalamaYasGetir()
        {
            List<Uye> uyeler = VeritabaniYoneticisi.TumUyeleriGetir();
            if (uyeler.Count == 0) return 0;

            return Math.Round(uyeler.Average(u => u.Yas), 1);
        }

        // En az 1 alışkanlığında kesintisiz X günlük aktif serisi bulunan tekil üye sayısı
        public int HaftalikSeriUyeSayisiGetir(int gunSayisi = 7)
        {
            DateTime bugun = DateTime.Now.Date;
            var seriYapanUyeler = new HashSet<int>();

            List<Uye> uyeler = VeritabaniYoneticisi.TumUyeleriGetir();
            foreach (var uye in uyeler)
            {
                bool aktifSeriVar = uye.AliskanlikGecmisi.Any(a =>
                    a.SeriSayaci >= gunSayisi &&
                    a.SonYapilmaTarihi.HasValue &&
                    (bugun - a.SonYapilmaTarihi.Value.Date).Days <= 1);

                if (aktifSeriVar)
                {
                    seriYapanUyeler.Add(uye.ID);
                }
            }

            return seriYapanUyeler.Count;
        }

        // Son X gün içinde kilo, alışkanlık veya odak oturumu kaydı girmiş aktif üye sayısı (WAU)
        public int AktifUyeSayisiGetir(int sonKacGun = 7)
        {
            DateTime esikTarih = DateTime.Now.Date.AddDays(-sonKacGun);
            int aktifSayisi = 0;

            List<Uye> uyeler = VeritabaniYoneticisi.TumUyeleriGetir();
            foreach (var uye in uyeler)
            {
                bool kiloAktif = uye.KiloGecmisi.Any(k => k.Tarih.Date >= esikTarih);
                bool aliskanlikAktif = uye.AliskanlikGecmisi.Any(a => a.SonYapilmaTarihi.HasValue && a.SonYapilmaTarihi.Value.Date >= esikTarih);
                bool odakAktif = uye.OdakOturumlari.Any(o => o.BaslangicZamani.Date >= esikTarih);

                if (kiloAktif || aliskanlikAktif || odakAktif)
                {
                    aktifSayisi++;
                }
            }

            return aktifSayisi;
        }

        // Belirli bir üyenin toplam odaklanma süresini dakika cinsinden döndürür
        public int UyeOdakSuresiGetir(int uyeId)
        {
            return VeritabaniYoneticisi.UyeOdakSuresiSaniyeGetir(uyeId) / 60;
        }

        // Tüm üyelerin toplam odaklanma süresini dakika cinsinden döndürür
        public int ToplamOdakSuresiGetir()
        {
            return VeritabaniYoneticisi.ToplamOdakSuresiSaniyeGetir() / 60;
        }

        // En çok kayıt girilen modülün adını döndürür
        public string EnCokKullanilanModulGetir()
        {
            Dictionary<string, int> sayilar = VeritabaniYoneticisi.ModulKullanimSayilariniGetir();
            var enCok = sayilar.OrderByDescending(x => x.Value).FirstOrDefault();

            return enCok.Value == 0 ? "Veri Yok" : enCok.Key;
        }

        // Güncel kilosu hedef kilosuna ±0.5 kg yaklaşan üye sayısı
        public int HedefeUlasanKisiSayisiGetir()
        {
            List<Uye> uyeler = VeritabaniYoneticisi.TumUyeleriGetir();
            return uyeler.Count(u => u.GuncelKilo > 0 && u.HedefeKalanKilo <= 0.5);
        }

        // Son X günde kayıt olmuş yeni üye sayısı
        public int YeniKayitOlanKullaniciSayisiGetir(int sonKacGun = 30)
        {
            DateTime esikTarih = DateTime.Now.Date.AddDays(-sonKacGun);
            List<Uye> uyeler = VeritabaniYoneticisi.TumUyeleriGetir();

            return uyeler.Count(u => u.KayitTarihi.Date >= esikTarih);
        }

        public List<Uye> UyeleriListele()
        {
            return VeritabaniYoneticisi.TumUyeleriGetir();
        }

        public bool UyeSil(int uyeId)
        {
            return VeritabaniYoneticisi.UyeSil(uyeId);
        }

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