using System;
using System.Drawing;
using System.Windows.Forms;

namespace SaglikSistemiSinifYapisi
{
    partial class FrmAdminPaneli
    {
        private System.ComponentModel.IContainer components = null;

        // Sol Menü
        private Panel pnlSolMenu;
        private Label lblLogo;
        private Label lblRol;
        private Label lblHosgeldin;
        private Button btnMenuGenel;
        private Button btnMenuUyeler;
        private Button btnYenile;
        private Button btnCikis;

        // 1. Genel İstatistikler Paneli
        private Panel pnlGenel;
        private Label lblGenelBaslik;

        private Panel pnlKartToplamUye;
        private Label lblKartToplamUyeBaslik;
        private Label lblToplamUyeDeger;

        private Panel pnlKartAktifUye;
        private Label lblKartAktifUyeBaslik;
        private Label lblAktifUyeDeger;

        private Panel pnlKartSeriUye;
        private Label lblKartSeriUyeBaslik;
        private Label lblSeriUyeDeger;

        private Panel pnlKartYeniKayit;
        private Label lblKartYeniKayitBaslik;
        private Label lblYeniKayitDeger;

        private Panel pnlKartHedefeUlasan;
        private Label lblKartHedefeUlasanBaslik;
        private Label lblHedefeUlasanDeger;

        private Panel pnlKartOrtalamaYas;
        private Label lblKartOrtalamaYasBaslik;
        private Label lblOrtalamaYasDeger;

        private Panel pnlKartPopulerModul;
        private Label lblKartPopulerModulBaslik;
        private Label lblPopulerModulDeger;

        private Panel pnlKartToplamOdak;
        private Label lblKartToplamOdakBaslik;
        private Label lblToplamOdakDeger;

        // Cinsiyet Dağılım Kartı
        private Panel pnlCinsiyetKart;
        private Label lblCinsiyetKartBaslik;
        private Label lblKadinYuzde;
        private ProgressBar pbKadin;
        private Label lblErkekYuzde;
        private ProgressBar pbErkek;
        private Label lblBelirtilmemisNot;
        private Label lblAktiflikOraniNot;

        // Yaş Dağılım Kartı
        private Panel pnlYasKart;
        private Label lblYasKartBaslik;
        private Label lblYas1;
        private ProgressBar pbYas1;
        private Label lblYasSayi1;
        private Label lblYas2;
        private ProgressBar pbYas2;
        private Label lblYasSayi2;
        private Label lblYas3;
        private ProgressBar pbYas3;
        private Label lblYasSayi3;
        private Label lblYas4;
        private ProgressBar pbYas4;
        private Label lblYasSayi4;
        private Label lblYas5;
        private ProgressBar pbYas5;
        private Label lblYasSayi5;

