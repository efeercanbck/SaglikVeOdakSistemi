using System;
using System.Windows.Forms;

namespace SaglikSistemiSinifYapisi
{
    public partial class FrmGiris : Form
    {
        public FrmGiris()
        {
            InitializeComponent();
        }

        private void FrmGiris_Load(object sender, EventArgs e)
        {
            // CinsiyetTipi enum değerlerini ComboBox'a güvenli şekilde bağlıyoruz
            cmbCinsiyet.DataSource = Enum.GetValues(typeof(CinsiyetTipi));
            cmbCinsiyet.SelectedItem = CinsiyetTipi.Erkek;
        }

        // Giriş sekmesinden Kayıt sekmesine geçiş
        private void btnKayitEkraninaGit_Click(object sender, EventArgs e)
        {
            pnlGiris.Visible = false;
            pnlKayit.Visible = true;
            this.AcceptButton = btnKaydiTamamla; // Enter tuşunu kayıt butonuna yönlendirir
            txtKayitAd.Focus();
        }

        // Kayıt sekmesinden Giriş sekmesine dönüş
        private void btnGirisEkraninaDon_Click(object sender, EventArgs e)
        {
            KayitFormunuTemizle();
            pnlKayit.Visible = false;
            pnlGiris.Visible = true;
            this.AcceptButton = btnGirisYap; // Enter tuşunu giriş butonuna geri alır
            txtGirisAd.Focus();
        }

        private void chkSifreGoster_CheckedChanged(object sender, EventArgs e)
        {
            txtGirisSifre.UseSystemPasswordChar = !chkSifreGoster.Checked;
        }

        // YENİ ÜYE KAYIT İŞLEMİ (Kapsülleme kurallarını otomatik tetikler)
        private void btnKaydiTamamla_Click(object sender, EventArgs e)
        {
            try
            {
                string ad = txtKayitAd.Text;
                string sifre = txtKayitSifre.Text;
                DateTime dogumTarihi = dtpDogumTarihi.Value;
                CinsiyetTipi cinsiyet = (CinsiyetTipi)cmbCinsiyet.SelectedItem;
                double boy = (double)nudBoy.Value;
                double hedefKilo = (double)nudHedefKilo.Value;

                // Uye constructor'ı çağrıldığı anda Kullanici ve Uye içindeki tüm kapsülleme kuralları çalışır
                Uye yeniUye = new Uye(ad, sifre, dogumTarihi, cinsiyet, boy, hedefKilo);

                // TODO: Bir sonraki adımda yazacağımız SQLite katmanı buraya bağlanacak:
                // VeritabaniYoneticisi.UyeEkle(yeniUye);

                MessageBox.Show(
                    $"Tebrikler {yeniUye.KullaniciAdi}! Kaydınız başarıyla oluşturuldu. Şimdi giriş yapabilirsiniz.",
                    "Kayıt Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Kullanıcı adını giriş kutusuna hazır yazıp giriş sekmesine dönüyoruz
                string kayitliAd = yeniUye.KullaniciAdi;
                btnGirisEkraninaDon_Click(sender, e);
                txtGirisAd.Text = kayitliAd;
                txtGirisSifre.Focus();
            }
            catch (ArgumentException ex)
            {
                // Sınıflardaki kapsülleme (encapsulation) kurallarının yakaladığı hatalar
                MessageBox.Show(ex.Message, "Geçersiz Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Beklenmeyen bir hata oluştu: " + ex.Message, "Sistem Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // GİRİŞ YAPMA İŞLEMİ (Polimorfizm sahnesi)
        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            string ad = txtGirisAd.Text.Trim();
            string sifre = txtGirisSifre.Text.Trim();

            if (string.IsNullOrEmpty(ad) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifrenizi giriniz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // TODO: SQLite katmanı bağlandığında burası veritabanından Kullanici (Uye veya Admin) döndürecek:
            // Kullanici aktifKullanici = VeritabaniYoneticisi.GirisYap(ad, sifre);

            // Geçici arayüz test bloğu (Veritabanı bağlanınca silinecek):
            Kullanici aktifKullanici = null;
            if (ad == "admin" && sifre == "123456")
            {
                aktifKullanici = new Admin("admin", "123456", new DateTime(1995, 1, 1), CinsiyetTipi.Erkek);
            }
            else if (ad == "uye" && sifre == "123456")
            {
                aktifKullanici = new Uye("uye", "123456", new DateTime(2006, 11, 23), CinsiyetTipi.Erkek, 1.72, 70);
            }

            if (aktifKullanici == null)
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // POLİMORFİZM: Gelen nesnenin Uye mi Admin mi olduğunu sormadan kendi panelini açtırıyoruz
            this.Hide();
            aktifKullanici.PanelAc();
        }

        private void KayitFormunuTemizle()
        {
            txtKayitAd.Clear();
            txtKayitSifre.Clear();
            dtpDogumTarihi.Value = new DateTime(2005, 1, 1);
            cmbCinsiyet.SelectedItem = CinsiyetTipi.Erkek;
            nudBoy.Value = 1.70m;
            nudHedefKilo.Value = 70.0m;
        }
    }
}