# SOS — Sağlık, Alışkanlık ve Odak Takip Sistemi

SOS; kullanıcıların kilo gelişimini, günlük alışkanlık zincirlerini ve odaklanma oturumlarını (Pomodoro & Kronometre) tek bir masaüstü arayüzünden yönetebildiği, **C# Windows Forms** ve **SQLite** tabanlı bir sağlık ve verimlilik takip uygulamasıdır.

## Projenin Amacı

Bu proje iki temel hedefle geliştirilmiştir:
1. **Kullanıcı Odaklı Amaç:** Günlük hayatta dağınık olarak takip edilen fiziksel hedefleri (kilo/VKİ), alışkanlık sürekliliğini ve çalışma odak süresini sade bir dashboard altında birleştirmek.
2. **Teknik Amaç:** Nesne Yönelimli Programlama (OOP) prensiplerini (*Kalıtım, Kapsülleme, Polimorfizm, Soyut Sınıflar ve Arayüzler*) katmanlı bir mimari ve ilişkisel veritabanı ile gerçek bir masaüstü uygulamasında uygulamak.

---

### Varsayılan Yönetici (Admin) Girişi
* **Kullanıcı Adı:** `admin`
* **Şifre:** `123456`

*(Yeni standart üyeler giriş ekranındaki **"Hemen Kayıt Ol"** sekmesinden oluşturulabilir.)*

---

## Yetki Seviyeleri ve Sistemin Çalışma Mantığı

Sistemde `Kullanici` soyut sınıfından türetilen **iki farklı yetki seviyesi** bulunur. Giriş ekranında (`FrmGiris`) kullanıcı adı ve şifre doğrulandıktan sonra, dönen nesnenin rolüne göre ilgili panel polimorfik olarak (`PanelAc()`) açılır.

### 1. Üye Paneli (`Uye` — `FrmUyePaneli`)
Standart kullanıcıların kişisel verilerini yönettiği alandır:
* **Genel Özet:** Güncel kilo, hedefe kalan kilo ve vücut kitle endeksi (VKİ) kartları ile tüm modüllerden gelen kayıtların tek listede kronolojik aktığı *Son Aktiviteler* ekranı (`IRaporlanabilir`).
* **Kilo Takibi:** Tarihli tartım kaydı ekleme ve geçmiş kilo değişimlerini tablo halinde görüntüleme (30–300 kg kapsülleme kontrolü).
* **Alışkanlık Zinciri:** Yeni alışkanlık ekleme, silme ve *"Bugün Tamamla"* mekanizması ile kesintisiz günlük seri (`streak`) takibi.
* **Odaklanma Modülü:** Geriye sayan **Pomodoro** (hedef süre ve tamamlama bonusu puanlı) ve ileriye sayan **Kronometre** (serbest konu etiketli) modları (`IZamanlanabilir`).

### 2. Yönetici Paneli (`Admin` — `FrmAdminPaneli`)
Veri taşıma yerine sistemdeki mevcut verileri analiz edip raporlayan yönetim katmanıdır:
* **KPI İstatistik Kartları:** Toplam üye, son 7 günde aktif üye (WAU), 7+ günlük aktif alışkanlık serisine ulaşan üye, son 30 günde yeni kayıt olan kullanıcı, hedef kilosuna ulaşan üye, ortalama yaş, en popüler modül ve toplam odak süresi.
* **Demografik Dağılımlar:** Cinsiyet yüzdeleri ve yaş gruplarına göre üye dağılımı.
* **Üye Yönetimi:** Tüm üyeleri listeleme, kullanıcı adına göre canlı arama, seçili üyenin toplam odak süresini görüntüleme ve üye silme (ilişkili tüm alt kayıtlar otomatik temizlenir).

---

## Veritabanı Yapısı

Proje, yerel çalışan ilişkisel bir **SQLite** veritabanı (`SaglikSistemi.db`) kullanır. Uygulama ilk kez çalıştırıldığında veritabanı dosyası ve tablolar `VeritabaniYoneticisi` tarafından otomatik olarak oluşturulur.

* **`Kullanicilar`:** Hem `Admin` hem `Uye` hesaplarını tek tabloda tutar (`Rol` sütunu ile ayrılır).
* **`KiloKayitlari`:** Üyelerin tarihli tartım kayıtları (`UyeID` ile bağlı).
* **`Aliskanliklar`:** Alışkanlık adları, güncel seri sayacı ve son yapılma tarihi.
* **`OdakOturumlari`:** Pomodoro ve Kronometre oturumları, geçen süre ve tamamlanma durumu.

> Tüm alt tablolar `Kullanicilar(ID)` alanına `ON DELETE CASCADE` kuralıyla bağlıdır; bir üye silindiğinde geçmiş kayıtları da otomatik olarak silinir.

---

## Mimari ve Öne Çıkan OOP Yaklaşımları

Proje iki katmana ayrılmıştır:
* **`SaglikSistemiSinifYapisi` (Class Library):** İş mantığı, entity modelleri, arayüzler ve SQLite veri erişim katmanı.
* **`SaglikSistemi` (Windows Forms App):** Kullanıcı arayüzü formları (`FrmGiris`, `FrmUyePaneli`, `FrmAdminPaneli`).

Katmanlar arası döngüsel bağımlılığı önlemek için `Uye` ve `Admin` sınıflarında **delegate (`Action`) enjeksiyonu** kullanılmıştır. Ayrıca:
* **Polimorfizm:** `PanelAc()`, `OzetBilgiGetir()`, `SaniyeIlerle()` ve `OdakPuaniHesapla()` metotları alt sınıflarda farklı davranır.
* **Arayüzler (Interfaces):** `IRaporlanabilir` (ortak aktivite akışı) ve `IZamanlanabilir` (ortak zamanlayıcı kontrolleri).
* **Kapsülleme (Encapsulation):** Kullanıcı adı/şifre uzunluğu, doğum tarihi, boy (1.00–3.00 m), kilo (30–300 kg) ve Pomodoro süre sınırları sınıf içinde doğrulanır.

---

## Kullanılan Teknolojiler

* **Dil:** C#
* **Arayüz:** Windows Forms (.NET)
* **Veritabanı:** SQLite (`System.Data.SQLite`)
* **Geliştirme Ortamı:** Visual Studio

---

## Notlar

* Bu proje eğitim/ders kapsamında geliştirildiği için şifreler veritabanında düz metin olarak tutulmaktadır;
