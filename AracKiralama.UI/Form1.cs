using AracKiralama.BLL;
using AracKiralama.Entities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace AracKiralama.UI
{
    public partial class Form1 : Form
    {
        private readonly KiralamaManager _kiralamaManager = new();
        private readonly MusteriManager _musteriManager = new();
        private readonly List<Arac> _araclar = OrnekAraclar.ListeyiGetir();
        private readonly List<string> _islemGecmisi = new();

        public Form1()
        {
            InitializeComponent();
            VerileriYukle();
            TabloyuHazirla();
        }

        private void VerileriYukle()
        {
            cmbArac.DataSource = null;
            cmbArac.DataSource = _araclar;
            cmbArac.DisplayMember = nameof(Arac.OzetBilgi);

            cmbMusteri.DataSource = null;
            cmbMusteri.DataSource = _musteriManager.MusterileriGetir();
            cmbMusteri.DisplayMember = nameof(Musteri.BilgiOzeti);

            DurumuGuncelle();
        }

        private void TabloyuHazirla()
        {
            dgvGecmis.Columns.Clear();
            dgvGecmis.AutoGenerateColumns = false;
            dgvGecmis.ReadOnly = true;
            dgvGecmis.AllowUserToAddRows = false;
            dgvGecmis.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGecmis.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvGecmis.Columns.Add("Saat", "Saat");
            dgvGecmis.Columns.Add("Islem", "İşlem");
            dgvGecmis.Columns.Add("Plaka", "Plaka");
            dgvGecmis.Columns.Add("Musteri", "Müşteri");
            dgvGecmis.Columns.Add("Gun", "Gün");
            dgvGecmis.Columns.Add("Kira", "Kira Bedeli");
            dgvGecmis.Columns.Add("Hasar", "Hasar Bedeli");
            dgvGecmis.Columns.Add("Toplam", "Toplam Tutar");
        }

        private void DurumuGuncelle()
        {
            if (cmbArac.SelectedItem is Arac seciliArac)
            {
                lblDurum.Text = seciliArac.KiradaMi
                    ? $"Durum: KİRADA ({seciliArac.AktifMusteriBilgi})"
                    : "Durum: MÜSAİT (Kiralanabilir)";
            }
        }

        private void SecimDegisti(object sender, EventArgs e)
        {
            DurumuGuncelle();
        }

        private void lblArac_Click(object sender, EventArgs e) { }

        private void BtnKirala_Click(object sender, EventArgs e)
        {
            var arac = cmbArac.SelectedItem as Arac;
            var musteri = cmbMusteri.SelectedItem as Musteri;

            var sonuc = _kiralamaManager.Kirala(arac, musteri, DateTime.Now, 1);
            lblMesaj.Text = sonuc.Mesaj;

            if (sonuc.Basarili)
            {
                _islemGecmisi.Add($"[{DateTime.Now:HH:mm}] KİRALANDI: {arac!.Plaka} -> {musteri!.AdSoyad}");
                GecmisiGuncelle();
                DurumuGuncelle();

                dgvGecmis.Rows.Add(
                    DateTime.Now.ToString("HH:mm"),
                    "KİRALANDI",
                    arac.Plaka,
                    musteri.AdSoyad,
                    "-",
                    "-",
                    "-",
                    "-"
                );
            }
        }

        private void BtnTeslimAl_Click(object sender, EventArgs e)
        {
            var arac = cmbArac.SelectedItem as Arac;
            DateTime teslimTarihi = DateTime.Now.AddDays(1);

            var sonuc = _kiralamaManager.TeslimAl(arac, _musteriManager.MusterileriGetir(), teslimTarihi);
            lblMesaj.Text = sonuc.Mesaj;

            if (sonuc.Basarili)
            {
                _islemGecmisi.Add($"[{DateTime.Now:HH:mm}] TESLİM ALINDI: {arac!.Plaka} | {sonuc.Mesaj}");
                GecmisiGuncelle();
                DurumuGuncelle();

                if (sonuc.Kayit != null)
                {
                    int gun = (int)Math.Ceiling((teslimTarihi - sonuc.Kayit.BaslangicTarihi).TotalDays);
                    if (gun < 1) gun = 1;

                    decimal kira = gun * arac.GunlukUcret;
                    decimal hasar = sonuc.Kayit.HasarBedeli;
                    decimal toplam = kira + hasar;

                    string musteriAdi = _musteriManager.MusterileriGetir()
                        .FirstOrDefault(m => m.Id == sonuc.Kayit.MusteriId)?.AdSoyad ?? "Bilinmeyen";

                    dgvGecmis.Rows.Add(
                        DateTime.Now.ToString("HH:mm"),
                        "TESLİM ALINDI",
                        arac.Plaka,
                        musteriAdi,
                        $"{gun} gün",
                        $"{kira:0.##} TL",
                        hasar > 0 ? $"{sonuc.Kayit.HasarSeviyesi} ({hasar:0.##} TL)" : "Yok (0 TL)",
                        $"{toplam:0.##} TL"
                    );
                }
            }
        }

        private void GecmisiGuncelle()
        {
            lblGecmis.Text = $"Bu oturumdaki işlemler (Toplam: {_islemGecmisi.Count})";
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (dlgKaydet.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.WriteAllLines(dlgKaydet.FileName, _islemGecmisi);
                    lblMesaj.Text = "İşlem geçmişi dosyaya kaydedildi.";
                }
                catch (Exception ex)
                {
                    lblMesaj.Text = "Dosya kaydedilemedi: " + ex.Message;
                }
            }
        }
        private void BtnYonetim_Click(object? sender, EventArgs e)
        {
            using var yonetimForm = new YonetimForm(_musteriManager, _araclar);
            yonetimForm.ShowDialog(this);
            VerileriYukle();
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                var repo = new AracKiralama.DAL.AracRepository();
                var liste = repo.Listele();
                lblMesaj.Text = $"Veritabanı bağlantısı aktif ({liste.Count} araç bulundu).";
            }
            catch (Exception)
            {
                lblMesaj.Text = "Veritabanına şu an ulaşılamıyor; uygulama yerel verilerle çalışıyor.";
            }
        }

    }
}
