using System;
using System.Drawing;
using System.Windows.Forms;

namespace SaglikSistemiSinifYapisi
{
    partial class FrmUyePaneli
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlSolMenu;
        private Label lblLogo;
        private Label lblHosgeldin;
        private Button btnMenuOzet;
        private Button btnMenuKilo;
        private Button btnMenuAliskanlik;
        private Button btnMenuOdak;
        private Button btnCikis;

        private Panel pnlOzet;
        private Label lblOzetBaslik;
        private Panel pnlKartKilo;
        private Label lblKartKiloBaslik;
        private Label lblKartKiloDeger;
        private Panel pnlKartHedef;
        private Label lblKartHedefBaslik;
        private Label lblKartHedefDeger;
        private Panel pnlKartVki;
        private Label lblKartVkiBaslik;
        private Label lblKartVkiDeger;
        private Label lblAktivitelerBaslik;
        private ListBox lstSonAktiviteler;

        private Panel pnlKilo;
        private Label lblKiloBaslik;
        private Panel pnlKiloForm;
        private Label lblYeniKilo;
        private NumericUpDown nudYeniKilo;
        private Label lblKiloTarih;
        private DateTimePicker dtpKiloTarih;
        private Button btnKiloEkle;
        private DataGridView dgvKiloGecmisi;

        private Panel pnlAliskanlik;
        private Label lblAliskanlikBaslik;
        private Panel pnlAliskanlikForm;
        private Label lblAliskanlikAd;
        private TextBox txtAliskanlikAd;
        private Button btnAliskanlikEkle;
        private DataGridView dgvAliskanliklar;
        private Button btnBugunTamamla;
        private Button btnAliskanlikSil;

