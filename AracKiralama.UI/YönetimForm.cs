using AracKiralama.BLL;
using AracKiralama.DAL;
using AracKiralama.Entities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace AracKiralama.UI
{
    public partial class YonetimForm : Form
    {
        private readonly MusteriManager _musteriManager;
        private readonly List<Arac> _araclar;

        // Müşteri kontrolleri
        private TextBox txtAdSoyad = null!;
        private TextBox txtEhliyetNo = null!;
        private DateTimePicker dtpEhliyetBitis = null!;
        private Button btnMusteriEkle = null!;

        // Araç kontrolleri
        private TextBox txtPlaka = null!;
        private TextBox txtMarka = null!;
        private TextBox txtModel = null!;
        private NumericUpDown numGunlukUcret = null!;
        private Button btnAracEkle = null!;

        private Label lblBilgi = null!;

        public YonetimForm(MusteriManager musteriManager, List<Arac> araclar)
        {
            _musteriManager = musteriManager;
            _araclar = araclar;

            ArayuzuOlustur();
        }

        private void ArayuzuOlustur()
        {
            Text = "Araç ve Müşteri Yönetimi";
            Size = new Size(560, 380);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            // --- SOL TARAF: YENİ MÜŞTERİ ---
            var grpMusteri = new GroupBox
            {
                Text = "Yeni Müşteri Ekle",
                Location = new Point(20, 20),
                Size = new Size(245, 255)
            };

            grpMusteri.Controls.Add(new Label { Text = "Ad Soyad:", Location = new Point(15, 30), AutoSize = true });
            txtAdSoyad = new TextBox { Location = new Point(15, 52), Width = 210 };
            grpMusteri.Controls.Add(txtAdSoyad);

            grpMusteri.Controls.Add(new Label { Text = "Ehliyet No:", Location = new Point(15, 88), AutoSize = true });
            txtEhliyetNo = new TextBox { Location = new Point(15, 110), Width = 210 };
            grpMusteri.Controls.Add(txtEhliyetNo);

            grpMusteri.Controls.Add(new Label { Text = "Ehliyet Bitiş Tarihi:", Location = new Point(15, 146), AutoSize = true });
            dtpEhliyetBitis = new DateTimePicker { Location = new Point(15, 168), Width = 210, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddYears(2) };
            grpMusteri.Controls.Add(dtpEhliyetBitis);

            btnMusteriEkle = new Button { Text = "Müşteri Ekle", Location = new Point(15, 205), Size = new Size(210, 35) };
            btnMusteriEkle.Click += BtnMusteriEkle_Click;
            grpMusteri.Controls.Add(btnMusteriEkle);

            // --- SAĞ TARAF: YENİ ARAÇ ---
            var grpArac = new GroupBox
            {
                Text = "Yeni Araç Ekle",
                Location = new Point(280, 20),
                Size = new Size(245, 255)
            };

            grpArac.Controls.Add(new Label { Text = "Plaka:", Location = new Point(15, 30), AutoSize = true });
            txtPlaka = new TextBox { Location = new Point(15, 52), Width = 210 };
            grpArac.Controls.Add(txtPlaka);

            grpArac.Controls.Add(new Label { Text = "Marka:", Location = new Point(15, 88), AutoSize = true });
            txtMarka = new TextBox { Location = new Point(15, 110), Width = 98 };
            grpArac.Controls.Add(txtMarka);

            grpArac.Controls.Add(new Label { Text = "Model:", Location = new Point(125, 88), AutoSize = true });
            txtModel = new TextBox { Location = new Point(125, 110), Width = 100 };
            grpArac.Controls.Add(txtModel);

            grpArac.Controls.Add(new Label { Text = "Günlük Ücret (TL):", Location = new Point(15, 146), AutoSize = true });
            numGunlukUcret = new NumericUpDown { Location = new Point(15, 168), Width = 210, Minimum = 500, Maximum = 50000, Increment = 100, Value = 1500 };
            grpArac.Controls.Add(numGunlukUcret);

            btnAracEkle = new Button { Text = "Araç Ekle", Location = new Point(15, 205), Size = new Size(210, 35) };
            btnAracEkle.Click += BtnAracEkle_Click;
            grpArac.Controls.Add(btnAracEkle);

            // Alt bilgi etiketi
            lblBilgi = new Label
            {
                Text = "Yeni kayıt ekledikten sonra pencereyi kapatıp ana ekrana dönebilirsiniz.",
                Location = new Point(20, 290),
                Size = new Size(505, 35),
                ForeColor = Color.DarkSlateGray
            };

            Controls.Add(grpMusteri);
            Controls.Add(grpArac);
            Controls.Add(lblBilgi);
        }

        private void BtnMusteriEkle_Click(object? sender, EventArgs e)
        {
            string adSoyad = txtAdSoyad.Text.Trim();
            string ehliyetNo = txtEhliyetNo.Text.Trim();

            if (string.IsNullOrWhiteSpace(adSoyad) || string.IsNullOrWhiteSpace(ehliyetNo))
            {
                lblBilgi.Text = "Lütfen ad soyad ve ehliyet numarasını eksiksiz girin.";
                lblBilgi.ForeColor = Color.Firebrick;
                return;
            }

            int yeniId = _musteriManager.MusterileriGetir().Count > 0
                ? _musteriManager.MusterileriGetir().Max(m => m.Id) + 1
                : 1;

            var yeniMusteri = new Musteri(yeniId, adSoyad, "-", ehliyetNo, dtpEhliyetBitis.Value.Date);
            _musteriManager.MusterileriGetir().Add(yeniMusteri);

            // Veritabanına kaydetmeyi dene
            try
            {
                var musteriRepo = new MusteriRepository();
                musteriRepo.Ekle(adSoyad, "-", ehliyetNo);
                lblBilgi.Text = $"Yeni müşteri eklendi (DB + Bellek): {adSoyad} ({ehliyetNo})";
                lblBilgi.ForeColor = Color.DarkGreen;
            }
            catch (Exception)
            {
                lblBilgi.Text = $"Yeni müşteri belleğe eklendi (DB ulaşılamadı): {adSoyad}";
                lblBilgi.ForeColor = Color.DarkOrange;
            }

            txtAdSoyad.Clear();
            txtEhliyetNo.Clear();
        }

        private void BtnAracEkle_Click(object? sender, EventArgs e)
        {
            string plaka = txtPlaka.Text.Trim().ToUpper();
            string marka = txtMarka.Text.Trim();
            string model = txtModel.Text.Trim();
            decimal ucret = numGunlukUcret.Value;

            if (string.IsNullOrWhiteSpace(plaka) || string.IsNullOrWhiteSpace(marka) || string.IsNullOrWhiteSpace(model))
            {
                lblBilgi.Text = "Lütfen plaka, marka ve model alanlarını eksiksiz girin.";
                lblBilgi.ForeColor = Color.Firebrick;
                return;
            }

            if (_araclar.Any(a => a.Plaka.Equals(plaka, StringComparison.OrdinalIgnoreCase)))
            {
                lblBilgi.Text = $"{plaka} plakalı araç sistemde zaten kayıtlı!";
                lblBilgi.ForeColor = Color.Firebrick;
                return;
            }

            int yeniId = _araclar.Count > 0 ? _araclar.Max(a => a.Id) + 1 : 1;

            var yeniArac = new Arac(yeniId, plaka, marka, model, ucret);
            _araclar.Add(yeniArac);

            // Veritabanına kaydetmeyi dene
            try
            {
                var aracRepo = new AracRepository();
                aracRepo.Ekle(plaka, marka, model, ucret);
                lblBilgi.Text = $"Yeni araç eklendi (DB + Bellek): {plaka} - {marka} {model}";
                lblBilgi.ForeColor = Color.DarkGreen;
            }
            catch (Exception)
            {
                lblBilgi.Text = $"Yeni araç belleğe eklendi (DB ulaşılamadı): {plaka}";
                lblBilgi.ForeColor = Color.DarkOrange;
            }

            txtPlaka.Clear();
            txtMarka.Clear();
            txtModel.Clear();
        }
    }
}
