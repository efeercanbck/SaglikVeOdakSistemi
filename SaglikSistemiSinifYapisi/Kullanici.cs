namespace SaglikSistemiSinifYapisi
{

    public enum CinsiyetTipi 
    {
        Belitilmemis = 0,
        Erkek = 1,
        Kadin = 2 }

    abstract public class Kullanici
    {
        //Eşsiz bir kullanıcı ID si olmalı
        //İnt olmasının nedeni SQlite sorgularını daha rahat yapabilmek için. (Ayrıca sektör standartı)
        public int ID { get; set; }
        string _KullaniciAdi;
        public string KullaniciAdi 
        {
            get { return _KullaniciAdi; }

            set 
            { 
                string KontrolEdilecekAd = value;
                //Öncelikle değerin boş olup olmadığını kontrol ediyoruz
                if (string.IsNullOrEmpty(KontrolEdilecekAd))
                {
                    throw new ArgumentException("Kullanıcı adı boş bırakılamaz.");
                }
                //Değer boş değilse trim ile boşlukları temizliyoruz.
                KontrolEdilecekAd = KontrolEdilecekAd.Trim();
                //Temizlenen değer ile gerekli kontroller yapılıyor.
                if (KontrolEdilecekAd.Length < 3)
                {
                    throw new ArgumentException("Kullanıcı adı en az 3 karakter uzunluğunda olmalı");
                }
                else if (KontrolEdilecekAd.Length > 20)
                {
                    throw new ArgumentException("Kullanıcı adı en fazla 20 karakter uzunluğunda olmalı");
                }
                //Herşey tamamsa adı atıyoruz
                else { _KullaniciAdi = KontrolEdilecekAd; }
            }
        }
        string _Sifre;
        public string Sifre 
        {
            get { return _Sifre; }

            set 
            { 
                string KontrolEdilecekSifre = value;
                //Öncelikle değerin boş olup olmadığını kontrol ediyoruz
                if (string.IsNullOrEmpty(KontrolEdilecekSifre))
                {
                    throw new ArgumentException("Şifre boş bırakılamaz.");
                }
                //Değer boş değilse trim ile boşlukları silip gerekli kontrollleri yapıyoruz
                KontrolEdilecekSifre = KontrolEdilecekSifre.Trim();
                if (KontrolEdilecekSifre.Length < 6)
                {
                    throw new ArgumentException("Şifre en az 6 karakter uzunluğunda olmalı");
                }
                else if (KontrolEdilecekSifre.Length > 20)
                {
                    throw new ArgumentException("Şifre en fazla 20 karakter uzunluğunda olmalı");
                }
                //Herşey okeyse şifreyi atıyoruz.
                else { _Sifre = KontrolEdilecekSifre; }
            }
        }
        DateTime _DogumTarihi;
        public DateTime DogumTarihi 
        { 
            get { return _DogumTarihi; }

            set 
            {
                DateTime KontrolEdilecekDTarihi = value;
                if (KontrolEdilecekDTarihi > DateTime.Now)
                {
                    throw new ArgumentException("Doğum tarihi bugünden ileri bir tarih olamaz.");
                }
                else if (KontrolEdilecekDTarihi < new DateTime(1960, 1, 1))
                {
                    throw new ArgumentException("Doğum tarihi 1960 yılından önce olamaz.");
                }
                else { _DogumTarihi = KontrolEdilecekDTarihi; }
            } 
        }
        public int Yas 
        {
            get 
            {
                int Yas = DateTime.Now.Year - DogumTarihi.Year;
                //Eğer doğum günü bu yıl henüz gelmediyse yaşı 1 azaltıyoruz.
                if (DateTime.Now.DayOfYear < DogumTarihi.DayOfYear)
                {
                    Yas--;
                }
                return Yas;
            } 
        }
        public CinsiyetTipi Cinsiyet { get; set; }
        public DateTime KayitTarihi { get; set; } = DateTime.Now;

        // Veritabanından veri okurken (Mapping) kullanılacak korumalı boş yapıcı metot
        protected Kullanici() { }

        // Yeni kayıt oluşturulurken alt sınıfların base(...) ile çağıracağı yapıcı metot
        protected Kullanici(string kullaniciAdi, string sifre, DateTime dogumTarihi, CinsiyetTipi cinsiyet)
        {
            KullaniciAdi = kullaniciAdi;
            Sifre = sifre;
            DogumTarihi = dogumTarihi;
            Cinsiyet = cinsiyet;
            KayitTarihi = DateTime.Now;
        }

        // Polimorfizm: Her alt sınıf kendi arayüzünü açmakla yükümlüdür
        public abstract void PanelAc();
    }
}
