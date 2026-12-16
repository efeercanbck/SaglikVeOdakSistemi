using System;
using System.Collections.Generic;
using System.Text;

namespace SaglikSistemiSinifYapisi
{
    public class Pomodoro : OdakOturumu
    {
        //Pomodoronun kaç dakika süreceğini tutuyor. Varsayılan 25dk
        private int _hedefSureDakika = 25;
        public int HedefSureDakika
        {
            get { return _hedefSureDakika; }
            set
            {
                if (value < 5 || value > 120)
                {
                    throw new ArgumentException("Pomodoro süresi 5 ile 120 dakika arasında olmalıdır.");
                }
                _hedefSureDakika = value;
            }
        }
        //Pomodoronun tamamlanıp tamamlanmadığını tutan özellik
        public bool TamamlandiMi { get; internal set; }

        // Hedef süreden geçen süreyi çıkararak kalan saniyeyi bulur
        public int KalanSureSaniye => Math.Max(0, (HedefSureDakika * 60) - GecenSureSaniye);
        //Veritabanı için boş constructor
        public Pomodoro() : base() { }
        //Yeni bir oturum başlatılırken kullanılacak constructor
        public Pomodoro(int uyeId, int hedefSureDakika = 25) : base(uyeId)
        {
            HedefSureDakika = hedefSureDakika;
        }

        //Eğer ki Pomodoro tamamlanmadıysa ve aktifse süre ilerler. Tamamlandıysa durur.
        public override void SaniyeIlerle()
        {
            if (!AktifMi || TamamlandiMi) return;

            GecenSureSaniye++;

            if (KalanSureSaniye == 0)
            {
                TamamlandiMi = true;
                Durdur();
            }
        }

        public override void Sifirla()
        {
            base.Sifirla();
            TamamlandiMi = false;
        }
        //Ekranda gösterilecek süreyi formatlayıp döndürür (absract olan özelliği override ediliyor)
        public override string EkrandaGosterilecekSureGetir()
        {
            TimeSpan zaman = TimeSpan.FromSeconds(KalanSureSaniye);
            return $"{(int)zaman.TotalMinutes:D2}:{zaman.Seconds:D2}";
        }

        public override int OdakPuaniHesapla()
        {
            int temelPuan = base.OdakPuaniHesapla();
            // Hedef süreyi eksiksiz tamamladıysa +50 bonus puan
            return TamamlandiMi ? temelPuan + 50 : temelPuan;
        }

        public override string OzetBilgiGetir()
        {
            string durum = TamamlandiMi ? "tamamlandı" : "yarıda bırakıldı";
            return $"{GecenSureDakika} dk Pomodoro oturumu {durum} (+{OdakPuaniHesapla()} Puan).";
        }
    }
}