        private Panel pnlOdak;
        private Label lblOdakBaslik;
        private Panel pnlOdakMod;
        private RadioButton rbPomodoro;
        private RadioButton rbKronometre;
        private Label lblHedefDk;
        private NumericUpDown nudHedefDk;
        private Label lblOdakKonu;
        private TextBox txtOdakKonu;
        private Panel pnlSayacKart;
        private Label lblSureGosterge;
        private Button btnOdakBaslat;
        private Button btnOdakDurdur;
        private Button btnOdakSifirla;
        private Button btnOdakKaydet;
        private Label lblOdakGecmisBaslik;
        private ListBox lstOdakGecmisi;
        private System.Windows.Forms.Timer tmrOdak;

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
            components = new System.ComponentModel.Container();
            tmrOdak = new System.Windows.Forms.Timer(components);
            pnlSolMenu = new Panel();
            lblLogo = new Label();
            lblHosgeldin = new Label();
            btnMenuOzet = new Button();
            btnMenuKilo = new Button();
            btnMenuAliskanlik = new Button();
            btnMenuOdak = new Button();
            btnCikis = new Button();
            pnlOzet = new Panel();
            lblOzetBaslik = new Label();
            pnlKartKilo = new Panel();
            lblKartKiloBaslik = new Label();
            lblKartKiloDeger = new Label();
            pnlKartHedef = new Panel();
            lblKartHedefBaslik = new Label();
            lblKartHedefDeger = new Label();
            pnlKartVki = new Panel();
            lblKartVkiBaslik = new Label();
            lblKartVkiDeger = new Label();
            lblAktivitelerBaslik = new Label();
            lstSonAktiviteler = new ListBox();
            pnlKilo = new Panel();
            lblKiloBaslik = new Label();
            pnlKiloForm = new Panel();
            lblYeniKilo = new Label();
            nudYeniKilo = new NumericUpDown();
            lblKiloTarih = new Label();
            dtpKiloTarih = new DateTimePicker();
            btnKiloEkle = new Button();
            dgvKiloGecmisi = new DataGridView();
            pnlAliskanlik = new Panel();
            lblAliskanlikBaslik = new Label();
            pnlAliskanlikForm = new Panel();
            lblAliskanlikAd = new Label();
            txtAliskanlikAd = new TextBox();
            btnAliskanlikEkle = new Button();
            dgvAliskanliklar = new DataGridView();
            btnBugunTamamla = new Button();
            btnAliskanlikSil = new Button();
            pnlOdak = new Panel();
            lblOdakBaslik = new Label();
            pnlOdakMod = new Panel();
            rbPomodoro = new RadioButton();
            rbKronometre = new RadioButton();
            lblHedefDk = new Label();
            nudHedefDk = new NumericUpDown();
            lblOdakKonu = new Label();
            txtOdakKonu = new TextBox();
            pnlSayacKart = new Panel();
            lblSureGosterge = new Label();
            btnOdakBaslat = new Button();
            btnOdakDurdur = new Button();
            btnOdakSifirla = new Button();
            btnOdakKaydet = new Button();
            lblOdakGecmisBaslik = new Label();
            lstOdakGecmisi = new ListBox();
            pnlSolMenu.SuspendLayout();
            pnlOzet.SuspendLayout();
            pnlKartKilo.SuspendLayout();
            pnlKartHedef.SuspendLayout();
            pnlKartVki.SuspendLayout();
            pnlKilo.SuspendLayout();
            pnlKiloForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudYeniKilo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvKiloGecmisi).BeginInit();
            pnlAliskanlik.SuspendLayout();
            pnlAliskanlikForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAliskanliklar).BeginInit();
            pnlOdak.SuspendLayout();
            pnlOdakMod.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudHedefDk).BeginInit();
            pnlSayacKart.SuspendLayout();
            SuspendLayout();
            // 
            // tmrOdak
            // 
            tmrOdak.Interval = 1000;
            tmrOdak.Tick += tmrOdak_Tick;
            // 
            // pnlSolMenu
            // 
            pnlSolMenu.BackColor = Color.FromArgb(24, 58, 74);
            pnlSolMenu.Controls.Add(lblLogo);
            pnlSolMenu.Controls.Add(lblHosgeldin);
            pnlSolMenu.Controls.Add(btnMenuOzet);
            pnlSolMenu.Controls.Add(btnMenuKilo);
            pnlSolMenu.Controls.Add(btnMenuAliskanlik);
            pnlSolMenu.Controls.Add(btnMenuOdak);
            pnlSolMenu.Controls.Add(btnCikis);
            pnlSolMenu.Dock = DockStyle.Left;
            pnlSolMenu.Location = new Point(0, 0);
            pnlSolMenu.Name = "pnlSolMenu";
            pnlSolMenu.Size = new Size(220, 620);
            pnlSolMenu.TabIndex = 4;
            // 
            // lblLogo
            // 
            lblLogo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(20, 22);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(180, 34);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "SOS";
            // 
            // lblHosgeldin
            // 
            lblHosgeldin.Font = new Font("Segoe UI", 9.5F);
            lblHosgeldin.ForeColor = Color.FromArgb(180, 210, 220);
            lblHosgeldin.Location = new Point(20, 58);
            lblHosgeldin.Name = "lblHosgeldin";
            lblHosgeldin.Size = new Size(180, 27);
            lblHosgeldin.TabIndex = 1;
            lblHosgeldin.Text = "Hoş geldin, Üye";
            // 
            // btnMenuOzet
            // 
            btnMenuOzet.BackColor = Color.FromArgb(24, 58, 74);
            btnMenuOzet.Cursor = Cursors.Hand;
            btnMenuOzet.FlatAppearance.BorderSize = 0;
            btnMenuOzet.FlatStyle = FlatStyle.Flat;
            btnMenuOzet.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnMenuOzet.ForeColor = Color.White;
            btnMenuOzet.Location = new Point(15, 125);
            btnMenuOzet.Name = "btnMenuOzet";
            btnMenuOzet.Padding = new Padding(12, 0, 0, 0);
            btnMenuOzet.Size = new Size(190, 44);
            btnMenuOzet.TabIndex = 2;
            btnMenuOzet.Text = "Genel Özet";
            btnMenuOzet.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuOzet.UseVisualStyleBackColor = false;
            btnMenuOzet.Click += btnMenuOzet_Click;
            // 
            // btnMenuKilo
            // 
            btnMenuKilo.BackColor = Color.FromArgb(24, 58, 74);
            btnMenuKilo.Cursor = Cursors.Hand;
            btnMenuKilo.FlatAppearance.BorderSize = 0;
            btnMenuKilo.FlatStyle = FlatStyle.Flat;
            btnMenuKilo.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnMenuKilo.ForeColor = Color.White;
            btnMenuKilo.Location = new Point(15, 178);
            btnMenuKilo.Name = "btnMenuKilo";
            btnMenuKilo.Padding = new Padding(12, 0, 0, 0);
            btnMenuKilo.Size = new Size(190, 44);
            btnMenuKilo.TabIndex = 3;
            btnMenuKilo.Text = "Kilo Takibi";
            btnMenuKilo.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuKilo.UseVisualStyleBackColor = false;
            btnMenuKilo.Click += btnMenuKilo_Click;
            // 
            // btnMenuAliskanlik
            // 
            btnMenuAliskanlik.BackColor = Color.FromArgb(24, 58, 74);
            btnMenuAliskanlik.Cursor = Cursors.Hand;
            btnMenuAliskanlik.FlatAppearance.BorderSize = 0;
            btnMenuAliskanlik.FlatStyle = FlatStyle.Flat;
            btnMenuAliskanlik.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnMenuAliskanlik.ForeColor = Color.White;
            btnMenuAliskanlik.Location = new Point(15, 231);
            btnMenuAliskanlik.Name = "btnMenuAliskanlik";
            btnMenuAliskanlik.Padding = new Padding(12, 0, 0, 0);
            btnMenuAliskanlik.Size = new Size(190, 44);
            btnMenuAliskanlik.TabIndex = 4;
            btnMenuAliskanlik.Text = "Alışkanlıklar";
            btnMenuAliskanlik.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuAliskanlik.UseVisualStyleBackColor = false;
            btnMenuAliskanlik.Click += btnMenuAliskanlik_Click;
            // 
            // btnMenuOdak
            // 
            btnMenuOdak.BackColor = Color.FromArgb(24, 58, 74);
            btnMenuOdak.Cursor = Cursors.Hand;
            btnMenuOdak.FlatAppearance.BorderSize = 0;
            btnMenuOdak.FlatStyle = FlatStyle.Flat;
            btnMenuOdak.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnMenuOdak.ForeColor = Color.White;
            btnMenuOdak.Location = new Point(15, 284);
            btnMenuOdak.Name = "btnMenuOdak";
            btnMenuOdak.Padding = new Padding(12, 0, 0, 0);
            btnMenuOdak.Size = new Size(190, 44);
            btnMenuOdak.TabIndex = 5;
            btnMenuOdak.Text = "Odaklanma";
            btnMenuOdak.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuOdak.UseVisualStyleBackColor = false;
            btnMenuOdak.Click += btnMenuOdak_Click;
            // 
            // btnCikis
            // 
            btnCikis.BackColor = Color.FromArgb(180, 55, 65);
            btnCikis.Cursor = Cursors.Hand;
            btnCikis.FlatAppearance.BorderSize = 0;
            btnCikis.FlatStyle = FlatStyle.Flat;
            btnCikis.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCikis.ForeColor = Color.White;
            btnCikis.Location = new Point(15, 555);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(190, 42);
            btnCikis.TabIndex = 6;
            btnCikis.Text = "Çıkış Yap";
            btnCikis.UseVisualStyleBackColor = false;
            btnCikis.Click += btnCikis_Click;
            // 
            // pnlOzet
            // 
            pnlOzet.BackColor = Color.FromArgb(244, 247, 249);
            pnlOzet.Controls.Add(lblOzetBaslik);
            pnlOzet.Controls.Add(pnlKartKilo);
            pnlOzet.Controls.Add(pnlKartHedef);
            pnlOzet.Controls.Add(pnlKartVki);
            pnlOzet.Controls.Add(lblAktivitelerBaslik);
            pnlOzet.Controls.Add(lstSonAktiviteler);
            pnlOzet.Location = new Point(220, 0);
            pnlOzet.Name = "pnlOzet";
            pnlOzet.Size = new Size(780, 620);
            pnlOzet.TabIndex = 3;
            // 
            // lblOzetBaslik
            // 
            lblOzetBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblOzetBaslik.ForeColor = Color.FromArgb(24, 58, 74);
            lblOzetBaslik.Location = new Point(30, 19);
            lblOzetBaslik.Name = "lblOzetBaslik";
            lblOzetBaslik.Size = new Size(450, 53);
            lblOzetBaslik.TabIndex = 0;
            lblOzetBaslik.Text = "Sağlık ve Aktivite Özeti";
            // 
            // pnlKartKilo
            // 
            pnlKartKilo.BackColor = Color.White;
            pnlKartKilo.Controls.Add(lblKartKiloBaslik);
            pnlKartKilo.Controls.Add(lblKartKiloDeger);
            pnlKartKilo.Location = new Point(30, 80);
            pnlKartKilo.Name = "pnlKartKilo";
            pnlKartKilo.Size = new Size(225, 110);
            pnlKartKilo.TabIndex = 1;
            // 
            // lblKartKiloBaslik
            // 
            lblKartKiloBaslik.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblKartKiloBaslik.ForeColor = Color.Gray;
            lblKartKiloBaslik.Location = new Point(18, 18);
            lblKartKiloBaslik.Name = "lblKartKiloBaslik";
            lblKartKiloBaslik.Size = new Size(190, 20);
            lblKartKiloBaslik.TabIndex = 0;
            lblKartKiloBaslik.Text = "GÜNCEL KİLO";
            // 
            // lblKartKiloDeger
            // 
            lblKartKiloDeger.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblKartKiloDeger.ForeColor = Color.FromArgb(32, 130, 115);
            lblKartKiloDeger.Location = new Point(18, 46);
            lblKartKiloDeger.Name = "lblKartKiloDeger";
            lblKartKiloDeger.Size = new Size(190, 51);
            lblKartKiloDeger.TabIndex = 1;
            lblKartKiloDeger.Text = "0 kg";
            // 
            // pnlKartHedef
            // 
            pnlKartHedef.BackColor = Color.White;
            pnlKartHedef.Controls.Add(lblKartHedefBaslik);
            pnlKartHedef.Controls.Add(lblKartHedefDeger);
            pnlKartHedef.Location = new Point(275, 80);
            pnlKartHedef.Name = "pnlKartHedef";
            pnlKartHedef.Size = new Size(225, 110);
            pnlKartHedef.TabIndex = 2;
            // 
            // lblKartHedefBaslik
            // 
            lblKartHedefBaslik.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblKartHedefBaslik.ForeColor = Color.Gray;
            lblKartHedefBaslik.Location = new Point(18, 18);
            lblKartHedefBaslik.Name = "lblKartHedefBaslik";
            lblKartHedefBaslik.Size = new Size(190, 20);
            lblKartHedefBaslik.TabIndex = 0;
            lblKartHedefBaslik.Text = "HEDEFE KALAN";
            // 
            // lblKartHedefDeger
            // 
            lblKartHedefDeger.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblKartHedefDeger.ForeColor = Color.FromArgb(32, 130, 115);
            lblKartHedefDeger.Location = new Point(18, 46);
            lblKartHedefDeger.Name = "lblKartHedefDeger";
            lblKartHedefDeger.Size = new Size(190, 51);
            lblKartHedefDeger.TabIndex = 1;
            lblKartHedefDeger.Text = "0 kg";
            // 
            // pnlKartVki
            // 
            pnlKartVki.BackColor = Color.White;
            pnlKartVki.Controls.Add(lblKartVkiBaslik);
            pnlKartVki.Controls.Add(lblKartVkiDeger);
            pnlKartVki.Location = new Point(520, 80);
            pnlKartVki.Name = "pnlKartVki";
            pnlKartVki.Size = new Size(225, 110);
            pnlKartVki.TabIndex = 3;
            // 
            // lblKartVkiBaslik
            // 
            lblKartVkiBaslik.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblKartVkiBaslik.ForeColor = Color.Gray;
            lblKartVkiBaslik.Location = new Point(18, 18);
            lblKartVkiBaslik.Name = "lblKartVkiBaslik";
            lblKartVkiBaslik.Size = new Size(190, 20);
            lblKartVkiBaslik.TabIndex = 0;
            lblKartVkiBaslik.Text = "VÜCUT KİTLE ENDEKSİ";
            // 
            // lblKartVkiDeger
            // 
            lblKartVkiDeger.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblKartVkiDeger.ForeColor = Color.FromArgb(32, 130, 115);
            lblKartVkiDeger.Location = new Point(18, 46);
            lblKartVkiDeger.Name = "lblKartVkiDeger";
            lblKartVkiDeger.Size = new Size(190, 51);
            lblKartVkiDeger.TabIndex = 1;
            lblKartVkiDeger.Text = "0";
            // 
            // lblAktivitelerBaslik
            // 
            lblAktivitelerBaslik.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAktivitelerBaslik.ForeColor = Color.FromArgb(24, 58, 74);
            lblAktivitelerBaslik.Location = new Point(30, 215);
            lblAktivitelerBaslik.Name = "lblAktivitelerBaslik";
            lblAktivitelerBaslik.Size = new Size(450, 28);
            lblAktivitelerBaslik.TabIndex = 4;
            lblAktivitelerBaslik.Text = "Son Aktiviteler (Kilo, Alışkanlık ve Odak)";
            // 
            // lstSonAktiviteler
            // 
            lstSonAktiviteler.BorderStyle = BorderStyle.FixedSingle;
            lstSonAktiviteler.Font = new Font("Segoe UI", 10.5F);
            lstSonAktiviteler.Location = new Point(30, 250);
            lstSonAktiviteler.Name = "lstSonAktiviteler";
            lstSonAktiviteler.Size = new Size(715, 324);
            lstSonAktiviteler.TabIndex = 5;
            // 
            // pnlKilo
            // 
            pnlKilo.BackColor = Color.FromArgb(244, 247, 249);
            pnlKilo.Controls.Add(lblKiloBaslik);
            pnlKilo.Controls.Add(pnlKiloForm);
            pnlKilo.Controls.Add(dgvKiloGecmisi);
            pnlKilo.Location = new Point(220, 0);
            pnlKilo.Name = "pnlKilo";
            pnlKilo.Size = new Size(780, 620);
            pnlKilo.TabIndex = 2;
            pnlKilo.Visible = false;
            // 
            // lblKiloBaslik
            // 
            lblKiloBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblKiloBaslik.ForeColor = Color.FromArgb(24, 58, 74);
            lblKiloBaslik.Location = new Point(30, 24);
            lblKiloBaslik.Name = "lblKiloBaslik";
            lblKiloBaslik.Size = new Size(400, 36);
            lblKiloBaslik.TabIndex = 0;
            lblKiloBaslik.Text = "Kilo Takibi";
            // 
            // pnlKiloForm
            // 
            pnlKiloForm.BackColor = Color.White;
            pnlKiloForm.Controls.Add(lblYeniKilo);
            pnlKiloForm.Controls.Add(nudYeniKilo);
            pnlKiloForm.Controls.Add(lblKiloTarih);
            pnlKiloForm.Controls.Add(dtpKiloTarih);
            pnlKiloForm.Controls.Add(btnKiloEkle);
            pnlKiloForm.Location = new Point(30, 75);
            pnlKiloForm.Name = "pnlKiloForm";
            pnlKiloForm.Size = new Size(715, 95);
            pnlKiloForm.TabIndex = 1;
            // 
            // lblYeniKilo
            // 
            lblYeniKilo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblYeniKilo.Location = new Point(20, 18);
            lblYeniKilo.Name = "lblYeniKilo";
            lblYeniKilo.Size = new Size(140, 20);
            lblYeniKilo.TabIndex = 0;
            lblYeniKilo.Text = "Tartım Kilosu (kg)";
            // 
            // nudYeniKilo
            // 
            nudYeniKilo.DecimalPlaces = 1;
            nudYeniKilo.Font = new Font("Segoe UI", 10.5F);
            nudYeniKilo.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            nudYeniKilo.Location = new Point(20, 44);
            nudYeniKilo.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            nudYeniKilo.Minimum = new decimal(new int[] { 30, 0, 0, 0 });
            nudYeniKilo.Name = "nudYeniKilo";
            nudYeniKilo.Size = new Size(160, 31);
            nudYeniKilo.TabIndex = 1;
            nudYeniKilo.Value = new decimal(new int[] { 70, 0, 0, 0 });
            // 
            // lblKiloTarih
            // 
            lblKiloTarih.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblKiloTarih.Location = new Point(210, 18);
            lblKiloTarih.Name = "lblKiloTarih";
            lblKiloTarih.Size = new Size(140, 20);
            lblKiloTarih.TabIndex = 2;
            lblKiloTarih.Text = "Tarih";
            // 
            // dtpKiloTarih
            // 
            dtpKiloTarih.Font = new Font("Segoe UI", 10F);
            dtpKiloTarih.Format = DateTimePickerFormat.Short;
            dtpKiloTarih.Location = new Point(210, 44);
            dtpKiloTarih.Name = "dtpKiloTarih";
            dtpKiloTarih.Size = new Size(180, 30);
            dtpKiloTarih.TabIndex = 3;
            // 
            // btnKiloEkle
            // 
            btnKiloEkle.BackColor = Color.FromArgb(32, 130, 115);
            btnKiloEkle.Cursor = Cursors.Hand;
            btnKiloEkle.FlatAppearance.BorderSize = 0;
            btnKiloEkle.FlatStyle = FlatStyle.Flat;
            btnKiloEkle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnKiloEkle.ForeColor = Color.White;
            btnKiloEkle.Location = new Point(425, 34);
            btnKiloEkle.Name = "btnKiloEkle";
            btnKiloEkle.Size = new Size(265, 42);
            btnKiloEkle.TabIndex = 4;
            btnKiloEkle.Text = "Tartımı Kaydet";
            btnKiloEkle.UseVisualStyleBackColor = false;
            btnKiloEkle.Click += btnKiloEkle_Click;
            // 
            // dgvKiloGecmisi
            // 
            dgvKiloGecmisi.AllowUserToAddRows = false;
            dgvKiloGecmisi.AllowUserToDeleteRows = false;
            dgvKiloGecmisi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKiloGecmisi.BackgroundColor = Color.White;
            dgvKiloGecmisi.ColumnHeadersHeight = 29;
            dgvKiloGecmisi.Location = new Point(30, 190);
            dgvKiloGecmisi.MultiSelect = false;
            dgvKiloGecmisi.Name = "dgvKiloGecmisi";
            dgvKiloGecmisi.ReadOnly = true;
            dgvKiloGecmisi.RowHeadersVisible = false;
            dgvKiloGecmisi.RowHeadersWidth = 51;
            dgvKiloGecmisi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKiloGecmisi.Size = new Size(715, 400);
            dgvKiloGecmisi.TabIndex = 2;
            // 
            // pnlAliskanlik
            // 
            pnlAliskanlik.BackColor = Color.FromArgb(244, 247, 249);
            pnlAliskanlik.Controls.Add(lblAliskanlikBaslik);
            pnlAliskanlik.Controls.Add(pnlAliskanlikForm);
            pnlAliskanlik.Controls.Add(dgvAliskanliklar);
            pnlAliskanlik.Controls.Add(btnBugunTamamla);
            pnlAliskanlik.Controls.Add(btnAliskanlikSil);
            pnlAliskanlik.Location = new Point(220, 0);
            pnlAliskanlik.Name = "pnlAliskanlik";
            pnlAliskanlik.Size = new Size(780, 620);
            pnlAliskanlik.TabIndex = 1;
            pnlAliskanlik.Visible = false;
            // 
            // lblAliskanlikBaslik
            // 
            lblAliskanlikBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblAliskanlikBaslik.ForeColor = Color.FromArgb(24, 58, 74);
            lblAliskanlikBaslik.Location = new Point(30, 24);
            lblAliskanlikBaslik.Name = "lblAliskanlikBaslik";
            lblAliskanlikBaslik.Size = new Size(400, 36);
            lblAliskanlikBaslik.TabIndex = 0;
            lblAliskanlikBaslik.Text = "Alışkanlık Zinciri";
            // 
            // pnlAliskanlikForm
            // 
            pnlAliskanlikForm.BackColor = Color.White;
            pnlAliskanlikForm.Controls.Add(lblAliskanlikAd);
            pnlAliskanlikForm.Controls.Add(txtAliskanlikAd);
            pnlAliskanlikForm.Controls.Add(btnAliskanlikEkle);
            pnlAliskanlikForm.Location = new Point(30, 75);
            pnlAliskanlikForm.Name = "pnlAliskanlikForm";
            pnlAliskanlikForm.Size = new Size(715, 85);
            pnlAliskanlikForm.TabIndex = 1;
            // 
            // lblAliskanlikAd
            // 
            lblAliskanlikAd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAliskanlikAd.Location = new Point(20, 15);
            lblAliskanlikAd.Name = "lblAliskanlikAd";
            lblAliskanlikAd.Size = new Size(425, 20);
            lblAliskanlikAd.TabIndex = 0;
            lblAliskanlikAd.Text = "Yeni Alışkanlık Adı (Örn: 20 dk Kitap)";
            // 
            // txtAliskanlikAd
            // 
            txtAliskanlikAd.Font = new Font("Segoe UI", 10.5F);
            txtAliskanlikAd.Location = new Point(20, 40);
            txtAliskanlikAd.Name = "txtAliskanlikAd";
            txtAliskanlikAd.Size = new Size(425, 31);
            txtAliskanlikAd.TabIndex = 1;
            // 
            // btnAliskanlikEkle
            // 
            btnAliskanlikEkle.BackColor = Color.FromArgb(32, 130, 115);
            btnAliskanlikEkle.Cursor = Cursors.Hand;
            btnAliskanlikEkle.FlatAppearance.BorderSize = 0;
            btnAliskanlikEkle.FlatStyle = FlatStyle.Flat;
            btnAliskanlikEkle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAliskanlikEkle.ForeColor = Color.White;
            btnAliskanlikEkle.Location = new Point(465, 34);
            btnAliskanlikEkle.Name = "btnAliskanlikEkle";
            btnAliskanlikEkle.Size = new Size(225, 38);
            btnAliskanlikEkle.TabIndex = 2;
            btnAliskanlikEkle.Text = "+ Alışkanlık Ekle";
            btnAliskanlikEkle.UseVisualStyleBackColor = false;
            btnAliskanlikEkle.Click += btnAliskanlikEkle_Click;
            // 
            // dgvAliskanliklar
            // 
            dgvAliskanliklar.AllowUserToAddRows = false;
            dgvAliskanliklar.AllowUserToDeleteRows = false;
            dgvAliskanliklar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAliskanliklar.BackgroundColor = Color.White;
            dgvAliskanliklar.ColumnHeadersHeight = 29;
            dgvAliskanliklar.Location = new Point(30, 180);
            dgvAliskanliklar.MultiSelect = false;
            dgvAliskanliklar.Name = "dgvAliskanliklar";
            dgvAliskanliklar.ReadOnly = true;
            dgvAliskanliklar.RowHeadersVisible = false;
            dgvAliskanliklar.RowHeadersWidth = 51;
            dgvAliskanliklar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAliskanliklar.Size = new Size(715, 335);
            dgvAliskanliklar.TabIndex = 2;
            // 
            // btnBugunTamamla
            // 
            btnBugunTamamla.BackColor = Color.FromArgb(32, 130, 115);
            btnBugunTamamla.Cursor = Cursors.Hand;
            btnBugunTamamla.FlatAppearance.BorderSize = 0;
            btnBugunTamamla.FlatStyle = FlatStyle.Flat;
            btnBugunTamamla.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnBugunTamamla.ForeColor = Color.White;
            btnBugunTamamla.Location = new Point(30, 535);
            btnBugunTamamla.Name = "btnBugunTamamla";
            btnBugunTamamla.Size = new Size(340, 46);
            btnBugunTamamla.TabIndex = 3;
            btnBugunTamamla.Text = "Seçili Alışkanlığı Bugün Tamamla ✓";
            btnBugunTamamla.UseVisualStyleBackColor = false;
            btnBugunTamamla.Click += btnBugunTamamla_Click;
            // 
            // btnAliskanlikSil
            // 
            btnAliskanlikSil.BackColor = Color.FromArgb(190, 70, 75);
            btnAliskanlikSil.Cursor = Cursors.Hand;
            btnAliskanlikSil.FlatAppearance.BorderSize = 0;
            btnAliskanlikSil.FlatStyle = FlatStyle.Flat;
            btnAliskanlikSil.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAliskanlikSil.ForeColor = Color.White;
            btnAliskanlikSil.Location = new Point(565, 535);
            btnAliskanlikSil.Name = "btnAliskanlikSil";
            btnAliskanlikSil.Size = new Size(180, 46);
            btnAliskanlikSil.TabIndex = 4;
            btnAliskanlikSil.Text = "Seçiliyi Sil";
            btnAliskanlikSil.UseVisualStyleBackColor = false;
            btnAliskanlikSil.Click += btnAliskanlikSil_Click;
            // 
            // pnlOdak
            // 
            pnlOdak.BackColor = Color.FromArgb(244, 247, 249);
            pnlOdak.Controls.Add(lblOdakBaslik);
            pnlOdak.Controls.Add(pnlOdakMod);
            pnlOdak.Controls.Add(pnlSayacKart);
            pnlOdak.Controls.Add(lblOdakGecmisBaslik);
            pnlOdak.Controls.Add(lstOdakGecmisi);
            pnlOdak.Location = new Point(220, 0);
            pnlOdak.Name = "pnlOdak";
            pnlOdak.Size = new Size(780, 620);
            pnlOdak.TabIndex = 0;
            pnlOdak.Visible = false;
            // 
            // lblOdakBaslik
            // 
            lblOdakBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblOdakBaslik.ForeColor = Color.FromArgb(24, 58, 74);
            lblOdakBaslik.Location = new Point(30, 24);
            lblOdakBaslik.Name = "lblOdakBaslik";
            lblOdakBaslik.Size = new Size(545, 36);
            lblOdakBaslik.TabIndex = 0;
            lblOdakBaslik.Text = "Pomodoro ve Kronometre";
            // 
            // pnlOdakMod
            // 
            pnlOdakMod.BackColor = Color.White;
            pnlOdakMod.Controls.Add(rbPomodoro);
            pnlOdakMod.Controls.Add(rbKronometre);
            pnlOdakMod.Controls.Add(lblHedefDk);
            pnlOdakMod.Controls.Add(nudHedefDk);
            pnlOdakMod.Controls.Add(lblOdakKonu);
            pnlOdakMod.Controls.Add(txtOdakKonu);
            pnlOdakMod.Location = new Point(30, 75);
            pnlOdakMod.Name = "pnlOdakMod";
            pnlOdakMod.Size = new Size(715, 100);
            pnlOdakMod.TabIndex = 1;
            // 
            // rbPomodoro
            // 
            rbPomodoro.Checked = true;
            rbPomodoro.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            rbPomodoro.Location = new Point(20, 16);
            rbPomodoro.Name = "rbPomodoro";
            rbPomodoro.Size = new Size(160, 26);
            rbPomodoro.TabIndex = 0;
            rbPomodoro.TabStop = true;
            rbPomodoro.Text = "Pomodoro Modu";
            rbPomodoro.CheckedChanged += OdakModDegisti;
            // 
            // rbKronometre
            // 
            rbKronometre.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            rbKronometre.Location = new Point(200, 16);
            rbKronometre.Name = "rbKronometre";
            rbKronometre.Size = new Size(180, 26);
            rbKronometre.TabIndex = 1;
            rbKronometre.Text = "Kronometre Modu";
            rbKronometre.CheckedChanged += OdakModDegisti;
            // 
            // lblHedefDk
            // 
            lblHedefDk.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblHedefDk.Location = new Point(20, 58);
            lblHedefDk.Name = "lblHedefDk";
            lblHedefDk.Size = new Size(155, 22);
            lblHedefDk.TabIndex = 2;
            lblHedefDk.Text = "Hedef Süre (Dakika):";
            // 
            // nudHedefDk
            // 
            nudHedefDk.Font = new Font("Segoe UI", 10F);
            nudHedefDk.Location = new Point(180, 55);
            nudHedefDk.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
            nudHedefDk.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            nudHedefDk.Name = "nudHedefDk";
            nudHedefDk.Size = new Size(90, 30);
            nudHedefDk.TabIndex = 3;
            nudHedefDk.Value = new decimal(new int[] { 25, 0, 0, 0 });
            nudHedefDk.ValueChanged += nudHedefDk_ValueChanged;
            // 
            // lblOdakKonu
            // 
            lblOdakKonu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblOdakKonu.Location = new Point(20, 58);
            lblOdakKonu.Name = "lblOdakKonu";
            lblOdakKonu.Size = new Size(135, 22);
            lblOdakKonu.TabIndex = 4;
            lblOdakKonu.Text = "Çalışma Konusu:";
            lblOdakKonu.Visible = false;
            // 
            // txtOdakKonu
            // 
            txtOdakKonu.Font = new Font("Segoe UI", 10F);
            txtOdakKonu.Location = new Point(160, 55);
            txtOdakKonu.Name = "txtOdakKonu";
            txtOdakKonu.Size = new Size(340, 30);
            txtOdakKonu.TabIndex = 5;
            txtOdakKonu.Text = "Serbest Çalışma";
            txtOdakKonu.Visible = false;
            // 
            // pnlSayacKart
            // 
            pnlSayacKart.BackColor = Color.White;
            pnlSayacKart.Controls.Add(lblSureGosterge);
            pnlSayacKart.Controls.Add(btnOdakBaslat);
            pnlSayacKart.Controls.Add(btnOdakDurdur);
            pnlSayacKart.Controls.Add(btnOdakSifirla);
            pnlSayacKart.Controls.Add(btnOdakKaydet);
            pnlSayacKart.Location = new Point(30, 192);
            pnlSayacKart.Name = "pnlSayacKart";
            pnlSayacKart.Size = new Size(715, 215);
            pnlSayacKart.TabIndex = 2;
            // 
            // lblSureGosterge
            // 
            lblSureGosterge.Font = new Font("Consolas", 54F, FontStyle.Bold);
            lblSureGosterge.ForeColor = Color.FromArgb(24, 58, 74);
            lblSureGosterge.Location = new Point(20, 22);
            lblSureGosterge.Name = "lblSureGosterge";
            lblSureGosterge.Size = new Size(675, 95);
            lblSureGosterge.TabIndex = 0;
            lblSureGosterge.Text = "25:00";
            lblSureGosterge.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnOdakBaslat
            // 
            btnOdakBaslat.BackColor = Color.FromArgb(32, 130, 115);
            btnOdakBaslat.Cursor = Cursors.Hand;
            btnOdakBaslat.FlatAppearance.BorderSize = 0;
            btnOdakBaslat.FlatStyle = FlatStyle.Flat;
            btnOdakBaslat.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnOdakBaslat.ForeColor = Color.White;
            btnOdakBaslat.Location = new Point(75, 145);
            btnOdakBaslat.Name = "btnOdakBaslat";
            btnOdakBaslat.Size = new Size(130, 42);
            btnOdakBaslat.TabIndex = 1;
            btnOdakBaslat.Text = "Başlat";
            btnOdakBaslat.UseVisualStyleBackColor = false;
            btnOdakBaslat.Click += btnOdakBaslat_Click;
            // 
            // btnOdakDurdur
            // 
            btnOdakDurdur.BackColor = Color.FromArgb(220, 145, 35);
            btnOdakDurdur.Cursor = Cursors.Hand;
            btnOdakDurdur.FlatAppearance.BorderSize = 0;
            btnOdakDurdur.FlatStyle = FlatStyle.Flat;
            btnOdakDurdur.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnOdakDurdur.ForeColor = Color.White;
            btnOdakDurdur.Location = new Point(220, 145);
            btnOdakDurdur.Name = "btnOdakDurdur";
            btnOdakDurdur.Size = new Size(130, 42);
            btnOdakDurdur.TabIndex = 2;
            btnOdakDurdur.Text = "Durdur";
            btnOdakDurdur.UseVisualStyleBackColor = false;
            btnOdakDurdur.Click += btnOdakDurdur_Click;
            // 
            // btnOdakSifirla
            // 
            btnOdakSifirla.BackColor = Color.FromArgb(110, 125, 135);
            btnOdakSifirla.Cursor = Cursors.Hand;
            btnOdakSifirla.FlatAppearance.BorderSize = 0;
            btnOdakSifirla.FlatStyle = FlatStyle.Flat;
            btnOdakSifirla.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnOdakSifirla.ForeColor = Color.White;
            btnOdakSifirla.Location = new Point(365, 145);
            btnOdakSifirla.Name = "btnOdakSifirla";
            btnOdakSifirla.Size = new Size(130, 42);
            btnOdakSifirla.TabIndex = 3;
            btnOdakSifirla.Text = "Sıfırla";
            btnOdakSifirla.UseVisualStyleBackColor = false;
            btnOdakSifirla.Click += btnOdakSifirla_Click;
            // 
            // btnOdakKaydet
            // 
            btnOdakKaydet.BackColor = Color.FromArgb(24, 58, 74);
            btnOdakKaydet.Cursor = Cursors.Hand;
            btnOdakKaydet.FlatAppearance.BorderSize = 0;
            btnOdakKaydet.FlatStyle = FlatStyle.Flat;
            btnOdakKaydet.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnOdakKaydet.ForeColor = Color.White;
            btnOdakKaydet.Location = new Point(510, 145);
            btnOdakKaydet.Name = "btnOdakKaydet";
            btnOdakKaydet.Size = new Size(130, 42);
            btnOdakKaydet.TabIndex = 4;
            btnOdakKaydet.Text = "Kaydet";
            btnOdakKaydet.UseVisualStyleBackColor = false;
            btnOdakKaydet.Click += btnOdakKaydet_Click;
            // 
            // lblOdakGecmisBaslik
            // 
            lblOdakGecmisBaslik.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblOdakGecmisBaslik.ForeColor = Color.FromArgb(24, 58, 74);
            lblOdakGecmisBaslik.Location = new Point(30, 425);
            lblOdakGecmisBaslik.Name = "lblOdakGecmisBaslik";
            lblOdakGecmisBaslik.Size = new Size(350, 24);
            lblOdakGecmisBaslik.TabIndex = 3;
            lblOdakGecmisBaslik.Text = "Kaydedilen Odak Oturumları";
            // 
            // lstOdakGecmisi
            // 
            lstOdakGecmisi.BorderStyle = BorderStyle.FixedSingle;
            lstOdakGecmisi.Font = new Font("Segoe UI", 9.5F);
            lstOdakGecmisi.Location = new Point(30, 455);
            lstOdakGecmisi.Name = "lstOdakGecmisi";
            lstOdakGecmisi.Size = new Size(715, 128);
            lstOdakGecmisi.TabIndex = 4;
            // 
            // FrmUyePaneli
            // 
            ClientSize = new Size(1000, 620);
            Controls.Add(pnlSolMenu);
            Controls.Add(pnlKilo);
            Controls.Add(pnlOzet);
            Controls.Add(pnlOdak);
            Controls.Add(pnlAliskanlik);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmUyePaneli";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SOS - Sağlık ve Odak Sistemi";
            FormClosed += FrmUyePaneli_FormClosed;
            Load += FrmUyePaneli_Load;
            pnlSolMenu.ResumeLayout(false);
            pnlOzet.ResumeLayout(false);
            pnlKartKilo.ResumeLayout(false);
            pnlKartHedef.ResumeLayout(false);
            pnlKartVki.ResumeLayout(false);
            pnlKilo.ResumeLayout(false);
            pnlKiloForm.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudYeniKilo).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvKiloGecmisi).EndInit();
            pnlAliskanlik.ResumeLayout(false);
            pnlAliskanlikForm.ResumeLayout(false);
            pnlAliskanlikForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAliskanliklar).EndInit();
            pnlOdak.ResumeLayout(false);
            pnlOdakMod.ResumeLayout(false);
            pnlOdakMod.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudHedefDk).EndInit();
            pnlSayacKart.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}