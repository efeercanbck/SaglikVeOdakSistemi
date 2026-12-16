using System;
using System.Collections.Generic;
using System.Text;

namespace SaglikSistemiSinifYapisi
{
    public class KiloKaydi : IRaporlanabilir
    {
        //Kilokaydinin kaçıncı kez yapıldığı (örneğin 50. kilo alışımız veya 100.)
        public int ID { get; set; }
        //Kilo kaydının kimin yaptığı (örneğin 0 ise admin 1 ise Efe adlı kişi)
        public int UyeID { get; set; }
        private double _kilo;
        public double Kilo 
        {
            get { return _kilo; }
            set 
            {
                if (value < 30 || value > 300) 
                {
                    throw new ArgumentException("Kilo 30 ile 300 kg aralığında olmalı");
                }
                _kilo = value;

            }
        }

        public DateTime Tarih { get; set; } = DateTime.Now;

        //IRaporlanabilir'den gelen doldurulması zorunlu özellik
        public DateTime IslemTarihi => Tarih;

        //Veritabanı için yaptığımız sistem
        public KiloKaydi() { }

        //Tartılırken kullanılacak metod
        public KiloKaydi(int UyeID, double Kilo, DateTime Tarih) 
        { 
            this.UyeID= UyeID;
            this.Kilo = Kilo;
            this.Tarih = Tarih;
        }
        //IRaporlanabilir'den gelen fonksiyonun içeriği
        public string OzetBilgiGetir() 
        {
            return $"{Kilo} kg olarak tartıldınız";
        }
    }
}
