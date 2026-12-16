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
            VeritabaniYoneticisi.VeritabaniniHazirla();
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
                VeritabaniYoneticisi.UyeEkle(yeniUye);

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

            Kullanici aktifKullanici = VeritabaniYoneticisi.GirisYap(ad, sifre);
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