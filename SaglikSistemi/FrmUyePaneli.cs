using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SaglikSistemiSinifYapisi
{
    public partial class FrmUyePaneli : Form
    {
        private readonly Uye _aktifUye;
        private OdakOturumu _aktifOturum;
        private bool _cikisYapiliyor = false;

        public FrmUyePaneli(Uye aktifUye)
        {
            InitializeComponent();
            _aktifUye = aktifUye;
        }

        private void FrmUyePaneli_Load(object sender, EventArgs e)
        {
            lblHosgeldin.Text = $"Hoş geldin,\r\n{_aktifUye.KullaniciAdi}";
            PanelGoster(pnlOzet, btnMenuOzet);

            OzetEkraniniYenile();
            KiloTablosunuYenile();
            AliskanlikTablosunuYenile();
            OdakGecmisiniYenile();
            OdakEkraniHazirla();
        }

        // Sol menü geçiş motoru
        private void PanelGoster(Panel seciliPanel, Button aktifButon)
        {
            pnlOzet.Visible = false;
            pnlKilo.Visible = false;
            pnlAliskanlik.Visible = false;
            pnlOdak.Visible = false;

            btnMenuOzet.BackColor = Color.FromArgb(24, 58, 74);
            btnMenuKilo.BackColor = Color.FromArgb(24, 58, 74);
            btnMenuAliskanlik.BackColor = Color.FromArgb(24, 58, 74);
            btnMenuOdak.BackColor = Color.FromArgb(24, 58, 74);

            seciliPanel.Visible = true;
            aktifButon.BackColor = Color.FromArgb(32, 130, 115);

            if (seciliPanel == pnlOzet)
            {
                OzetEkraniniYenile();
            }
        }

        // ==========================================
        // 1. ÖZET PANELİ (Polimorfik Aktivite Akışı)
        // ==========================================
        private void OzetEkraniniYenile()
        {
            lblKartKiloDeger.Text = _aktifUye.GuncelKilo > 0
                ? $"{_aktifUye.GuncelKilo:0.0} kg"
                : "Veri Yok";

            lblKartHedefDeger.Text = _aktifUye.GuncelKilo > 0
                ? $"{_aktifUye.HedefeKalanKilo:0.0} kg"
                : $"Hedef: {_aktifUye.HedefKilo:0.0}";

            lblKartVkiDeger.Text = _aktifUye.VucutKitleEndeksi > 0
                ? _aktifUye.VucutKitleEndeksi.ToString("0.00")
                : "-";

            lstSonAktiviteler.Items.Clear();

            // Polimorfizm: KiloKaydi, Aliskanlik ve OdakOturumu tek arayüzden (IRaporlanabilir) okunur
            foreach (IRaporlanabilir aktivite in _aktifUye.TumAktiviteleriGetir())
            {
                lstSonAktiviteler.Items.Add($"[{aktivite.IslemTarihi:dd.MM.yyyy HH:mm}]  {aktivite.OzetBilgiGetir()}");
            }

            if (lstSonAktiviteler.Items.Count == 0)
            {
                lstSonAktiviteler.Items.Add("Henüz kayıtlı bir aktiviteniz bulunmuyor. Sol menüden ilk kaydınızı ekleyebilirsiniz.");
            }
        }

        // ==========================================
        // 2. KİLO TAKİP İŞLEMLERİ
        // ==========================================
        private void btnKiloEkle_Click(object sender, EventArgs e)
        {
            try
            {
                double girilenKilo = (double)nudYeniKilo.Value;
                DateTime secilenTarih = dtpKiloTarih.Value;

                if (secilenTarih > DateTime.Now)
                {
                    MessageBox.Show("Geleceğe yönelik kilo kaydı yapılamaz.", "Geçersiz Tarih", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }



                KiloKaydi yeniKayit = new KiloKaydi(_aktifUye.ID, girilenKilo, secilenTarih);
                VeritabaniYoneticisi.KiloKaydiEkle(yeniKayit);

                _aktifUye.KiloGecmisi.Insert(0, yeniKayit);

                KiloTablosunuYenile();
                OzetEkraniniYenile();

                MessageBox.Show("Kilo kaydı başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Geçersiz Değer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KiloTablosunuYenile()
        {
            dgvKiloGecmisi.DataSource = null;
            dgvKiloGecmisi.DataSource = _aktifUye.KiloGecmisi
                .OrderByDescending(k => k.Tarih)
                .Select(k => new
                {
                    Tarih = k.Tarih.ToString("dd.MM.yyyy"),
                    Kilo = $"{k.Kilo:0.0} kg",
                    Özet = k.OzetBilgiGetir()
                })
                .ToList();
        }

        // ==========================================
        // 3. ALIŞKANLIK TAKİP İŞLEMLERİ
        // ==========================================
        private void btnAliskanlikEkle_Click(object sender, EventArgs e)
        {
            try
            {
                Aliskanlik yeniAliskanlik = new Aliskanlik(_aktifUye.ID, txtAliskanlikAd.Text);
                VeritabaniYoneticisi.AliskanlikEkle(yeniAliskanlik);

                _aktifUye.AliskanlikGecmisi.Add(yeniAliskanlik);
                txtAliskanlikAd.Clear();

                AliskanlikTablosunuYenile();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Geçersiz Alışkanlık", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBugunTamamla_Click(object sender, EventArgs e)
        {
            if (dgvAliskanliklar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen listeden tamamlamak istediğiniz alışkanlığı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int seciliId = Convert.ToInt32(dgvAliskanliklar.SelectedRows[0].Cells["ID"].Value);
            Aliskanlik seciliAliskanlik = _aktifUye.AliskanlikGecmisi.FirstOrDefault(a => a.ID == seciliId);

            if (seciliAliskanlik == null) return;

            try
            {
                // Kesintisiz seri algoritması doğrudan nesne içinde çalışır
                seciliAliskanlik.BugunTamamla();
                VeritabaniYoneticisi.AliskanlikGuncelle(seciliAliskanlik);

                AliskanlikTablosunuYenile();
                OzetEkraniniYenile();

                MessageBox.Show(
                    $"Harika! '{seciliAliskanlik.AliskanlikAdi}' için güncel seriniz: {seciliAliskanlik.SeriSayaci} gün.",
                    "Seri Güncellendi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnAliskanlikSil_Click(object sender, EventArgs e)
        {
            if (dgvAliskanliklar.SelectedRows.Count == 0) return;

            int seciliId = Convert.ToInt32(dgvAliskanliklar.SelectedRows[0].Cells["ID"].Value);
            Aliskanlik seciliAliskanlik = _aktifUye.AliskanlikGecmisi.FirstOrDefault(a => a.ID == seciliId);
            if (seciliAliskanlik == null) return;

            var onay = MessageBox.Show(
                $"'{seciliAliskanlik.AliskanlikAdi}' alışkanlığını silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                VeritabaniYoneticisi.AliskanlikSil(seciliId);
                _aktifUye.AliskanlikGecmisi.Remove(seciliAliskanlik);
                AliskanlikTablosunuYenile();
                OzetEkraniniYenile();
            }
        }

        private void AliskanlikTablosunuYenile()
        {
            dgvAliskanliklar.DataSource = null;
            dgvAliskanliklar.DataSource = _aktifUye.AliskanlikGecmisi
                .Select(a => new
                {
                    a.ID,
                    Alışkanlık = a.AliskanlikAdi,
                    Seri = $"{a.SeriSayaci} Gün",
                    SonYapılma = a.SonYapilmaTarihi.HasValue ? a.SonYapilmaTarihi.Value.ToString("dd.MM.yyyy") : "Henüz Yapılmadı",
                    HaftalıkHedef = a.HaftalikSeriTamamlandiMi ? "7+ Gün Aktif" : "Devam Ediyor"
                })
                .ToList();

            if (dgvAliskanliklar.Columns["ID"] != null)
            {
                dgvAliskanliklar.Columns["ID"].Visible = false;
            }
        }

        // ==========================================
        // 4. ODAKLANMA PANELİ (POLİMORFİK SAYAÇ)
        // ==========================================
        private void OdakModDegisti(object sender, EventArgs e)
        {
            tmrOdak.Stop();
            _aktifOturum = null;

            bool pomodoroSecili = rbPomodoro.Checked;
            lblHedefDk.Visible = pomodoroSecili;
            nudHedefDk.Visible = pomodoroSecili;
            lblOdakKonu.Visible = !pomodoroSecili;
            txtOdakKonu.Visible = !pomodoroSecili;

            OdakEkraniHazirla();
        }

        private void OdakEkraniHazirla()
        {
            if (_aktifOturum != null && _aktifOturum.AktifMi) return;

            lblSureGosterge.Text = rbPomodoro.Checked
                ? $"{(int)nudHedefDk.Value:D2}:00"
                : "00:00:00";
        }

        private void btnOdakBaslat_Click(object sender, EventArgs e)
        {
            if (_aktifOturum == null)
            {
                _aktifOturum = rbPomodoro.Checked
                    ? (OdakOturumu)new Pomodoro(_aktifUye.ID, (int)nudHedefDk.Value)
                    : new Kronometre(_aktifUye.ID, txtOdakKonu.Text);
            }

            _aktifOturum.Baslat();
            tmrOdak.Start();
        }

        private void btnOdakDurdur_Click(object sender, EventArgs e)
        {
            tmrOdak.Stop();
            _aktifOturum?.Durdur();
        }

        private void btnOdakSifirla_Click(object sender, EventArgs e)
        {
            tmrOdak.Stop();
            _aktifOturum?.Sifirla();
            _aktifOturum = null;
            OdakEkraniHazirla();
        }

        private void tmrOdak_Tick(object sender, EventArgs e)
        {
            if (_aktifOturum == null) return;

            // Polimorfizm: Timer oturumun türünü bilmeden sadece ilerle ve metni getir der
            _aktifOturum.SaniyeIlerle();
            lblSureGosterge.Text = _aktifOturum.EkrandaGosterilecekSureGetir();

            if (_aktifOturum is Pomodoro pomodoro && pomodoro.TamamlandiMi)
            {
                tmrOdak.Stop();
                OturumuVeritabaninaKaydet();
                MessageBox.Show(
                    $"Tebrikler! {pomodoro.HedefSureDakika} dakikalık Pomodoro oturumu tamamlandı (+{pomodoro.OdakPuaniHesapla()} Puan).",
                    "Pomodoro Tamamlandı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void btnOdakKaydet_Click(object sender, EventArgs e)
        {
            if (_aktifOturum == null || _aktifOturum.GecenSureSaniye == 0)
            {
                MessageBox.Show("Kaydedilecek bir odak süresi bulunmuyor.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            tmrOdak.Stop();
            _aktifOturum.Durdur();
            OturumuVeritabaninaKaydet();

            MessageBox.Show("Odak oturumu veritabanına kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void OturumuVeritabaninaKaydet()
        {
            VeritabaniYoneticisi.OdakOturumuEkle(_aktifOturum);
            _aktifUye.OdakOturumlari.Insert(0, _aktifOturum);

            _aktifOturum = null;
            OdakEkraniHazirla();
            OdakGecmisiniYenile();
            OzetEkraniniYenile();
        }

        private void OdakGecmisiniYenile()
        {
            lstOdakGecmisi.Items.Clear();
            foreach (OdakOturumu oturum in _aktifUye.OdakOturumlari)
            {
                lstOdakGecmisi.Items.Add($"[{oturum.BaslangicZamani:dd.MM.yyyy HH:mm}]  {oturum.OzetBilgiGetir()}");
            }
        }

        // ==========================================
        // ÇIKIŞ VE FORM KAPANIŞ YÖNETİMİ
        // ==========================================
        private void btnCikis_Click(object sender, EventArgs e)
        {
            tmrOdak.Stop();
            _cikisYapiliyor = true;
            new FrmGiris().Show();
            this.Close();
        }

        private void FrmUyePaneli_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Üye çıkış butonuna değil de pencerenin X tuşuna bastıysa gizli FrmGiris'i de kapatır
            if (!_cikisYapiliyor)
            {
                Application.Exit();
            }
        }

        private void btnMenuOzet_Click(object sender, EventArgs e)
        {
            PanelGoster(pnlOzet, btnMenuOzet);
        }

        private void btnMenuKilo_Click(object sender, EventArgs e)
        {
            PanelGoster(pnlKilo, btnMenuKilo);
        }

        private void btnMenuAliskanlik_Click(object sender, EventArgs e)
        {
            PanelGoster(pnlAliskanlik, btnMenuAliskanlik);
        }

        private void btnMenuOdak_Click(object sender, EventArgs e)
        {
            PanelGoster(pnlOdak, btnMenuOdak);
        }

        private void nudHedefDk_ValueChanged(object sender, EventArgs e)
        {
            OdakEkraniHazirla();
        }

    }
}