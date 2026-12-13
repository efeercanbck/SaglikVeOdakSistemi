using System;
using System.Drawing;
using System.Windows.Forms;

namespace SaglikSistemiSinifYapisi
{
    partial class FrmGiris
    {
        private System.ComponentModel.IContainer components = null;

        // Ana Paneller
        private Panel pnlSolMarka;
        private Panel pnlGiris;
        private Panel pnlKayit;

        // Sol Marka Paneli Bileşenleri
        private Label lblUygulamaAdi;
        private Label lblSlogan;
        private Label lblAltBilgi;

        // Giriş Paneli Bileşenleri
        private Label lblGirisBaslik;
        private Label lblGirisAd;
        private TextBox txtGirisAd;
        private Label lblGirisSifre;
        private TextBox txtGirisSifre;
        private CheckBox chkSifreGoster;
        private Button btnGirisYap;
        private Button btnKayitEkraninaGit;

        // Kayıt Paneli Bileşenleri
        private Label lblKayitBaslik;
        private Label lblKayitAd;
        private TextBox txtKayitAd;
        private Label lblKayitSifre;
        private TextBox txtKayitSifre;
        private Label lblDogumTarihi;
        private DateTimePicker dtpDogumTarihi;
        private Label lblCinsiyet;
        private ComboBox cmbCinsiyet;
        private Label lblBoy;
        private NumericUpDown nudBoy;
        private Label lblHedefKilo;
        private NumericUpDown nudHedefKilo;
        private Button btnKaydiTamamla;
        private Button btnGirisEkraninaDon;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlSolMarka = new Panel();
            lblAltBilgi = new Label();
            lblSlogan = new Label();
            lblUygulamaAdi = new Label();
            pnlGiris = new Panel();
            btnKayitEkraninaGit = new Button();
            btnGirisYap = new Button();
            chkSifreGoster = new CheckBox();
            txtGirisSifre = new TextBox();
            lblGirisSifre = new Label();
            txtGirisAd = new TextBox();
            lblGirisAd = new Label();
            lblGirisBaslik = new Label();
            pnlKayit = new Panel();
            btnGirisEkraninaDon = new Button();
            btnKaydiTamamla = new Button();
            nudHedefKilo = new NumericUpDown();
            lblHedefKilo = new Label();
            nudBoy = new NumericUpDown();
            lblBoy = new Label();
            cmbCinsiyet = new ComboBox();
            lblCinsiyet = new Label();
            dtpDogumTarihi = new DateTimePicker();
            lblDogumTarihi = new Label();
            txtKayitSifre = new TextBox();
            lblKayitSifre = new Label();
            txtKayitAd = new TextBox();
            lblKayitAd = new Label();
            lblKayitBaslik = new Label();
            pnlSolMarka.SuspendLayout();
            pnlGiris.SuspendLayout();
            pnlKayit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudHedefKilo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudBoy).BeginInit();
            SuspendLayout();
            // 
            // pnlSolMarka
            // 
            pnlSolMarka.BackColor = Color.FromArgb(24, 58, 74);
            pnlSolMarka.Controls.Add(lblAltBilgi);
            pnlSolMarka.Controls.Add(lblSlogan);
            pnlSolMarka.Controls.Add(lblUygulamaAdi);
            pnlSolMarka.Dock = DockStyle.Left;
            pnlSolMarka.Location = new Point(0, 0);
            pnlSolMarka.Name = "pnlSolMarka";
            pnlSolMarka.Size = new Size(340, 540);
            pnlSolMarka.TabIndex = 0;
            // 
            // lblAltBilgi
            // 
            lblAltBilgi.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblAltBilgi.ForeColor = Color.FromArgb(140, 175, 190);
            lblAltBilgi.Location = new Point(32, 485);
            lblAltBilgi.Name = "lblAltBilgi";
            lblAltBilgi.Size = new Size(270, 25);
            lblAltBilgi.TabIndex = 0;
            lblAltBilgi.Text = "Sağlık ve Odak Sistemi v1.0";
            // 
            // lblSlogan
            // 
            lblSlogan.Font = new Font("Segoe UI", 10.5F);
            lblSlogan.ForeColor = Color.FromArgb(190, 215, 225);
            lblSlogan.Location = new Point(32, 298);
            lblSlogan.Name = "lblSlogan";
            lblSlogan.Size = new Size(275, 107);
            lblSlogan.TabIndex = 1;
            lblSlogan.Text = "Kilo gelişimini takip et, alışkanlık zincirini koru ve odak oturumlarıyla verimini zirveye taşı.";
            // 
            // lblUygulamaAdi
            // 
            lblUygulamaAdi.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblUygulamaAdi.ForeColor = Color.White;
            lblUygulamaAdi.Location = new Point(60, 65);
            lblUygulamaAdi.Name = "lblUygulamaAdi";
            lblUygulamaAdi.Size = new Size(201, 201);
            lblUygulamaAdi.TabIndex = 2;
            lblUygulamaAdi.Text = "SOS Sağlık ve Odak Sistemi";
            lblUygulamaAdi.TextAlign = ContentAlignment.TopCenter;
            // 
            // pnlGiris
            // 
            pnlGiris.BackColor = Color.White;
            pnlGiris.Controls.Add(btnKayitEkraninaGit);
            pnlGiris.Controls.Add(btnGirisYap);
            pnlGiris.Controls.Add(chkSifreGoster);
            pnlGiris.Controls.Add(txtGirisSifre);
            pnlGiris.Controls.Add(lblGirisSifre);
            pnlGiris.Controls.Add(txtGirisAd);
            pnlGiris.Controls.Add(lblGirisAd);
            pnlGiris.Controls.Add(lblGirisBaslik);
            pnlGiris.Location = new Point(340, 0);
            pnlGiris.Name = "pnlGiris";
            pnlGiris.Size = new Size(460, 540);
            pnlGiris.TabIndex = 1;
            // 
            // btnKayitEkraninaGit
            // 
            btnKayitEkraninaGit.BackColor = Color.FromArgb(240, 244, 248);
            btnKayitEkraninaGit.Cursor = Cursors.Hand;
            btnKayitEkraninaGit.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 220);
            btnKayitEkraninaGit.FlatStyle = FlatStyle.Flat;
            btnKayitEkraninaGit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnKayitEkraninaGit.ForeColor = Color.FromArgb(24, 58, 74);
            btnKayitEkraninaGit.Location = new Point(55, 390);
            btnKayitEkraninaGit.Name = "btnKayitEkraninaGit";
            btnKayitEkraninaGit.Size = new Size(340, 38);
            btnKayitEkraninaGit.TabIndex = 0;
            btnKayitEkraninaGit.Text = "Hesabın yok mu? Hemen Kayıt Ol";
            btnKayitEkraninaGit.UseVisualStyleBackColor = false;
            btnKayitEkraninaGit.Click += btnKayitEkraninaGit_Click;
            // 
            // btnGirisYap
            // 
            btnGirisYap.BackColor = Color.FromArgb(32, 130, 115);
            btnGirisYap.Cursor = Cursors.Hand;
            btnGirisYap.FlatAppearance.BorderSize = 0;
            btnGirisYap.FlatStyle = FlatStyle.Flat;
            btnGirisYap.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnGirisYap.ForeColor = Color.White;
            btnGirisYap.Location = new Point(55, 330);
            btnGirisYap.Name = "btnGirisYap";
            btnGirisYap.Size = new Size(340, 44);
            btnGirisYap.TabIndex = 1;
            btnGirisYap.Text = "Giriş Yap";
            btnGirisYap.UseVisualStyleBackColor = false;
            btnGirisYap.Click += btnGirisYap_Click;
            // 
            // chkSifreGoster
            // 
            chkSifreGoster.Font = new Font("Segoe UI", 9F);
            chkSifreGoster.ForeColor = Color.DimGray;
            chkSifreGoster.Location = new Point(55, 282);
            chkSifreGoster.Name = "chkSifreGoster";
            chkSifreGoster.Size = new Size(150, 24);
            chkSifreGoster.TabIndex = 2;
            chkSifreGoster.Text = "Şifreyi Göster";
            chkSifreGoster.CheckedChanged += chkSifreGoster_CheckedChanged;
            // 
            // txtGirisSifre
            // 
            txtGirisSifre.Font = new Font("Segoe UI", 11F);
            txtGirisSifre.Location = new Point(55, 242);
            txtGirisSifre.Name = "txtGirisSifre";
            txtGirisSifre.Size = new Size(340, 32);
            txtGirisSifre.TabIndex = 3;
            txtGirisSifre.UseSystemPasswordChar = true;
            // 
            // lblGirisSifre
            // 
            lblGirisSifre.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGirisSifre.ForeColor = Color.FromArgb(64, 64, 64);
            lblGirisSifre.Location = new Point(55, 215);
            lblGirisSifre.Name = "lblGirisSifre";
            lblGirisSifre.Size = new Size(200, 22);
            lblGirisSifre.TabIndex = 4;
            lblGirisSifre.Text = "Şifre";
            // 
            // txtGirisAd
            // 
            txtGirisAd.Font = new Font("Segoe UI", 11F);
            txtGirisAd.Location = new Point(55, 162);
            txtGirisAd.Name = "txtGirisAd";
            txtGirisAd.Size = new Size(340, 32);
            txtGirisAd.TabIndex = 5;
            // 
            // lblGirisAd
            // 
            lblGirisAd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGirisAd.ForeColor = Color.FromArgb(64, 64, 64);
            lblGirisAd.Location = new Point(55, 135);
            lblGirisAd.Name = "lblGirisAd";
            lblGirisAd.Size = new Size(200, 22);
            lblGirisAd.TabIndex = 6;
            lblGirisAd.Text = "Kullanıcı Adı";
            // 
            // lblGirisBaslik
            // 
            lblGirisBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblGirisBaslik.ForeColor = Color.FromArgb(24, 58, 74);
            lblGirisBaslik.Location = new Point(55, 65);
            lblGirisBaslik.Name = "lblGirisBaslik";
            lblGirisBaslik.Size = new Size(340, 40);
            lblGirisBaslik.TabIndex = 7;
            lblGirisBaslik.Text = "Hesabına Giriş Yap";
            // 
            // pnlKayit
            // 
            pnlKayit.BackColor = Color.White;
            pnlKayit.Controls.Add(btnGirisEkraninaDon);
            pnlKayit.Controls.Add(btnKaydiTamamla);
            pnlKayit.Controls.Add(nudHedefKilo);
            pnlKayit.Controls.Add(lblHedefKilo);
            pnlKayit.Controls.Add(nudBoy);
            pnlKayit.Controls.Add(lblBoy);
            pnlKayit.Controls.Add(cmbCinsiyet);
            pnlKayit.Controls.Add(lblCinsiyet);
            pnlKayit.Controls.Add(dtpDogumTarihi);
            pnlKayit.Controls.Add(lblDogumTarihi);
            pnlKayit.Controls.Add(txtKayitSifre);
            pnlKayit.Controls.Add(lblKayitSifre);
            pnlKayit.Controls.Add(txtKayitAd);
            pnlKayit.Controls.Add(lblKayitAd);
            pnlKayit.Controls.Add(lblKayitBaslik);
            pnlKayit.Location = new Point(340, 0);
            pnlKayit.Name = "pnlKayit";
            pnlKayit.Size = new Size(460, 540);
            pnlKayit.TabIndex = 2;
            pnlKayit.Visible = false;
            // 
            // btnGirisEkraninaDon
            // 
            btnGirisEkraninaDon.BackColor = Color.FromArgb(240, 244, 248);
            btnGirisEkraninaDon.Cursor = Cursors.Hand;
            btnGirisEkraninaDon.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 220);
            btnGirisEkraninaDon.FlatStyle = FlatStyle.Flat;
            btnGirisEkraninaDon.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnGirisEkraninaDon.ForeColor = Color.FromArgb(24, 58, 74);
            btnGirisEkraninaDon.Location = new Point(55, 405);
            btnGirisEkraninaDon.Name = "btnGirisEkraninaDon";
            btnGirisEkraninaDon.Size = new Size(340, 38);
            btnGirisEkraninaDon.TabIndex = 0;
            btnGirisEkraninaDon.Text = "← Giriş Ekranına Geri Dön";
            btnGirisEkraninaDon.UseVisualStyleBackColor = false;
            btnGirisEkraninaDon.Click += btnGirisEkraninaDon_Click;
            // 
            // btnKaydiTamamla
            // 
            btnKaydiTamamla.BackColor = Color.FromArgb(32, 130, 115);
            btnKaydiTamamla.Cursor = Cursors.Hand;
            btnKaydiTamamla.FlatAppearance.BorderSize = 0;
            btnKaydiTamamla.FlatStyle = FlatStyle.Flat;
            btnKaydiTamamla.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnKaydiTamamla.ForeColor = Color.White;
            btnKaydiTamamla.Location = new Point(55, 345);
            btnKaydiTamamla.Name = "btnKaydiTamamla";
            btnKaydiTamamla.Size = new Size(340, 44);
            btnKaydiTamamla.TabIndex = 1;
            btnKaydiTamamla.Text = "Kaydı Tamamla";
            btnKaydiTamamla.UseVisualStyleBackColor = false;
            btnKaydiTamamla.Click += btnKaydiTamamla_Click;
            // 
            // nudHedefKilo
            // 
            nudHedefKilo.DecimalPlaces = 1;
            nudHedefKilo.Font = new Font("Segoe UI", 10F);
            nudHedefKilo.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudHedefKilo.Location = new Point(235, 283);
            nudHedefKilo.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            nudHedefKilo.Minimum = new decimal(new int[] { 30, 0, 0, 0 });
            nudHedefKilo.Name = "nudHedefKilo";
            nudHedefKilo.Size = new Size(160, 30);
            nudHedefKilo.TabIndex = 2;
            nudHedefKilo.Value = new decimal(new int[] { 70, 0, 0, 0 });
            // 
            // lblHedefKilo
            // 
            lblHedefKilo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblHedefKilo.Location = new Point(235, 260);
            lblHedefKilo.Name = "lblHedefKilo";
            lblHedefKilo.Size = new Size(160, 20);
            lblHedefKilo.TabIndex = 3;
            lblHedefKilo.Text = "Hedef Kilo (kg)";
            // 
            // nudBoy
            // 
            nudBoy.DecimalPlaces = 2;
            nudBoy.Font = new Font("Segoe UI", 10F);
            nudBoy.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            nudBoy.Location = new Point(55, 283);
            nudBoy.Maximum = new decimal(new int[] { 3, 0, 0, 0 });
            nudBoy.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudBoy.Name = "nudBoy";
            nudBoy.Size = new Size(160, 30);
            nudBoy.TabIndex = 4;
            nudBoy.Value = new decimal(new int[] { 170, 0, 0, 131072 });
            // 
            // lblBoy
            // 
            lblBoy.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblBoy.Location = new Point(55, 260);
            lblBoy.Name = "lblBoy";
            lblBoy.Size = new Size(155, 20);
            lblBoy.TabIndex = 5;
            lblBoy.Text = "Boy (Metre - Örn: 1,72)";
            // 
            // cmbCinsiyet
            // 
            cmbCinsiyet.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCinsiyet.Font = new Font("Segoe UI", 9.5F);
            cmbCinsiyet.Location = new Point(235, 218);
            cmbCinsiyet.Name = "cmbCinsiyet";
            cmbCinsiyet.Size = new Size(160, 29);
            cmbCinsiyet.TabIndex = 6;
            // 
            // lblCinsiyet
            // 
            lblCinsiyet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCinsiyet.Location = new Point(235, 195);
            lblCinsiyet.Name = "lblCinsiyet";
            lblCinsiyet.Size = new Size(155, 20);
            lblCinsiyet.TabIndex = 7;
            lblCinsiyet.Text = "Cinsiyet";
            // 
            // dtpDogumTarihi
            // 
            dtpDogumTarihi.Font = new Font("Segoe UI", 9.5F);
            dtpDogumTarihi.Format = DateTimePickerFormat.Short;
            dtpDogumTarihi.Location = new Point(55, 218);
            dtpDogumTarihi.Name = "dtpDogumTarihi";
            dtpDogumTarihi.Size = new Size(160, 29);
            dtpDogumTarihi.TabIndex = 8;
            dtpDogumTarihi.Value = new DateTime(2005, 1, 1, 0, 0, 0, 0);
            // 
            // lblDogumTarihi
            // 
            lblDogumTarihi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDogumTarihi.Location = new Point(55, 195);
            lblDogumTarihi.Name = "lblDogumTarihi";
            lblDogumTarihi.Size = new Size(155, 20);
            lblDogumTarihi.TabIndex = 9;
            lblDogumTarihi.Text = "Doğum Tarihi";
            // 
            // txtKayitSifre
            // 
            txtKayitSifre.Font = new Font("Segoe UI", 10F);
            txtKayitSifre.Location = new Point(55, 155);
            txtKayitSifre.Name = "txtKayitSifre";
            txtKayitSifre.Size = new Size(340, 30);
            txtKayitSifre.TabIndex = 10;
            txtKayitSifre.UseSystemPasswordChar = true;
            // 
            // lblKayitSifre
            // 
            lblKayitSifre.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblKayitSifre.Location = new Point(55, 132);
            lblKayitSifre.Name = "lblKayitSifre";
            lblKayitSifre.Size = new Size(160, 20);
            lblKayitSifre.TabIndex = 11;
            lblKayitSifre.Text = "Şifre (6-20 krk)";
            // 
            // txtKayitAd
            // 
            txtKayitAd.Font = new Font("Segoe UI", 10F);
            txtKayitAd.Location = new Point(55, 95);
            txtKayitAd.Name = "txtKayitAd";
            txtKayitAd.Size = new Size(340, 30);
            txtKayitAd.TabIndex = 12;
            // 
            // lblKayitAd
            // 
            lblKayitAd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblKayitAd.Location = new Point(55, 72);
            lblKayitAd.Name = "lblKayitAd";
            lblKayitAd.Size = new Size(160, 20);
            lblKayitAd.TabIndex = 13;
            lblKayitAd.Text = "Kullanıcı Adı (3-20 krk)";
            // 
            // lblKayitBaslik
            // 
            lblKayitBaslik.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblKayitBaslik.ForeColor = Color.FromArgb(24, 58, 74);
            lblKayitBaslik.Location = new Point(55, 25);
            lblKayitBaslik.Name = "lblKayitBaslik";
            lblKayitBaslik.Size = new Size(340, 35);
            lblKayitBaslik.TabIndex = 14;
            lblKayitBaslik.Text = "Yeni Üye Kaydı";
            // 
            // FrmGiris
            // 
            AcceptButton = btnGirisYap;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 540);
            Controls.Add(pnlKayit);
            Controls.Add(pnlGiris);
            Controls.Add(pnlSolMarka);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmGiris";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SOS - Giriş ve Kayıt Sistemi";
            Load += FrmGiris_Load;
            pnlSolMarka.ResumeLayout(false);
            pnlGiris.ResumeLayout(false);
            pnlGiris.PerformLayout();
            pnlKayit.ResumeLayout(false);
            pnlKayit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudHedefKilo).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudBoy).EndInit();
            ResumeLayout(false);
        }
    }
}