        // 2. Üye Yönetimi Paneli
        private Panel pnlUyeler;
        private Label lblUyelerBaslik;
        private Panel pnlArama;
        private Label lblAra;
        private TextBox txtUyeAra;
        private Button btnAraTemizle;
        private Label lblListelenenSayi;
        private DataGridView dgvUyeler;
        private Panel pnlSeciliOdak;
        private Label lblSeciliOdak;
        private Button btnSeciliOdakGoster;
        private Button btnUyeSil;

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
            pnlSolMenu = new Panel();
            lblLogo = new Label();
            lblRol = new Label();
            lblHosgeldin = new Label();
            btnMenuGenel = new Button();
            btnMenuUyeler = new Button();
            btnYenile = new Button();
            btnCikis = new Button();
            pnlGenel = new Panel();
            lblGenelBaslik = new Label();
            pnlKartToplamUye = new Panel();
            lblKartToplamUyeBaslik = new Label();
            lblToplamUyeDeger = new Label();
            pnlKartAktifUye = new Panel();
            lblKartAktifUyeBaslik = new Label();
            lblAktifUyeDeger = new Label();
            pnlKartSeriUye = new Panel();
            lblKartSeriUyeBaslik = new Label();
            lblSeriUyeDeger = new Label();
            pnlKartYeniKayit = new Panel();
            lblKartYeniKayitBaslik = new Label();
            lblYeniKayitDeger = new Label();
            pnlKartHedefeUlasan = new Panel();
            lblKartHedefeUlasanBaslik = new Label();
            lblHedefeUlasanDeger = new Label();
            pnlKartOrtalamaYas = new Panel();
            lblKartOrtalamaYasBaslik = new Label();
            lblOrtalamaYasDeger = new Label();
            pnlKartPopulerModul = new Panel();
            lblKartPopulerModulBaslik = new Label();
            lblPopulerModulDeger = new Label();
            pnlKartToplamOdak = new Panel();
            lblKartToplamOdakBaslik = new Label();
            lblToplamOdakDeger = new Label();
            pnlCinsiyetKart = new Panel();
            lblCinsiyetKartBaslik = new Label();
            lblKadinYuzde = new Label();
            pbKadin = new ProgressBar();
            lblErkekYuzde = new Label();
            pbErkek = new ProgressBar();
            lblBelirtilmemisNot = new Label();
            lblAktiflikOraniNot = new Label();
            pnlYasKart = new Panel();
            lblYasKartBaslik = new Label();
            lblYas1 = new Label();
            pbYas1 = new ProgressBar();
            lblYasSayi1 = new Label();
            lblYas2 = new Label();
            pbYas2 = new ProgressBar();
            lblYasSayi2 = new Label();
            lblYas3 = new Label();
            pbYas3 = new ProgressBar();
            lblYasSayi3 = new Label();
            lblYas4 = new Label();
            pbYas4 = new ProgressBar();
            lblYasSayi4 = new Label();
            lblYas5 = new Label();
            pbYas5 = new ProgressBar();
            lblYasSayi5 = new Label();
            pnlUyeler = new Panel();
            lblUyelerBaslik = new Label();
            pnlArama = new Panel();
            lblAra = new Label();
            txtUyeAra = new TextBox();
            btnAraTemizle = new Button();
            lblListelenenSayi = new Label();
            dgvUyeler = new DataGridView();
            pnlSeciliOdak = new Panel();
            lblSeciliOdak = new Label();
            btnSeciliOdakGoster = new Button();
            btnUyeSil = new Button();
            pnlSolMenu.SuspendLayout();
            pnlGenel.SuspendLayout();
            pnlKartToplamUye.SuspendLayout();
            pnlKartAktifUye.SuspendLayout();
            pnlKartSeriUye.SuspendLayout();
            pnlKartYeniKayit.SuspendLayout();
            pnlKartHedefeUlasan.SuspendLayout();
            pnlKartOrtalamaYas.SuspendLayout();
            pnlKartPopulerModul.SuspendLayout();
            pnlKartToplamOdak.SuspendLayout();
            pnlCinsiyetKart.SuspendLayout();
            pnlYasKart.SuspendLayout();
            pnlUyeler.SuspendLayout();
            pnlArama.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUyeler).BeginInit();
            pnlSeciliOdak.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSolMenu
            // 
            pnlSolMenu.BackColor = Color.FromArgb(24, 58, 74);
            pnlSolMenu.Controls.Add(lblLogo);
            pnlSolMenu.Controls.Add(lblRol);
            pnlSolMenu.Controls.Add(lblHosgeldin);
            pnlSolMenu.Controls.Add(btnMenuGenel);
            pnlSolMenu.Controls.Add(btnMenuUyeler);
            pnlSolMenu.Controls.Add(btnYenile);
            pnlSolMenu.Controls.Add(btnCikis);
            pnlSolMenu.Dock = DockStyle.Left;
            pnlSolMenu.Location = new Point(0, 0);
            pnlSolMenu.Name = "pnlSolMenu";
            pnlSolMenu.Size = new Size(220, 660);
            pnlSolMenu.TabIndex = 2;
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
            // lblRol
            // 
            lblRol.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblRol.ForeColor = Color.FromArgb(120, 210, 190);
            lblRol.Location = new Point(22, 56);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(176, 20);
            lblRol.TabIndex = 1;
            lblRol.Text = "YÖNETİCİ PANELİ";
            // 
            // lblHosgeldin
            // 
            lblHosgeldin.Font = new Font("Segoe UI", 9.5F);
            lblHosgeldin.ForeColor = Color.FromArgb(180, 210, 220);
            lblHosgeldin.Location = new Point(20, 82);
            lblHosgeldin.Name = "lblHosgeldin";
            lblHosgeldin.Size = new Size(180, 38);
            lblHosgeldin.TabIndex = 2;
            lblHosgeldin.Text = "Hoş geldin, Admin";
            // 
            // btnMenuGenel
            // 
            btnMenuGenel.BackColor = Color.FromArgb(32, 130, 115);
            btnMenuGenel.Cursor = Cursors.Hand;
            btnMenuGenel.FlatAppearance.BorderSize = 0;
            btnMenuGenel.FlatStyle = FlatStyle.Flat;
            btnMenuGenel.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnMenuGenel.ForeColor = Color.White;
            btnMenuGenel.Location = new Point(15, 140);
            btnMenuGenel.Name = "btnMenuGenel";
            btnMenuGenel.Padding = new Padding(12, 0, 0, 0);
            btnMenuGenel.Size = new Size(190, 44);
            btnMenuGenel.TabIndex = 3;
            btnMenuGenel.Text = "Genel İstatistikler";
            btnMenuGenel.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuGenel.UseVisualStyleBackColor = false;
            btnMenuGenel.Click += btnMenuGenel_Click;
            // 
            // btnMenuUyeler
            // 
            btnMenuUyeler.BackColor = Color.FromArgb(24, 58, 74);
            btnMenuUyeler.Cursor = Cursors.Hand;
            btnMenuUyeler.FlatAppearance.BorderSize = 0;
            btnMenuUyeler.FlatStyle = FlatStyle.Flat;
            btnMenuUyeler.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnMenuUyeler.ForeColor = Color.White;
            btnMenuUyeler.Location = new Point(15, 194);
            btnMenuUyeler.Name = "btnMenuUyeler";
            btnMenuUyeler.Padding = new Padding(12, 0, 0, 0);
            btnMenuUyeler.Size = new Size(190, 44);
            btnMenuUyeler.TabIndex = 4;
            btnMenuUyeler.Text = "Üye Yönetimi";
            btnMenuUyeler.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuUyeler.UseVisualStyleBackColor = false;
            btnMenuUyeler.Click += btnMenuUyeler_Click;
            // 
            // btnYenile
            // 
            btnYenile.BackColor = Color.FromArgb(42, 85, 105);
            btnYenile.Cursor = Cursors.Hand;
            btnYenile.FlatAppearance.BorderSize = 0;
            btnYenile.FlatStyle = FlatStyle.Flat;
            btnYenile.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnYenile.ForeColor = Color.White;
            btnYenile.Location = new Point(15, 536);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new Size(190, 40);
            btnYenile.TabIndex = 5;
            btnYenile.Text = "Verileri Yenile";
            btnYenile.UseVisualStyleBackColor = false;
            btnYenile.Click += btnYenile_Click;
            // 
            // btnCikis
            // 
            btnCikis.BackColor = Color.FromArgb(180, 55, 65);
            btnCikis.Cursor = Cursors.Hand;
            btnCikis.FlatAppearance.BorderSize = 0;
            btnCikis.FlatStyle = FlatStyle.Flat;
            btnCikis.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCikis.ForeColor = Color.White;
            btnCikis.Location = new Point(15, 588);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(190, 42);
            btnCikis.TabIndex = 6;
            btnCikis.Text = "Çıkış Yap";
            btnCikis.UseVisualStyleBackColor = false;
            btnCikis.Click += btnCikis_Click;
            // 
            // pnlGenel
            // 
            pnlGenel.BackColor = Color.FromArgb(244, 247, 249);
            pnlGenel.Controls.Add(lblGenelBaslik);
            pnlGenel.Controls.Add(pnlKartToplamUye);
            pnlGenel.Controls.Add(pnlKartAktifUye);
            pnlGenel.Controls.Add(pnlKartSeriUye);
            pnlGenel.Controls.Add(pnlKartYeniKayit);
            pnlGenel.Controls.Add(pnlKartHedefeUlasan);
            pnlGenel.Controls.Add(pnlKartOrtalamaYas);
            pnlGenel.Controls.Add(pnlKartPopulerModul);
            pnlGenel.Controls.Add(pnlKartToplamOdak);
            pnlGenel.Controls.Add(pnlCinsiyetKart);
            pnlGenel.Controls.Add(pnlYasKart);
            pnlGenel.Location = new Point(220, 0);
            pnlGenel.Name = "pnlGenel";
            pnlGenel.Size = new Size(840, 660);
            pnlGenel.TabIndex = 1;
            // 
            // lblGenelBaslik
            // 
            lblGenelBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblGenelBaslik.ForeColor = Color.FromArgb(24, 58, 74);
            lblGenelBaslik.Location = new Point(30, 24);
            lblGenelBaslik.Name = "lblGenelBaslik";
            lblGenelBaslik.Size = new Size(500, 36);
            lblGenelBaslik.TabIndex = 0;
            lblGenelBaslik.Text = "Sistem İstatistikleri ve Analiz";
            // 
            // pnlKartToplamUye
            // 
            pnlKartToplamUye.BackColor = Color.White;
            pnlKartToplamUye.Controls.Add(lblKartToplamUyeBaslik);
            pnlKartToplamUye.Controls.Add(lblToplamUyeDeger);
            pnlKartToplamUye.Location = new Point(30, 76);
            pnlKartToplamUye.Name = "pnlKartToplamUye";
            pnlKartToplamUye.Size = new Size(182, 100);
            pnlKartToplamUye.TabIndex = 1;
            // 
            // lblKartToplamUyeBaslik
            // 
            lblKartToplamUyeBaslik.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblKartToplamUyeBaslik.ForeColor = Color.Gray;
            lblKartToplamUyeBaslik.Location = new Point(14, 16);
            lblKartToplamUyeBaslik.Name = "lblKartToplamUyeBaslik";
            lblKartToplamUyeBaslik.Size = new Size(154, 18);
            lblKartToplamUyeBaslik.TabIndex = 0;
            lblKartToplamUyeBaslik.Text = "TOPLAM ÜYE";
            // 
            // lblToplamUyeDeger
            // 
            lblToplamUyeDeger.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblToplamUyeDeger.ForeColor = Color.FromArgb(24, 58, 74);
            lblToplamUyeDeger.Location = new Point(14, 42);
            lblToplamUyeDeger.Name = "lblToplamUyeDeger";
            lblToplamUyeDeger.Size = new Size(154, 44);
            lblToplamUyeDeger.TabIndex = 1;
            lblToplamUyeDeger.Text = "0";
            // 
            // pnlKartAktifUye
            // 
            pnlKartAktifUye.BackColor = Color.White;
            pnlKartAktifUye.Controls.Add(lblKartAktifUyeBaslik);
            pnlKartAktifUye.Controls.Add(lblAktifUyeDeger);
            pnlKartAktifUye.Location = new Point(229, 76);
            pnlKartAktifUye.Name = "pnlKartAktifUye";
            pnlKartAktifUye.Size = new Size(182, 100);
            pnlKartAktifUye.TabIndex = 2;
            // 
            // lblKartAktifUyeBaslik
            // 
            lblKartAktifUyeBaslik.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblKartAktifUyeBaslik.ForeColor = Color.Gray;
            lblKartAktifUyeBaslik.Location = new Point(14, 16);
            lblKartAktifUyeBaslik.Name = "lblKartAktifUyeBaslik";
            lblKartAktifUyeBaslik.Size = new Size(154, 18);
            lblKartAktifUyeBaslik.TabIndex = 0;
            lblKartAktifUyeBaslik.Text = "AKTİF ÜYE (7 GÜN)";
            // 
            // lblAktifUyeDeger
            // 
            lblAktifUyeDeger.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblAktifUyeDeger.ForeColor = Color.FromArgb(32, 130, 115);
            lblAktifUyeDeger.Location = new Point(14, 42);
            lblAktifUyeDeger.Name = "lblAktifUyeDeger";
            lblAktifUyeDeger.Size = new Size(154, 44);
            lblAktifUyeDeger.TabIndex = 1;
            lblAktifUyeDeger.Text = "0";
            // 
            // pnlKartSeriUye
            // 
            pnlKartSeriUye.BackColor = Color.White;
            pnlKartSeriUye.Controls.Add(lblKartSeriUyeBaslik);
            pnlKartSeriUye.Controls.Add(lblSeriUyeDeger);
            pnlKartSeriUye.Location = new Point(428, 76);
            pnlKartSeriUye.Name = "pnlKartSeriUye";
            pnlKartSeriUye.Size = new Size(182, 100);
            pnlKartSeriUye.TabIndex = 3;
            // 
            // lblKartSeriUyeBaslik
            // 
            lblKartSeriUyeBaslik.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblKartSeriUyeBaslik.ForeColor = Color.Gray;
            lblKartSeriUyeBaslik.Location = new Point(14, 16);
            lblKartSeriUyeBaslik.Name = "lblKartSeriUyeBaslik";
            lblKartSeriUyeBaslik.Size = new Size(154, 18);
            lblKartSeriUyeBaslik.TabIndex = 0;
            lblKartSeriUyeBaslik.Text = "7+ GÜN SERİ YAPAN";
            // 
            // lblSeriUyeDeger
            // 
            lblSeriUyeDeger.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblSeriUyeDeger.ForeColor = Color.FromArgb(32, 130, 115);
            lblSeriUyeDeger.Location = new Point(14, 42);
            lblSeriUyeDeger.Name = "lblSeriUyeDeger";
            lblSeriUyeDeger.Size = new Size(154, 44);
            lblSeriUyeDeger.TabIndex = 1;
            lblSeriUyeDeger.Text = "0";
            // 
            // pnlKartYeniKayit
            // 
            pnlKartYeniKayit.BackColor = Color.White;
            pnlKartYeniKayit.Controls.Add(lblKartYeniKayitBaslik);
            pnlKartYeniKayit.Controls.Add(lblYeniKayitDeger);
            pnlKartYeniKayit.Location = new Point(627, 76);
            pnlKartYeniKayit.Name = "pnlKartYeniKayit";
            pnlKartYeniKayit.Size = new Size(182, 100);
            pnlKartYeniKayit.TabIndex = 4;
            // 
            // lblKartYeniKayitBaslik
            // 
            lblKartYeniKayitBaslik.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblKartYeniKayitBaslik.ForeColor = Color.Gray;
            lblKartYeniKayitBaslik.Location = new Point(14, 16);
            lblKartYeniKayitBaslik.Name = "lblKartYeniKayitBaslik";
            lblKartYeniKayitBaslik.Size = new Size(154, 18);
            lblKartYeniKayitBaslik.TabIndex = 0;
            lblKartYeniKayitBaslik.Text = "YENİ KAYIT (30 GÜN)";
            // 
            // lblYeniKayitDeger
            // 
            lblYeniKayitDeger.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblYeniKayitDeger.ForeColor = Color.FromArgb(24, 58, 74);
            lblYeniKayitDeger.Location = new Point(14, 42);
            lblYeniKayitDeger.Name = "lblYeniKayitDeger";
            lblYeniKayitDeger.Size = new Size(154, 44);
            lblYeniKayitDeger.TabIndex = 1;
            lblYeniKayitDeger.Text = "0";
            // 
            // pnlKartHedefeUlasan
            // 
            pnlKartHedefeUlasan.BackColor = Color.White;
            pnlKartHedefeUlasan.Controls.Add(lblKartHedefeUlasanBaslik);
            pnlKartHedefeUlasan.Controls.Add(lblHedefeUlasanDeger);
            pnlKartHedefeUlasan.Location = new Point(30, 192);
            pnlKartHedefeUlasan.Name = "pnlKartHedefeUlasan";
            pnlKartHedefeUlasan.Size = new Size(182, 100);
            pnlKartHedefeUlasan.TabIndex = 5;
            // 
            // lblKartHedefeUlasanBaslik
            // 
            lblKartHedefeUlasanBaslik.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblKartHedefeUlasanBaslik.ForeColor = Color.Gray;
            lblKartHedefeUlasanBaslik.Location = new Point(14, 16);
            lblKartHedefeUlasanBaslik.Name = "lblKartHedefeUlasanBaslik";
            lblKartHedefeUlasanBaslik.Size = new Size(154, 18);
            lblKartHedefeUlasanBaslik.TabIndex = 0;
            lblKartHedefeUlasanBaslik.Text = "HEDEFE ULAŞAN ÜYE";
            // 
            // lblHedefeUlasanDeger
            // 
            lblHedefeUlasanDeger.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblHedefeUlasanDeger.ForeColor = Color.FromArgb(32, 130, 115);
            lblHedefeUlasanDeger.Location = new Point(14, 42);
            lblHedefeUlasanDeger.Name = "lblHedefeUlasanDeger";
            lblHedefeUlasanDeger.Size = new Size(154, 44);
            lblHedefeUlasanDeger.TabIndex = 1;
            lblHedefeUlasanDeger.Text = "0";
            // 
            // pnlKartOrtalamaYas
            // 
            pnlKartOrtalamaYas.BackColor = Color.White;
            pnlKartOrtalamaYas.Controls.Add(lblKartOrtalamaYasBaslik);
            pnlKartOrtalamaYas.Controls.Add(lblOrtalamaYasDeger);
            pnlKartOrtalamaYas.Location = new Point(229, 192);
            pnlKartOrtalamaYas.Name = "pnlKartOrtalamaYas";
            pnlKartOrtalamaYas.Size = new Size(182, 100);
            pnlKartOrtalamaYas.TabIndex = 6;
            // 
            // lblKartOrtalamaYasBaslik
            // 
            lblKartOrtalamaYasBaslik.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblKartOrtalamaYasBaslik.ForeColor = Color.Gray;
            lblKartOrtalamaYasBaslik.Location = new Point(14, 16);
            lblKartOrtalamaYasBaslik.Name = "lblKartOrtalamaYasBaslik";
            lblKartOrtalamaYasBaslik.Size = new Size(154, 18);
            lblKartOrtalamaYasBaslik.TabIndex = 0;
            lblKartOrtalamaYasBaslik.Text = "ORTALAMA YAŞ";
            // 
            // lblOrtalamaYasDeger
            // 
            lblOrtalamaYasDeger.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblOrtalamaYasDeger.ForeColor = Color.FromArgb(24, 58, 74);
            lblOrtalamaYasDeger.Location = new Point(14, 42);
            lblOrtalamaYasDeger.Name = "lblOrtalamaYasDeger";
            lblOrtalamaYasDeger.Size = new Size(154, 44);
            lblOrtalamaYasDeger.TabIndex = 1;
            lblOrtalamaYasDeger.Text = "0";
            // 
            // pnlKartPopulerModul
            // 
            pnlKartPopulerModul.BackColor = Color.White;
            pnlKartPopulerModul.Controls.Add(lblKartPopulerModulBaslik);
            pnlKartPopulerModul.Controls.Add(lblPopulerModulDeger);
            pnlKartPopulerModul.Location = new Point(428, 192);
            pnlKartPopulerModul.Name = "pnlKartPopulerModul";
            pnlKartPopulerModul.Size = new Size(182, 100);
            pnlKartPopulerModul.TabIndex = 7;
            // 
            // lblKartPopulerModulBaslik
            // 
            lblKartPopulerModulBaslik.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblKartPopulerModulBaslik.ForeColor = Color.Gray;
            lblKartPopulerModulBaslik.Location = new Point(14, 16);
            lblKartPopulerModulBaslik.Name = "lblKartPopulerModulBaslik";
            lblKartPopulerModulBaslik.Size = new Size(154, 18);
            lblKartPopulerModulBaslik.TabIndex = 0;
            lblKartPopulerModulBaslik.Text = "EN POPÜLER MODÜL";
            // 
            // lblPopulerModulDeger
            // 
            lblPopulerModulDeger.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblPopulerModulDeger.ForeColor = Color.FromArgb(32, 130, 115);
            lblPopulerModulDeger.Location = new Point(14, 46);
            lblPopulerModulDeger.Name = "lblPopulerModulDeger";
            lblPopulerModulDeger.Size = new Size(154, 40);
            lblPopulerModulDeger.TabIndex = 1;
            lblPopulerModulDeger.Text = "Veri Yok";
            // 
            // pnlKartToplamOdak
            // 
            pnlKartToplamOdak.BackColor = Color.White;
            pnlKartToplamOdak.Controls.Add(lblKartToplamOdakBaslik);
            pnlKartToplamOdak.Controls.Add(lblToplamOdakDeger);
            pnlKartToplamOdak.Location = new Point(627, 192);
            pnlKartToplamOdak.Name = "pnlKartToplamOdak";
            pnlKartToplamOdak.Size = new Size(182, 100);
            pnlKartToplamOdak.TabIndex = 8;
            // 
            // lblKartToplamOdakBaslik
            // 
            lblKartToplamOdakBaslik.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblKartToplamOdakBaslik.ForeColor = Color.Gray;
            lblKartToplamOdakBaslik.Location = new Point(14, 16);
            lblKartToplamOdakBaslik.Name = "lblKartToplamOdakBaslik";
            lblKartToplamOdakBaslik.Size = new Size(154, 18);
            lblKartToplamOdakBaslik.TabIndex = 0;
            lblKartToplamOdakBaslik.Text = "TOPLAM ODAK SÜRESİ";
            // 
            // lblToplamOdakDeger
            // 
            lblToplamOdakDeger.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblToplamOdakDeger.ForeColor = Color.FromArgb(24, 58, 74);
            lblToplamOdakDeger.Location = new Point(14, 44);
            lblToplamOdakDeger.Name = "lblToplamOdakDeger";
            lblToplamOdakDeger.Size = new Size(154, 42);
            lblToplamOdakDeger.TabIndex = 1;
            lblToplamOdakDeger.Text = "0 dk";
            // 
            // pnlCinsiyetKart
            // 
            pnlCinsiyetKart.BackColor = Color.White;
            pnlCinsiyetKart.Controls.Add(lblCinsiyetKartBaslik);
            pnlCinsiyetKart.Controls.Add(lblKadinYuzde);
            pnlCinsiyetKart.Controls.Add(pbKadin);
            pnlCinsiyetKart.Controls.Add(lblErkekYuzde);
            pnlCinsiyetKart.Controls.Add(pbErkek);
            pnlCinsiyetKart.Controls.Add(lblBelirtilmemisNot);
            pnlCinsiyetKart.Controls.Add(lblAktiflikOraniNot);
            pnlCinsiyetKart.Location = new Point(30, 312);
            pnlCinsiyetKart.Name = "pnlCinsiyetKart";
            pnlCinsiyetKart.Size = new Size(378, 315);
            pnlCinsiyetKart.TabIndex = 9;
            // 
            // lblCinsiyetKartBaslik
            // 
            lblCinsiyetKartBaslik.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCinsiyetKartBaslik.ForeColor = Color.FromArgb(24, 58, 74);
            lblCinsiyetKartBaslik.Location = new Point(22, 20);
            lblCinsiyetKartBaslik.Name = "lblCinsiyetKartBaslik";
            lblCinsiyetKartBaslik.Size = new Size(334, 28);
            lblCinsiyetKartBaslik.TabIndex = 0;
            lblCinsiyetKartBaslik.Text = "Cinsiyet Dağılımı";
            // 
            // lblKadinYuzde
            // 
            lblKadinYuzde.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblKadinYuzde.ForeColor = Color.FromArgb(64, 64, 64);
            lblKadinYuzde.Location = new Point(22, 68);
            lblKadinYuzde.Name = "lblKadinYuzde";
            lblKadinYuzde.Size = new Size(334, 24);
            lblKadinYuzde.TabIndex = 1;
            lblKadinYuzde.Text = "Kadın: %0,0";
            // 
            // pbKadin
            // 
            pbKadin.Location = new Point(22, 96);
            pbKadin.Name = "pbKadin";
            pbKadin.Size = new Size(334, 24);
            pbKadin.TabIndex = 2;
            // 
            // lblErkekYuzde
            // 
            lblErkekYuzde.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblErkekYuzde.ForeColor = Color.FromArgb(64, 64, 64);
            lblErkekYuzde.Location = new Point(22, 140);
            lblErkekYuzde.Name = "lblErkekYuzde";
            lblErkekYuzde.Size = new Size(334, 24);
            lblErkekYuzde.TabIndex = 3;
            lblErkekYuzde.Text = "Erkek: %0,0";
            // 
            // pbErkek
            // 
            pbErkek.Location = new Point(22, 168);
            pbErkek.Name = "pbErkek";
            pbErkek.Size = new Size(334, 24);
            pbErkek.TabIndex = 4;
            // 
            // lblBelirtilmemisNot
            // 
            lblBelirtilmemisNot.Font = new Font("Segoe UI", 9F);
            lblBelirtilmemisNot.ForeColor = Color.Gray;
            lblBelirtilmemisNot.Location = new Point(22, 214);
            lblBelirtilmemisNot.Name = "lblBelirtilmemisNot";
            lblBelirtilmemisNot.Size = new Size(334, 40);
            lblBelirtilmemisNot.TabIndex = 5;
            lblBelirtilmemisNot.Text = "Belirtilmemiş: %0,0";
            // 
            // lblAktiflikOraniNot
            // 
            lblAktiflikOraniNot.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAktiflikOraniNot.ForeColor = Color.FromArgb(32, 130, 115);
            lblAktiflikOraniNot.Location = new Point(22, 266);
            lblAktiflikOraniNot.Name = "lblAktiflikOraniNot";
            lblAktiflikOraniNot.Size = new Size(334, 28);
            lblAktiflikOraniNot.TabIndex = 6;
            lblAktiflikOraniNot.Text = "Haftalık Aktiflik Oranı (WAU): %0";
            // 
            // pnlYasKart
            // 
            pnlYasKart.BackColor = Color.White;
            pnlYasKart.Controls.Add(lblYasKartBaslik);
            pnlYasKart.Controls.Add(lblYas1);
            pnlYasKart.Controls.Add(pbYas1);
            pnlYasKart.Controls.Add(lblYasSayi1);
            pnlYasKart.Controls.Add(lblYas2);
            pnlYasKart.Controls.Add(pbYas2);
            pnlYasKart.Controls.Add(lblYasSayi2);
            pnlYasKart.Controls.Add(lblYas3);
            pnlYasKart.Controls.Add(pbYas3);
            pnlYasKart.Controls.Add(lblYasSayi3);
            pnlYasKart.Controls.Add(lblYas4);
            pnlYasKart.Controls.Add(pbYas4);
            pnlYasKart.Controls.Add(lblYasSayi4);
            pnlYasKart.Controls.Add(lblYas5);
            pnlYasKart.Controls.Add(pbYas5);
            pnlYasKart.Controls.Add(lblYasSayi5);
            pnlYasKart.Location = new Point(431, 312);
            pnlYasKart.Name = "pnlYasKart";
            pnlYasKart.Size = new Size(378, 315);
            pnlYasKart.TabIndex = 10;
            // 
            // lblYasKartBaslik
            // 
            lblYasKartBaslik.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblYasKartBaslik.ForeColor = Color.FromArgb(24, 58, 74);
            lblYasKartBaslik.Location = new Point(22, 20);
            lblYasKartBaslik.Name = "lblYasKartBaslik";
            lblYasKartBaslik.Size = new Size(334, 28);
            lblYasKartBaslik.TabIndex = 0;
            lblYasKartBaslik.Text = "Yaş Dağılımı";
            // 
            // lblYas1
            // 
            lblYas1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblYas1.Location = new Point(22, 68);
            lblYas1.Name = "lblYas1";
            lblYas1.Size = new Size(65, 22);
            lblYas1.TabIndex = 1;
            lblYas1.Text = "18 Altı";
            // 
            // pbYas1
            // 
            pbYas1.Location = new Point(92, 68);
            pbYas1.Maximum = 1;
            pbYas1.Name = "pbYas1";
            pbYas1.Size = new Size(205, 20);
            pbYas1.TabIndex = 2;
            // 
            // lblYasSayi1
            // 
            lblYasSayi1.Font = new Font("Segoe UI", 9.5F);
            lblYasSayi1.Location = new Point(305, 68);
            lblYasSayi1.Name = "lblYasSayi1";
            lblYasSayi1.Size = new Size(55, 22);
            lblYasSayi1.TabIndex = 3;
            lblYasSayi1.Text = "0 kişi";
            // 
            // lblYas2
            // 
            lblYas2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblYas2.Location = new Point(22, 114);
            lblYas2.Name = "lblYas2";
            lblYas2.Size = new Size(65, 22);
            lblYas2.TabIndex = 4;
            lblYas2.Text = "18-24";
            // 
            // pbYas2
            // 
            pbYas2.Location = new Point(92, 114);
            pbYas2.Maximum = 1;
            pbYas2.Name = "pbYas2";
            pbYas2.Size = new Size(205, 20);
            pbYas2.TabIndex = 5;
            // 
            // lblYasSayi2
            // 
            lblYasSayi2.Font = new Font("Segoe UI", 9.5F);
            lblYasSayi2.Location = new Point(305, 114);
            lblYasSayi2.Name = "lblYasSayi2";
            lblYasSayi2.Size = new Size(55, 22);
            lblYasSayi2.TabIndex = 6;
            lblYasSayi2.Text = "0 kişi";
            // 
            // lblYas3
            // 
            lblYas3.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblYas3.Location = new Point(22, 160);
            lblYas3.Name = "lblYas3";
            lblYas3.Size = new Size(65, 22);
            lblYas3.TabIndex = 7;
            lblYas3.Text = "25-34";
            // 
            // pbYas3
            // 
            pbYas3.Location = new Point(92, 160);
            pbYas3.Maximum = 1;
            pbYas3.Name = "pbYas3";
            pbYas3.Size = new Size(205, 20);
            pbYas3.TabIndex = 8;
            // 
            // lblYasSayi3
            // 
            lblYasSayi3.Font = new Font("Segoe UI", 9.5F);
            lblYasSayi3.Location = new Point(305, 160);
            lblYasSayi3.Name = "lblYasSayi3";
            lblYasSayi3.Size = new Size(55, 22);
            lblYasSayi3.TabIndex = 9;
            lblYasSayi3.Text = "0 kişi";
            // 
            // lblYas4
            // 
            lblYas4.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblYas4.Location = new Point(22, 206);
            lblYas4.Name = "lblYas4";
            lblYas4.Size = new Size(65, 22);
            lblYas4.TabIndex = 10;
            lblYas4.Text = "35-44";
            // 
            // pbYas4
            // 
            pbYas4.Location = new Point(92, 206);
            pbYas4.Maximum = 1;
            pbYas4.Name = "pbYas4";
            pbYas4.Size = new Size(205, 20);
            pbYas4.TabIndex = 11;
            // 
            // lblYasSayi4
            // 
            lblYasSayi4.Font = new Font("Segoe UI", 9.5F);
            lblYasSayi4.Location = new Point(305, 206);
            lblYasSayi4.Name = "lblYasSayi4";
            lblYasSayi4.Size = new Size(55, 22);
            lblYasSayi4.TabIndex = 12;
            lblYasSayi4.Text = "0 kişi";
            // 
            // lblYas5
            // 
            lblYas5.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblYas5.Location = new Point(22, 252);
            lblYas5.Name = "lblYas5";
            lblYas5.Size = new Size(65, 22);
            lblYas5.TabIndex = 13;
            lblYas5.Text = "45+";
            // 
            // pbYas5
            // 
            pbYas5.Location = new Point(92, 252);
            pbYas5.Maximum = 1;
            pbYas5.Name = "pbYas5";
            pbYas5.Size = new Size(205, 20);
            pbYas5.TabIndex = 14;
            // 
            // lblYasSayi5
            // 
            lblYasSayi5.Font = new Font("Segoe UI", 9.5F);
            lblYasSayi5.Location = new Point(305, 252);
            lblYasSayi5.Name = "lblYasSayi5";
            lblYasSayi5.Size = new Size(55, 22);
            lblYasSayi5.TabIndex = 15;
            lblYasSayi5.Text = "0 kişi";
            // 
            // pnlUyeler
            // 
            pnlUyeler.BackColor = Color.FromArgb(244, 247, 249);
            pnlUyeler.Controls.Add(lblUyelerBaslik);
            pnlUyeler.Controls.Add(pnlArama);
            pnlUyeler.Controls.Add(dgvUyeler);
            pnlUyeler.Controls.Add(pnlSeciliOdak);
            pnlUyeler.Controls.Add(btnSeciliOdakGoster);
            pnlUyeler.Controls.Add(btnUyeSil);
            pnlUyeler.Location = new Point(220, 0);
            pnlUyeler.Name = "pnlUyeler";
            pnlUyeler.Size = new Size(840, 660);
            pnlUyeler.TabIndex = 0;
            pnlUyeler.Visible = false;
            // 
            // lblUyelerBaslik
            // 
            lblUyelerBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblUyelerBaslik.ForeColor = Color.FromArgb(24, 58, 74);
            lblUyelerBaslik.Location = new Point(30, 24);
            lblUyelerBaslik.Name = "lblUyelerBaslik";
            lblUyelerBaslik.Size = new Size(450, 36);
            lblUyelerBaslik.TabIndex = 0;
            lblUyelerBaslik.Text = "Üye Yönetimi";
            // 
            // pnlArama
            // 
            pnlArama.BackColor = Color.White;
            pnlArama.Controls.Add(lblAra);
            pnlArama.Controls.Add(txtUyeAra);
            pnlArama.Controls.Add(btnAraTemizle);
            pnlArama.Controls.Add(lblListelenenSayi);
            pnlArama.Location = new Point(30, 74);
            pnlArama.Name = "pnlArama";
            pnlArama.Size = new Size(779, 64);
            pnlArama.TabIndex = 1;
            // 
            // lblAra
            // 
            lblAra.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAra.ForeColor = Color.FromArgb(64, 64, 64);
            lblAra.Location = new Point(18, 21);
            lblAra.Name = "lblAra";
            lblAra.Size = new Size(120, 22);
            lblAra.TabIndex = 0;
            lblAra.Text = "Üye Ara (Ad):";
            // 
            // txtUyeAra
            // 
            txtUyeAra.Font = new Font("Segoe UI", 10F);
            txtUyeAra.Location = new Point(140, 18);
            txtUyeAra.Name = "txtUyeAra";
            txtUyeAra.Size = new Size(320, 30);
            txtUyeAra.TabIndex = 1;
            txtUyeAra.TextChanged += txtUyeAra_TextChanged;
            // 
            // btnAraTemizle
            // 
            btnAraTemizle.BackColor = Color.FromArgb(240, 244, 248);
            btnAraTemizle.Cursor = Cursors.Hand;
            btnAraTemizle.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 220);
            btnAraTemizle.FlatStyle = FlatStyle.Flat;
            btnAraTemizle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAraTemizle.ForeColor = Color.FromArgb(24, 58, 74);
            btnAraTemizle.Location = new Point(476, 17);
            btnAraTemizle.Name = "btnAraTemizle";
            btnAraTemizle.Size = new Size(105, 30);
            btnAraTemizle.TabIndex = 2;
            btnAraTemizle.Text = "Temizle";
            btnAraTemizle.UseVisualStyleBackColor = false;
            btnAraTemizle.Click += btnAraTemizle_Click;
            // 
            // lblListelenenSayi
            // 
            lblListelenenSayi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblListelenenSayi.ForeColor = Color.FromArgb(32, 130, 115);
            lblListelenenSayi.Location = new Point(595, 21);
            lblListelenenSayi.Name = "lblListelenenSayi";
            lblListelenenSayi.Size = new Size(166, 22);
            lblListelenenSayi.TabIndex = 3;
            lblListelenenSayi.Text = "0 Üye Listelendi";
            lblListelenenSayi.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dgvUyeler
            // 
            dgvUyeler.AllowUserToAddRows = false;
            dgvUyeler.AllowUserToDeleteRows = false;
            dgvUyeler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUyeler.BackgroundColor = Color.White;
            dgvUyeler.ColumnHeadersHeight = 29;
            dgvUyeler.Location = new Point(30, 154);
            dgvUyeler.MultiSelect = false;
            dgvUyeler.Name = "dgvUyeler";
            dgvUyeler.ReadOnly = true;
            dgvUyeler.RowHeadersVisible = false;
            dgvUyeler.RowHeadersWidth = 51;
            dgvUyeler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUyeler.Size = new Size(779, 390);
            dgvUyeler.TabIndex = 2;
            dgvUyeler.SelectionChanged += dgvUyeler_SelectionChanged;
            // 
            // pnlSeciliOdak
            // 
            pnlSeciliOdak.BackColor = Color.White;
            pnlSeciliOdak.Controls.Add(lblSeciliOdak);
            pnlSeciliOdak.Location = new Point(30, 562);
            pnlSeciliOdak.Name = "pnlSeciliOdak";
            pnlSeciliOdak.Size = new Size(410, 56);
            pnlSeciliOdak.TabIndex = 3;
            // 
            // lblSeciliOdak
            // 
            lblSeciliOdak.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSeciliOdak.ForeColor = Color.FromArgb(24, 58, 74);
            lblSeciliOdak.Location = new Point(16, 15);
            lblSeciliOdak.Name = "lblSeciliOdak";
            lblSeciliOdak.Size = new Size(378, 26);
            lblSeciliOdak.TabIndex = 0;
            lblSeciliOdak.Text = "Seçili Üye Odak Süresi: Bir üye seçiniz";
            // 
            // btnSeciliOdakGoster
            // 
            btnSeciliOdakGoster.BackColor = Color.FromArgb(32, 130, 115);
            btnSeciliOdakGoster.Cursor = Cursors.Hand;
            btnSeciliOdakGoster.FlatAppearance.BorderSize = 0;
            btnSeciliOdakGoster.FlatStyle = FlatStyle.Flat;
            btnSeciliOdakGoster.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSeciliOdakGoster.ForeColor = Color.White;
            btnSeciliOdakGoster.Location = new Point(456, 568);
            btnSeciliOdakGoster.Name = "btnSeciliOdakGoster";
            btnSeciliOdakGoster.Size = new Size(170, 44);
            btnSeciliOdakGoster.TabIndex = 4;
            btnSeciliOdakGoster.Text = "Odak Süresi";
            btnSeciliOdakGoster.UseVisualStyleBackColor = false;
            btnSeciliOdakGoster.Click += btnSeciliOdakGoster_Click;
            // 
            // btnUyeSil
            // 
            btnUyeSil.BackColor = Color.FromArgb(190, 70, 75);
            btnUyeSil.Cursor = Cursors.Hand;
            btnUyeSil.FlatAppearance.BorderSize = 0;
            btnUyeSil.FlatStyle = FlatStyle.Flat;
            btnUyeSil.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUyeSil.ForeColor = Color.White;
            btnUyeSil.Location = new Point(639, 568);
            btnUyeSil.Name = "btnUyeSil";
            btnUyeSil.Size = new Size(170, 44);
            btnUyeSil.TabIndex = 5;
            btnUyeSil.Text = "Seçili Üyeyi Sil";
            btnUyeSil.UseVisualStyleBackColor = false;
            btnUyeSil.Click += btnUyeSil_Click;
            // 
            // FrmAdminPaneli
            // 
            ClientSize = new Size(1060, 660);
            Controls.Add(pnlGenel);
            Controls.Add(pnlSolMenu);
            Controls.Add(pnlUyeler);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmAdminPaneli";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SOS - Admin İstatistik ve Yönetim Paneli";
            FormClosed += FrmAdminPaneli_FormClosed;
            Load += FrmAdminPaneli_Load;
            pnlSolMenu.ResumeLayout(false);
            pnlGenel.ResumeLayout(false);
            pnlKartToplamUye.ResumeLayout(false);
            pnlKartAktifUye.ResumeLayout(false);
            pnlKartSeriUye.ResumeLayout(false);
            pnlKartYeniKayit.ResumeLayout(false);
            pnlKartHedefeUlasan.ResumeLayout(false);
            pnlKartOrtalamaYas.ResumeLayout(false);
            pnlKartPopulerModul.ResumeLayout(false);
            pnlKartToplamOdak.ResumeLayout(false);
            pnlCinsiyetKart.ResumeLayout(false);
            pnlYasKart.ResumeLayout(false);
            pnlUyeler.ResumeLayout(false);
            pnlArama.ResumeLayout(false);
            pnlArama.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUyeler).EndInit();
            pnlSeciliOdak.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}