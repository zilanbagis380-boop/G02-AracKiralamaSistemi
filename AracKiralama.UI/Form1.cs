using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using AracKiralama.BLL;
using AracKiralama.Entities;

namespace AracKiralama.UI
{
    public partial class Form1 : Form
    {
        private readonly AracManager _aracManager = new();
        private readonly MusteriManager _musteriManager = new();
        private readonly KiralamaManager _kiralamaManager = new();

        private List<Arac> _araclar = new();
        private List<Musteri> _musteriler = new();
        private readonly List<string> _islemGecmisi = new();

        public Form1()
        {
            InitializeComponent();
            TabloyuHazirla();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            VerileriYukle();
        }

        private void VerileriYukle()
        {
            var hataliAdimlar = new List<string>();
            int? seciliAracId = (cmbArac.SelectedItem as Arac)?.Id;
            int? seciliMusteriId = (cmbMusteri.SelectedItem as Musteri)?.Id;

            try
            {
                _araclar = _aracManager.AraclariGetir();
                cmbArac.DataSource = null;
                cmbArac.DataSource = _araclar;
                cmbArac.DisplayMember = nameof(Arac.OzetBilgi);

                int aracSira = _araclar.FindIndex(a => a.Id == seciliAracId);
                if (aracSira >= 0) cmbArac.SelectedIndex = aracSira;
            }
            catch (Exception ex)
            {
                hataliAdimlar.Add("Araçlar: " + ex.Message);
            }

            try
            {
                _musteriler = _musteriManager.MusterileriListele();
                cmbMusteri.DataSource = null;
                cmbMusteri.DataSource = _musteriler;
                cmbMusteri.DisplayMember = nameof(Musteri.BilgiOzeti);

                int musteriSira = _musteriler.FindIndex(m => m.Id == seciliMusteriId);
                if (musteriSira >= 0) cmbMusteri.SelectedIndex = musteriSira;
            }
            catch (Exception ex)
            {
                hataliAdimlar.Add("Müşteriler: " + ex.Message);
            }

            try
            {
                _kiralamaManager.KiralamalariYenile();
            }
            catch (Exception ex)
            {
                hataliAdimlar.Add("Kiralamalar: " + ex.Message);
            }

            lblMesaj.Text = hataliAdimlar.Count == 0
                ? $"Veritabanı bağlı: {_araclar.Count} araç, {_musteriler.Count} müşteri yüklendi."
                : "Veritabanına bağlanılamadı: " + string.Join(" | ", hataliAdimlar);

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

            dgvGecmis.Columns.Add(YeniMetinKolonu("Saat", "Saat"));
            dgvGecmis.Columns.Add(YeniMetinKolonu("Islem", "İşlem"));
            dgvGecmis.Columns.Add(YeniMetinKolonu("Plaka", "Plaka"));
            dgvGecmis.Columns.Add(YeniMetinKolonu("Sinif", "Sınıf"));
            dgvGecmis.Columns.Add(YeniMetinKolonu("Musteri", "Müşteri"));
            dgvGecmis.Columns.Add(YeniMetinKolonu("Gun", "Gün"));
            dgvGecmis.Columns.Add(YeniMetinKolonu("Kira", "Kira Bedeli"));
            dgvGecmis.Columns.Add(YeniMetinKolonu("Hasar", "Hasar Bedeli"));
            dgvGecmis.Columns.Add(YeniMetinKolonu("Toplam", "Toplam Tutar"));
        }

        private static DataGridViewTextBoxColumn YeniMetinKolonu(string name, string headerText)
        {
            return new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = headerText
            };
        }

