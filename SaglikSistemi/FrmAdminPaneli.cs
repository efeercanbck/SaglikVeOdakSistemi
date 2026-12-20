using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SaglikSistemiSinifYapisi
{
    public partial class FrmAdminPaneli : Form
    {
        private readonly Admin _aktifAdmin;
        private List<Uye> _tumUyeler = new List<Uye>();
        private bool _cikisYapiliyor = false;

        public FrmAdminPaneli(Admin aktifAdmin)
        {
            InitializeComponent();
            _aktifAdmin = aktifAdmin;
        }

        private void FrmAdminPaneli_Load(object sender, EventArgs e)
        {
            lblHosgeldin.Text = $"Hoş geldin,\r\n{_aktifAdmin.KullaniciAdi}";
            PanelGoster(pnlGenel, btnMenuGenel);
            TumVerileriYenile();
        }

        private void PanelGoster(Panel seciliPanel, Button aktifButon)
        {
            pnlGenel.Visible = false;
            pnlUyeler.Visible = false;

            btnMenuGenel.BackColor = Color.FromArgb(24, 58, 74);
            btnMenuUyeler.BackColor = Color.FromArgb(24, 58, 74);

            seciliPanel.Visible = true;
            aktifButon.BackColor = Color.FromArgb(32, 130, 115);
        }

        private void btnMenuGenel_Click(object sender, EventArgs e)
        {
            PanelGoster(pnlGenel, btnMenuGenel);
            IstatistikleriYukle();
        }

        private void btnMenuUyeler_Click(object sender, EventArgs e)
        {
            PanelGoster(pnlUyeler, btnMenuUyeler);
            UyeTablosunuFiltrele();
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            TumVerileriYenile();
        }

        private void TumVerileriYenile()
        {
            _tumUyeler = _aktifAdmin.UyeleriListele();
            IstatistikleriYukle();
            UyeTablosunuFiltrele();
        }

        // ==========================================
        // 1. İSTATİSTİK VE DAĞILIM HESAPLAMA
        // ==========================================
        private void IstatistikleriYukle()
        {
            int toplamUye = _tumUyeler.Count;
            int aktifUye = _aktifAdmin.AktifUyeSayisiGetir(7);
            int seriUye = _aktifAdmin.HaftalikSeriUyeSayisiGetir(7);
            int yeniKayit = _aktifAdmin.YeniKayitOlanKullaniciSayisiGetir(30);
            int hedefeUlasan = _aktifAdmin.HedefeUlasanKisiSayisiGetir();
            double ortalamaYas = _aktifAdmin.OrtalamaYasGetir();
            string populerModul = _aktifAdmin.EnCokKullanilanModulGetir();
            int toplamOdakDk = _aktifAdmin.ToplamOdakSuresiGetir();

            lblToplamUyeDeger.Text = toplamUye.ToString();
            lblAktifUyeDeger.Text = aktifUye.ToString();
            lblSeriUyeDeger.Text = seriUye.ToString();
            lblYeniKayitDeger.Text = yeniKayit.ToString();
            lblHedefeUlasanDeger.Text = hedefeUlasan.ToString();
            lblOrtalamaYasDeger.Text = ortalamaYas.ToString("0.0");
            lblPopulerModulDeger.Text = populerModul;
            lblToplamOdakDeger.Text = $"{toplamOdakDk} dk";

            // Cinsiyet Dağılımı
            var (kadinYuzde, erkekYuzde) = _aktifAdmin.CinsiyetDagilimiGetir();
            double belirtilmemisYuzde = toplamUye == 0
                ? 0
                : Math.Max(0, Math.Round(100.0 - kadinYuzde - erkekYuzde, 1));

            lblKadinYuzde.Text = $"Kadın: %{kadinYuzde:0.0}";
            pbKadin.Value = Math.Max(0, Math.Min(100, (int)Math.Round(kadinYuzde)));

            lblErkekYuzde.Text = $"Erkek: %{erkekYuzde:0.0}";
            pbErkek.Value = Math.Max(0, Math.Min(100, (int)Math.Round(erkekYuzde)));

            lblBelirtilmemisNot.Text = $"Belirtilmemiş: %{belirtilmemisYuzde:0.0}";

            double wauOrani = toplamUye == 0 ? 0 : Math.Round((aktifUye * 100.0) / toplamUye, 1);
            lblAktiflikOraniNot.Text = $"Haftalık Aktiflik Oranı (WAU): %{wauOrani:0.0}";

            // Yaş Dağılımı
            Dictionary<string, int> yasGruplari = _aktifAdmin.YasDagilimiGetir();
            int barMaksimum = Math.Max(1, toplamUye);

            YasBarGuncelle(pbYas1, lblYasSayi1, yasGruplari["18 Altı"], barMaksimum);
            YasBarGuncelle(pbYas2, lblYasSayi2, yasGruplari["18-24"], barMaksimum);
            YasBarGuncelle(pbYas3, lblYasSayi3, yasGruplari["25-34"], barMaksimum);
            YasBarGuncelle(pbYas4, lblYasSayi4, yasGruplari["35-44"], barMaksimum);
            YasBarGuncelle(pbYas5, lblYasSayi5, yasGruplari["45+"], barMaksimum);
        }

        private void YasBarGuncelle(ProgressBar pb, Label lbl, int adet, int maksimum)
        {
            pb.Maximum = maksimum;
            pb.Value = Math.Max(0, Math.Min(maksimum, adet));
            lbl.Text = $"{adet} kişi";
        }

        // ==========================================
        // 2. ÜYE LİSTELEME, ARAMA, ODAK VE SİLME
        // ==========================================
        private void txtUyeAra_TextChanged(object sender, EventArgs e)
        {
            UyeTablosunuFiltrele();
        }

        private void btnAraTemizle_Click(object sender, EventArgs e)
        {
            txtUyeAra.Clear();
            txtUyeAra.Focus();
        }

        private void UyeTablosunuFiltrele()
        {
            string aramaMetni = txtUyeAra.Text.Trim();

            var filtrelenmis = string.IsNullOrEmpty(aramaMetni)
                ? _tumUyeler
                : _tumUyeler.Where(u => u.KullaniciAdi.IndexOf(aramaMetni, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

            dgvUyeler.DataSource = null;
            dgvUyeler.DataSource = filtrelenmis
                .Select(u => new
                {
                    u.ID,
                    KullanıcıAdı = u.KullaniciAdi,
                    Yaş = u.Yas,
                    Cinsiyet = u.Cinsiyet.ToString(),
                    GüncelKilo = u.GuncelKilo > 0 ? $"{u.GuncelKilo:0.0} kg" : "-",
                    HedefKilo = $"{u.HedefKilo:0.0} kg",
                    KayıtTarihi = u.KayitTarihi.ToString("dd.MM.yyyy")
                })
                .ToList();

            if (dgvUyeler.Columns["ID"] != null)
            {
                dgvUyeler.Columns["ID"].Visible = false;
            }

            lblListelenenSayi.Text = $"{filtrelenmis.Count} Üye Listelendi";
            SeciliUyeOdakBilgisiniGuncelle();
        }

        private void dgvUyeler_SelectionChanged(object sender, EventArgs e)
        {
            SeciliUyeOdakBilgisiniGuncelle();
        }

        private void btnSeciliOdakGoster_Click(object sender, EventArgs e)
        {
            if (dgvUyeler.SelectedRows.Count == 0 || dgvUyeler.Columns["ID"] == null)
            {
                MessageBox.Show("Lütfen listeden bir üye seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SeciliUyeOdakBilgisiniGuncelle();
        }

        private void SeciliUyeOdakBilgisiniGuncelle()
        {
            if (dgvUyeler.SelectedRows.Count == 0 || dgvUyeler.Columns["ID"] == null)
            {
                lblSeciliOdak.Text = "Seçili Üye Odak Süresi: Bir üye seçiniz";
                return;
            }

            object idDegeri = dgvUyeler.SelectedRows[0].Cells["ID"].Value;
            object adDegeri = dgvUyeler.SelectedRows[0].Cells["KullanıcıAdı"].Value;
            if (idDegeri == null || adDegeri == null) return;

            int uyeId = Convert.ToInt32(idDegeri);
            int odakDakika = _aktifAdmin.UyeOdakSuresiGetir(uyeId);
            lblSeciliOdak.Text = $"{adDegeri} — Toplam Odak: {odakDakika} dk";
        }

        private void btnUyeSil_Click(object sender, EventArgs e)
        {
            if (dgvUyeler.SelectedRows.Count == 0 || dgvUyeler.Columns["ID"] == null)
            {
                MessageBox.Show("Lütfen silmek istediğiniz üyeyi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int seciliId = Convert.ToInt32(dgvUyeler.SelectedRows[0].Cells["ID"].Value);
            string seciliAd = dgvUyeler.SelectedRows[0].Cells["KullanıcıAdı"].Value?.ToString() ?? "Seçili üye";

            var onay = MessageBox.Show(
                $"'{seciliAd}' hesabını ve bu üyeye ait tüm kilo, alışkanlık ve odak kayıtlarını silmek istediğinize emin misiniz?",
                "Üye Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (onay == DialogResult.Yes)
            {
                if (_aktifAdmin.UyeSil(seciliId))
                {
                    TumVerileriYenile();
                    MessageBox.Show("Üye ve ilişkili kayıtlar başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Üye silinemedi. Lütfen verileri yenileyip tekrar deneyiniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ==========================================
        // ÇIKIŞ VE FORM KAPANIŞ YÖNETİMİ
        // ==========================================
        private void btnCikis_Click(object sender, EventArgs e)
        {
            _cikisYapiliyor = true;
            new FrmGiris().Show();
            this.Close();
        }

        private void FrmAdminPaneli_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!_cikisYapiliyor)
            {
                Application.Exit();
            }
        }
    }
}