using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;

namespace SaglikSistemiSinifYapisi
{
    public static class VeritabaniYoneticisi
    {
        // Veritabanı dosyasını uygulamanın çalıştığı klasörde (bin/Debug) sabitler
        private static readonly string DbYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SaglikSistemi.db");
        // SQLite bağlantı cümlesi, veritabanı dosyasının yolunu içerir
        private static readonly string BaglantiCumlesi = $"Data Source={DbYolu};Version=3;";

        //Sqlite bağlantısını açmaya ve sorguları çalıştırmaya yarayan metot. Her sorgu için yeni bağlantı açılır ve işlem bitince kapanır.
        public static SQLiteConnection BaglantiGetir()
        {
            var baglanti = new SQLiteConnection(BaglantiCumlesi);
            baglanti.Open();

            // SQLite'ta Foreign Key (ON DELETE CASCADE) desteğini her bağlantıda aktif ediyoruz
            using (var cmd = new SQLiteCommand("PRAGMA foreign_keys = ON;", baglanti))
            {
                cmd.ExecuteNonQuery();
            }

            return baglanti;
        }

        // Program ilk açıldığında tabloları ve varsayılan Admin hesabını oluşturur
        public static void VeritabaniniHazirla()
        {
            using (var baglanti = BaglantiGetir())
            {
                string tabloSorgulari = @"
                    /* Kullanıcılar tablosu kişinin üyemi, admin mi olduğunu ve temel bilgilerini tutuyor*/
                    CREATE TABLE IF NOT EXISTS Kullanicilar (
                        ID INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciAdi TEXT NOT NULL UNIQUE,
                        Sifre TEXT NOT NULL,
                        DogumTarihi TEXT NOT NULL,
                        Cinsiyet INTEGER NOT NULL,
                        KayitTarihi TEXT NOT NULL,
                        Rol TEXT NOT NULL,
                        Boy REAL NULL,
                        HedefKilo REAL NULL
                    );
                    /* Kişi üye ise kilo kayıtlarını tutuyor. Her üyenin birden fazla kilo kaydı olabilir.
                       ID kaçıncı kilo kaydı olduğunu, UyeId ise hangi üyeye ait olduğunu tutuyor */
                    CREATE TABLE IF NOT EXISTS KiloKayitlari (
                        ID INTEGER PRIMARY KEY AUTOINCREMENT,
                        UyeID INTEGER NOT NULL,
                        Kilo REAL NOT NULL,
                        Tarih TEXT NOT NULL,
                        /* ON DELETE CASCADE: Eğer üye silinirse onun tüm kilo kayıtları da silinir
                        REFERENCES Kullanicilar tablosundaki ID burada UyeID'nin eşsiz anahtarı olacak anlamına gelir*/
                        FOREIGN KEY (UyeID) REFERENCES Kullanicilar(ID) ON DELETE CASCADE
                    );

                    CREATE TABLE IF NOT EXISTS Aliskanliklar (
                        ID INTEGER PRIMARY KEY AUTOINCREMENT,
                        UyeID INTEGER NOT NULL,
                        AliskanlikAdi TEXT NOT NULL,
                        SeriSayaci INTEGER NOT NULL DEFAULT 0,
                        SonYapilmaTarihi TEXT NULL,
                        FOREIGN KEY (UyeID) REFERENCES Kullanicilar(ID) ON DELETE CASCADE
                    );

                    CREATE TABLE IF NOT EXISTS OdakOturumlari (
                        ID INTEGER PRIMARY KEY AUTOINCREMENT,
                        UyeID INTEGER NOT NULL,
                        OturumTuru TEXT NOT NULL,
                        BaslangicZamani TEXT NOT NULL,
                        GecenSureSaniye INTEGER NOT NULL,
                        HedefSureDakika INTEGER NULL,
                        TamamlandiMi INTEGER NULL,
                        Konu TEXT NULL,
                        FOREIGN KEY (UyeID) REFERENCES Kullanicilar(ID) ON DELETE CASCADE
                    );";

                using (var cmd = new SQLiteCommand(tabloSorgulari, baglanti))
                {
                    cmd.ExecuteNonQuery();
                }

                // Sistemde hiç Admin yoksa varsayılan yönetici hesabını ekle (Kullanıcı: admin | Şifre: 123456)
                string adminKontrol = "SELECT COUNT(*) FROM Kullanicilar WHERE Rol = 'Admin';";
                using (var cmd = new SQLiteCommand(adminKontrol, baglanti))
                {
                    long adminSayisi = (long)cmd.ExecuteScalar();
                    if (adminSayisi == 0)
                    {
                        string varsayilanAdmin = @"
                            /*Kullanıcılar adlı tabloda şu satırlara bu değerleri ekle: Kullanıcı adı: admin, Şifre: 123456, Doğum Tarihi: 1995-01-01, Cinsiyet: Erkek, Kayıt Tarihi: Şu anki tarih, Rol: Admin*/
                            INSERT INTO Kullanicilar (KullaniciAdi, Sifre, DogumTarihi, Cinsiyet, KayitTarihi, Rol)
                            VALUES ('admin', '123456', @dt, @cinsiyet, @kayit, 'Admin');";

                        using (var insertCmd = new SQLiteCommand(varsayilanAdmin, baglanti))
                        {
                            //Dışarıdan ekleme yapacağımız zaman @ kullanıyoruz
                            //DateTime(1995, 1, 1).ToString("o") ile ISO 8601 formatında tarih ekliyoruz
                            insertCmd.Parameters.AddWithValue("@dt", new DateTime(1995, 1, 1).ToString("o"));
                            insertCmd.Parameters.AddWithValue("@cinsiyet", (int)CinsiyetTipi.Erkek);
                            insertCmd.Parameters.AddWithValue("@kayit", DateTime.Now.ToString("o"));
                            insertCmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        // YENİ ÜYE KAYDI
        public static void UyeEkle(Uye yeniUye)
        {
            using (var baglanti = BaglantiGetir())
            {
                string sorgu = @"
                    INSERT INTO Kullanicilar (KullaniciAdi, Sifre, DogumTarihi, Cinsiyet, KayitTarihi, Rol, Boy, HedefKilo)
                    VALUES (@ad, @sifre, @dt, @cinsiyet, @kayit, 'Uye', @boy, @hedefKilo);";

                try
                {
                    using (var cmd = new SQLiteCommand(sorgu, baglanti))
                    {
                        cmd.Parameters.AddWithValue("@ad", yeniUye.KullaniciAdi);
                        cmd.Parameters.AddWithValue("@sifre", yeniUye.Sifre);
                        cmd.Parameters.AddWithValue("@dt", yeniUye.DogumTarihi.ToString("o"));
                        cmd.Parameters.AddWithValue("@cinsiyet", (int)yeniUye.Cinsiyet);
                        cmd.Parameters.AddWithValue("@kayit", yeniUye.KayitTarihi.ToString("o"));
                        cmd.Parameters.AddWithValue("@boy", yeniUye.Boy);
                        cmd.Parameters.AddWithValue("@hedefKilo", yeniUye.HedefKilo);
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (SQLiteException ex) when (ex.ResultCode == SQLiteErrorCode.Constraint)
                {
                    throw new ArgumentException("Bu kullanıcı adı zaten alınmış. Lütfen farklı bir ad seçiniz.");
                }
            }
        }

        // GİRİŞ İŞLEMİ (Polimorfik olarak Uye veya Admin nesnesi döndürür)
        public static Kullanici GirisYap(string kullaniciAdi, string sifre)
        {
            using (var baglanti = BaglantiGetir())
            {
                string sorgu = "SELECT * FROM Kullanicilar WHERE KullaniciAdi = @ad AND Sifre = @sifre LIMIT 1;";

                using (var cmd = new SQLiteCommand(sorgu, baglanti))
                {
                    cmd.Parameters.AddWithValue("@ad", kullaniciAdi);
                    cmd.Parameters.AddWithValue("@sifre", sifre);

                    using (var okuyucu = cmd.ExecuteReader())
                    {
                        if (!okuyucu.Read()) return null;

                        //Eğer giriş yapma işlemi başarılıysa, kullanıcının rolüne göre Admin veya Uye nesnesi oluşturuluyor
                        //Db içindeki veriler okunuyor ve nesneye atanıyor
                        string rol = okuyucu["Rol"].ToString();
                        int id = Convert.ToInt32(okuyucu["ID"]);
                        string ad = okuyucu["KullaniciAdi"].ToString();
                        string pass = okuyucu["Sifre"].ToString();
                        DateTime dt = DateTime.Parse(okuyucu["DogumTarihi"].ToString());
                        CinsiyetTipi cinsiyet = (CinsiyetTipi)Convert.ToInt32(okuyucu["Cinsiyet"]);
                        DateTime kayitTarihi = DateTime.Parse(okuyucu["KayitTarihi"].ToString());

                        if (rol == "Admin")
                        {
                            //Atanan verilerle Admin nesnesi oluşturuluyor ve return ediliyor
                            return new Admin
                            {
                                ID = id,
                                KullaniciAdi = ad,
                                Sifre = pass,
                                DogumTarihi = dt,
                                Cinsiyet = cinsiyet,
                                KayitTarihi = kayitTarihi
                            };
                        }
                        else
                        {
                            //Atanan verilerle Uye nesnesi oluşturuluyor ve return ediliyor
                            Uye uye = new Uye
                            {
                                ID = id,
                                KullaniciAdi = ad,
                                Sifre = pass,
                                DogumTarihi = dt,
                                Cinsiyet = cinsiyet,
                                KayitTarihi = kayitTarihi,
                                Boy = Convert.ToDouble(okuyucu["Boy"]),
                                HedefKilo = Convert.ToDouble(okuyucu["HedefKilo"])
                            };

                            // Üyenin geçmiş verilerini kendi listelerine dolduruyoruz
                            uye.KiloGecmisi = UyeKiloGecmisiniGetir(uye.ID, baglanti);
                            uye.AliskanlikGecmisi = UyeAliskanliklariniGetir(uye.ID, baglanti);
                            uye.OdakOturumlari = UyeOdakOturumlariniGetir(uye.ID, baglanti);

                            return uye;
                        }
                    }
                }
            }
        }

        //Listelerin doldurulma işlemleri yapılıyor.

        private static List<KiloKaydi> UyeKiloGecmisiniGetir(int uyeId, SQLiteConnection baglanti)
        {
            var liste = new List<KiloKaydi>();
            // KiloKayitlari tablosundan üyenin tüm kilo kayıtlarını alır ve listeye ekler
            string sorgu = "SELECT * FROM KiloKayitlari WHERE UyeID = @id ORDER BY Tarih DESC;";

            using (var cmd = new SQLiteCommand(sorgu, baglanti))
            {
                cmd.Parameters.AddWithValue("@id", uyeId);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        liste.Add(new KiloKaydi
                        {
                            ID = Convert.ToInt32(r["ID"]),
                            UyeID = uyeId,
                            Kilo = Convert.ToDouble(r["Kilo"]),
                            Tarih = DateTime.Parse(r["Tarih"].ToString())
                        });
                    }
                }
            }
            return liste;
        }

        private static List<Aliskanlik> UyeAliskanliklariniGetir(int uyeId, SQLiteConnection baglanti)
        {
            var liste = new List<Aliskanlik>();
            // Aliskanliklar tablosundan üyenin tüm alışkanlıklarını alır ve listeye ekler
            string sorgu = "SELECT * FROM Aliskanliklar WHERE UyeID = @id;";

            using (var cmd = new SQLiteCommand(sorgu, baglanti))
            {
                cmd.Parameters.AddWithValue("@id", uyeId);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        liste.Add(new Aliskanlik
                        {
                            ID = Convert.ToInt32(r["ID"]),
                            UyeID = uyeId,
                            AliskanlikAdi = r["AliskanlikAdi"].ToString(),
                            SeriSayaci = Convert.ToInt32(r["SeriSayaci"]),
                            SonYapilmaTarihi = r["SonYapilmaTarihi"] == DBNull.Value
                                ? (DateTime?)null
                                : DateTime.Parse(r["SonYapilmaTarihi"].ToString())
                        });
                    }
                }
            }
            return liste;
        }

        private static List<OdakOturumu> UyeOdakOturumlariniGetir(int uyeId, SQLiteConnection baglanti)
        {
            var liste = new List<OdakOturumu>();
            string sorgu = "SELECT * FROM OdakOturumlari WHERE UyeID = @id ORDER BY BaslangicZamani DESC;";

            using (var cmd = new SQLiteCommand(sorgu, baglanti))
            {
                cmd.Parameters.AddWithValue("@id", uyeId);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        string tur = r["OturumTuru"].ToString();
                        int id = Convert.ToInt32(r["ID"]);
                        DateTime baslangic = DateTime.Parse(r["BaslangicZamani"].ToString());
                        int gecenSaniye = Convert.ToInt32(r["GecenSureSaniye"]);

                        if (tur == "Pomodoro")
                        {
                            int hedefDk = r["HedefSureDakika"] != DBNull.Value ? Convert.ToInt32(r["HedefSureDakika"]) : 25;
                            bool tamamlandi = r["TamamlandiMi"] != DBNull.Value && Convert.ToInt32(r["TamamlandiMi"]) == 1;

                            liste.Add(new Pomodoro(uyeId, hedefDk)
                            {
                                ID = id,
                                BaslangicZamani = baslangic,
                                GecenSureSaniye = gecenSaniye,
                                TamamlandiMi = tamamlandi
                            });
                        }
                        else
                        {
                            string konu = r["Konu"]?.ToString() ?? "Serbest Çalışma";
                            liste.Add(new Kronometre(uyeId, konu)
                            {
                                ID = id,
                                BaslangicZamani = baslangic,
                                GecenSureSaniye = gecenSaniye
                            });
                        }
                    }
                }
            }
            return liste;
        }

        // KİLO KAYDI EKLEME
        public static void KiloKaydiEkle(KiloKaydi kayit)
        {
            using (var baglanti = BaglantiGetir())
            {
                string sorgu = @"
                    INSERT INTO KiloKayitlari (UyeID, Kilo, Tarih)
                    VALUES (@uyeId, @kilo, @tarih);
                    SELECT last_insert_rowid();";

                using (var cmd = new SQLiteCommand(sorgu, baglanti))
                {
                    cmd.Parameters.AddWithValue("@uyeId", kayit.UyeID);
                    cmd.Parameters.AddWithValue("@kilo", kayit.Kilo);
                    cmd.Parameters.AddWithValue("@tarih", kayit.Tarih.ToString("o"));

                    kayit.ID = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        // YENİ ALIŞKANLIK EKLEME
        public static void AliskanlikEkle(Aliskanlik aliskanlik)
        {
            using (var baglanti = BaglantiGetir())
            {
                string sorgu = @"
                    INSERT INTO Aliskanliklar (UyeID, AliskanlikAdi, SeriSayaci, SonYapilmaTarihi)
                    VALUES (@uyeId, @ad, @seri, @sonTarih);
                    SELECT last_insert_rowid();";

                using (var cmd = new SQLiteCommand(sorgu, baglanti))
                {
                    cmd.Parameters.AddWithValue("@uyeId", aliskanlik.UyeID);
                    cmd.Parameters.AddWithValue("@ad", aliskanlik.AliskanlikAdi);
                    cmd.Parameters.AddWithValue("@seri", aliskanlik.SeriSayaci);
                    cmd.Parameters.AddWithValue("@sonTarih",
                        aliskanlik.SonYapilmaTarihi.HasValue
                            ? (object)aliskanlik.SonYapilmaTarihi.Value.ToString("o")
                            : DBNull.Value);

                    aliskanlik.ID = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        // ALIŞKANLIK SERİSİ GÜNCELLEME (BugunTamamla() çağrıldıktan sonra çalışır)
        public static void AliskanlikGuncelle(Aliskanlik aliskanlik)
        {
            using (var baglanti = BaglantiGetir())
            {
                string sorgu = @"
                    UPDATE Aliskanliklar
                    SET SeriSayaci = @seri, SonYapilmaTarihi = @sonTarih
                    WHERE ID = @id;";

                using (var cmd = new SQLiteCommand(sorgu, baglanti))
                {
                    cmd.Parameters.AddWithValue("@seri", aliskanlik.SeriSayaci);
                    cmd.Parameters.AddWithValue("@sonTarih",
                        aliskanlik.SonYapilmaTarihi.HasValue
                            ? (object)aliskanlik.SonYapilmaTarihi.Value.ToString("o")
                            : DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", aliskanlik.ID);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ALIŞKANLIK SİLME
        public static void AliskanlikSil(int aliskanlikId)
        {
            using (var baglanti = BaglantiGetir())
            {
                string sorgu = "DELETE FROM Aliskanliklar WHERE ID = @id;";
                using (var cmd = new SQLiteCommand(sorgu, baglanti))
                {
                    cmd.Parameters.AddWithValue("@id", aliskanlikId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ODAK OTURUMU EKLEME (Pomodoro ve Kronometre için polimorfik kayıt)
        public static void OdakOturumuEkle(OdakOturumu oturum)
        {
            using (var baglanti = BaglantiGetir())
            {
                string sorgu = @"
                    INSERT INTO OdakOturumlari (UyeID, OturumTuru, BaslangicZamani, GecenSureSaniye, HedefSureDakika, TamamlandiMi, Konu)
                    VALUES (@uyeId, @tur, @baslangic, @sure, @hedefDk, @tamamlandi, @konu);
                    SELECT last_insert_rowid();";

                using (var cmd = new SQLiteCommand(sorgu, baglanti))
                {
                    cmd.Parameters.AddWithValue("@uyeId", oturum.UyeID);
                    cmd.Parameters.AddWithValue("@baslangic", oturum.BaslangicZamani.ToString("o"));
                    cmd.Parameters.AddWithValue("@sure", oturum.GecenSureSaniye);

                    if (oturum is Pomodoro pomodoro)
                    {
                        cmd.Parameters.AddWithValue("@tur", "Pomodoro");
                        cmd.Parameters.AddWithValue("@hedefDk", pomodoro.HedefSureDakika);
                        cmd.Parameters.AddWithValue("@tamamlandi", pomodoro.TamamlandiMi ? 1 : 0);
                        cmd.Parameters.AddWithValue("@konu", DBNull.Value);
                    }
                    else if (oturum is Kronometre kronometre)
                    {
                        cmd.Parameters.AddWithValue("@tur", "Kronometre");
                        cmd.Parameters.AddWithValue("@hedefDk", DBNull.Value);
                        cmd.Parameters.AddWithValue("@tamamlandi", DBNull.Value);
                        cmd.Parameters.AddWithValue("@konu", kronometre.Konu);
                    }

                    oturum.ID = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        // TÜM ÜYELERİ ALT GEÇMİŞLERİYLE BİRLİKTE GETİRME (Admin Listeleme ve Analiz İçin)
        public static List<Uye> TumUyeleriGetir()
        {
            var uyeler = new List<Uye>();

            using (var baglanti = BaglantiGetir())
            {
                string sorgu = "SELECT * FROM Kullanicilar WHERE Rol = 'Uye' ORDER BY KayitTarihi DESC;";

                using (var cmd = new SQLiteCommand(sorgu, baglanti))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        uyeler.Add(new Uye
                        {
                            ID = Convert.ToInt32(r["ID"]),
                            KullaniciAdi = r["KullaniciAdi"].ToString(),
                            Sifre = r["Sifre"].ToString(),
                            DogumTarihi = DateTime.Parse(r["DogumTarihi"].ToString()),
                            Cinsiyet = (CinsiyetTipi)Convert.ToInt32(r["Cinsiyet"]),
                            KayitTarihi = DateTime.Parse(r["KayitTarihi"].ToString()),
                            Boy = r["Boy"] != DBNull.Value ? Convert.ToDouble(r["Boy"]) : 1.70,
                            HedefKilo = r["HedefKilo"] != DBNull.Value ? Convert.ToDouble(r["HedefKilo"]) : 70.0
                        });
                    }
                }

                // Ana okuyucu kapandıktan sonra her üyenin alt kayıtlarını dolduruyoruz
                foreach (var uye in uyeler)
                {
                    uye.KiloGecmisi = UyeKiloGecmisiniGetir(uye.ID, baglanti);
                    uye.AliskanlikGecmisi = UyeAliskanliklariniGetir(uye.ID, baglanti);
                    uye.OdakOturumlari = UyeOdakOturumlariniGetir(uye.ID, baglanti);
                }
            }

            return uyeler;
        }

        // ÜYE SİLME (ON DELETE CASCADE sayesinde alt kayıtlar da silinir; Admin hesabı korunur)
        public static bool UyeSil(int uyeId)
        {
            using (var baglanti = BaglantiGetir())
            {
                string sorgu = "DELETE FROM Kullanicilar WHERE ID = @id AND Rol = 'Uye';";
                using (var cmd = new SQLiteCommand(sorgu, baglanti))
                {
                    cmd.Parameters.AddWithValue("@id", uyeId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // CİNSİYET SAYILARINI GROUP BY İLE ÇEKME
        public static (int KadinSayisi, int ErkekSayisi, int ToplamUye) CinsiyetSayilariniGetir()
        {
            int kadin = 0;
            int erkek = 0;
            int toplam = 0;

            using (var baglanti = BaglantiGetir())
            {
                string sorgu = @"
                    SELECT Cinsiyet, COUNT(*) AS Adet
                    FROM Kullanicilar
                    WHERE Rol = 'Uye'
                    GROUP BY Cinsiyet;";

                using (var cmd = new SQLiteCommand(sorgu, baglanti))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        int cinsiyet = Convert.ToInt32(r["Cinsiyet"]);
                        int adet = Convert.ToInt32(r["Adet"]);
                        toplam += adet;

                        if (cinsiyet == (int)CinsiyetTipi.Kadin) kadin = adet;
                        else if (cinsiyet == (int)CinsiyetTipi.Erkek) erkek = adet;
                    }
                }
            }

            return (kadin, erkek, toplam);
        }

        // BELİRLİ BİR ÜYENİN TOPLAM ODAK SÜRESİ (SANİYE)
        public static int UyeOdakSuresiSaniyeGetir(int uyeId)
        {
            using (var baglanti = BaglantiGetir())
            {
                string sorgu = "SELECT COALESCE(SUM(GecenSureSaniye), 0) FROM OdakOturumlari WHERE UyeID = @id;";
                using (var cmd = new SQLiteCommand(sorgu, baglanti))
                {
                    cmd.Parameters.AddWithValue("@id", uyeId);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        // TÜM SİSTEMİN TOPLAM ODAK SÜRESİ (SANİYE)
        public static int ToplamOdakSuresiSaniyeGetir()
        {
            using (var baglanti = BaglantiGetir())
            {
                string sorgu = "SELECT COALESCE(SUM(GecenSureSaniye), 0) FROM OdakOturumlari;";
                using (var cmd = new SQLiteCommand(sorgu, baglanti))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        // MODÜL BAZLI TOPLAM KAYIT SAYILARI
        public static Dictionary<string, int> ModulKullanimSayilariniGetir()
        {
            var dagilim = new Dictionary<string, int>();

            using (var baglanti = BaglantiGetir())
            {
                using (var cmd = new SQLiteCommand("SELECT COUNT(*) FROM KiloKayitlari;", baglanti))
                {
                    dagilim["Kilo Takip"] = Convert.ToInt32(cmd.ExecuteScalar());
                }

                using (var cmd = new SQLiteCommand("SELECT COUNT(*) FROM Aliskanliklar;", baglanti))
                {
                    dagilim["Alışkanlık Takip"] = Convert.ToInt32(cmd.ExecuteScalar());
                }

                using (var cmd = new SQLiteCommand("SELECT COUNT(*) FROM OdakOturumlari;", baglanti))
                {
                    dagilim["Odaklanma"] = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }

            return dagilim;
        }

    }
}