        private void DurumuGuncelle()
        {
            if (cmbArac.SelectedItem is Arac seciliArac)
            {
                string durum = seciliArac.KiradaMi ? "KİRADA" : "MÜSAİT (Kiralanabilir)";
                lblDurum.Text = $"{seciliArac.KategoriAciklama()}  Durum: {durum}";
            }
            else
            {
                lblDurum.Text = "Henüz araç seçilmedi.";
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

            if (arac == null || musteri == null)
            {
                lblMesaj.Text = "Lütfen araç ve müşteri seçin.";
                return;
            }

            int? gunSayisi = GunSayisiSec();
            if (gunSayisi == null) return;

            try
            {
                var sonuc = _kiralamaManager.Kirala(arac, musteri, DateTime.Now, gunSayisi.Value);
                lblMesaj.Text = sonuc.Mesaj;

                if (sonuc.Basarili)
                {
                    _islemGecmisi.Add($"[{DateTime.Now:HH:mm}] KİRALANDI: {arac.Plaka} [{arac.SinifEtiketi}] -> {musteri.AdSoyad} ({gunSayisi} gün)");
                    GecmisiGuncelle();
                    DurumuGuncelle();

                    dgvGecmis.Rows.Add(
                        DateTime.Now.ToString("HH:mm"),
                        "KİRALANDI",
                        arac.Plaka,
                        arac.SinifEtiketi,
                        musteri.AdSoyad,
                        $"{gunSayisi} gün",
                        "-",
                        "-",
                        "-");
                }
                else
                {
                    // Ekrandaki liste eskimiş olabilir; yenile ve ret nedenini göster.
                    VerileriYukle();
                    lblMesaj.Text = sonuc.Mesaj;
                }
            }
            catch (Exception ex)
            {
                lblMesaj.Text = "Kiralama hatası: " + ex.Message;
            }
        }

        private void BtnTeslimAl_Click(object sender, EventArgs e)
        {
            var arac = cmbArac.SelectedItem as Arac;
            if (arac == null)
            {
                lblMesaj.Text = "Lütfen teslim alınacak aracı seçin.";
                return;
            }

            HasarSeviyesi? secilenHasar = HasarSeviyesiSec();
            if (secilenHasar == null) return;

            DateTime teslimTarihi = DateTime.Now;

            try
            {
                var sonuc = _kiralamaManager.TeslimAl(arac, _musteriler, teslimTarihi, secilenHasar.Value);
                lblMesaj.Text = sonuc.Mesaj;

                if (sonuc.Basarili && sonuc.Kayit != null)
                {
                    _islemGecmisi.Add($"[{DateTime.Now:HH:mm}] TESLİM ALINDI: {arac.Plaka} [{arac.SinifEtiketi}] | {sonuc.Mesaj}");
                    GecmisiGuncelle();
                    DurumuGuncelle();

                    int gun = (sonuc.Kayit.BitisTarihi!.Value.Date - sonuc.Kayit.BaslangicTarihi.Date).Days;
                    if (gun < 1) gun = 1;

                    decimal kira = gun * sonuc.Kayit.GunlukUcret;
                    decimal hasar = sonuc.Kayit.HasarBedeli;
                    decimal toplam = sonuc.Kayit.ToplamTutar;

                    string musteriAdi = _musteriler
                        .FirstOrDefault(m => m.Id == sonuc.Kayit.MusteriId)?.AdSoyad ?? "Bilinmeyen";

                    dgvGecmis.Rows.Add(
                        DateTime.Now.ToString("HH:mm"),
                        "TESLİM ALINDI",
                        arac.Plaka,
                        arac.SinifEtiketi,
                        musteriAdi,
                        $"{gun} gün",
                        $"{kira:0.##} TL",
                        hasar > 0 ? $"{sonuc.Kayit.HasarSeviyesi} ({hasar:0.##} TL)" : "Yok (0 TL)",
                        $"{toplam:0.##} TL");
                }
                else
                {
                    VerileriYukle();
                    lblMesaj.Text = sonuc.Mesaj;
                }
            }
            catch (Exception ex)
            {
                lblMesaj.Text = "Teslim alma hatası: " + ex.Message;
            }
        }

        private void GecmisiGuncelle()
        {
            lblGecmis.Text = $"Bu oturumdaki işlemler (Toplam: {_islemGecmisi.Count})";
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (_islemGecmisi.Count == 0)
            {
                lblMesaj.Text = "Kaydedilecek işlem yok.";
                return;
            }

            if (dlgKaydet.ShowDialog(this) != DialogResult.OK)
            {
                lblMesaj.Text = "Kayıt iptal edildi.";
                return;
            }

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

        private void BtnYonetim_Click(object? sender, EventArgs e)
        {
            using var yonetimForm = new YonetimForm(_musteriManager, _aracManager);
            yonetimForm.ShowDialog(this);
            VerileriYukle();
        }

        private int? GunSayisiSec()
        {
            using var form = new Form
            {
                Text = "Kiralama Süresi",
                Size = new Size(280, 150),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lbl = new Label { Text = "Kaç gün kiralanacak?", Location = new Point(20, 18), AutoSize = true };
            var num = new NumericUpDown { Location = new Point(20, 42), Width = 220, Minimum = 1, Maximum = 365, Value = 1 };
            var btn = new Button { Text = "Tamam", DialogResult = DialogResult.OK, Location = new Point(140, 76), Width = 100 };
            form.Controls.AddRange(new Control[] { lbl, num, btn });
            form.AcceptButton = btn;

            return form.ShowDialog(this) == DialogResult.OK ? (int)num.Value : null;
        }

        private HasarSeviyesi? HasarSeviyesiSec()
        {
            using var form = new Form
            {
                Text = "Hasar Kontrolü",
                Size = new Size(280, 150),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lbl = new Label { Text = "Araçtaki hasar seviyesi:", Location = new Point(20, 18), AutoSize = true };
            var cmb = new ComboBox
            {
                Location = new Point(20, 42),
                Width = 220,
                DropDownStyle = ComboBoxStyle.DropDownList,
                DataSource = Enum.GetValues(typeof(HasarSeviyesi))
            };
            var btn = new Button { Text = "Onayla", DialogResult = DialogResult.OK, Location = new Point(140, 76), Width = 100 };
            form.Controls.AddRange(new Control[] { lbl, cmb, btn });
            form.AcceptButton = btn;

            return form.ShowDialog(this) == DialogResult.OK && cmb.SelectedItem is HasarSeviyesi secim
                ? secim
                : null;
        }
    }
}
