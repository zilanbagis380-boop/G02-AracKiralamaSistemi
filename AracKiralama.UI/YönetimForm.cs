using System;
using System.Drawing;
using System.Windows.Forms;
using AracKiralama.BLL;

namespace AracKiralama.UI
{
    public partial class YonetimForm : Form
    {
        private readonly MusteriManager _musteriManager;
        private readonly AracManager _aracManager;

        // Müşteri kontrolleri
        private TextBox txtAdSoyad = null!;
        private TextBox txtTelefon = null!;
        private TextBox txtEhliyetNo = null!;
        private NumericUpDown numEhliyetYili = null!;
        private DateTimePicker dtpEhliyetBitis = null!;
        private Button btnMusteriEkle = null!;

        // Araç kontrolleri
        private TextBox txtPlaka = null!;
        private TextBox txtMarka = null!;
        private TextBox txtModel = null!;
        private NumericUpDown numGunlukUcret = null!;
        private Button btnAracEkle = null!;

        private Label lblBilgi = null!;

        public YonetimForm(MusteriManager musteriManager, AracManager aracManager)
        {
            _musteriManager = musteriManager;
            _aracManager = aracManager;

            ArayuzuOlustur();
        }

        private void ArayuzuOlustur()
        {
            Text = "Araç ve Müşteri Yönetimi";
            Size = new Size(560, 440);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            // --- SOL TARAF: YENİ MÜŞTERİ ---
            var grpMusteri = new GroupBox
            {
                Text = "Yeni Müşteri Ekle",
                Location = new Point(20, 20),
                Size = new Size(245, 325)
            };

            grpMusteri.Controls.Add(new Label { Text = "Ad Soyad:", Location = new Point(15, 28), AutoSize = true });
            txtAdSoyad = new TextBox { Location = new Point(15, 48), Width = 210 };
            grpMusteri.Controls.Add(txtAdSoyad);

            grpMusteri.Controls.Add(new Label { Text = "Telefon:", Location = new Point(15, 80), AutoSize = true });
            txtTelefon = new TextBox { Location = new Point(15, 100), Width = 210 };
            grpMusteri.Controls.Add(txtTelefon);

            grpMusteri.Controls.Add(new Label { Text = "Ehliyet No:", Location = new Point(15, 132), AutoSize = true });
            txtEhliyetNo = new TextBox { Location = new Point(15, 152), Width = 210 };
            grpMusteri.Controls.Add(txtEhliyetNo);

            grpMusteri.Controls.Add(new Label { Text = "Ehliyet Alış Yılı:", Location = new Point(15, 184), AutoSize = true });
            numEhliyetYili = new NumericUpDown
            {
                Location = new Point(15, 204),
                Width = 95,
                Minimum = 1970,
                Maximum = DateTime.Today.Year,
                Value = DateTime.Today.Year - 3
            };
            grpMusteri.Controls.Add(numEhliyetYili);

            grpMusteri.Controls.Add(new Label { Text = "Bitiş Tarihi:", Location = new Point(120, 184), AutoSize = true });
            dtpEhliyetBitis = new DateTimePicker
            {
                Location = new Point(120, 204),
                Width = 105,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today.AddYears(5)
            };
            grpMusteri.Controls.Add(dtpEhliyetBitis);

            btnMusteriEkle = new Button { Text = "Müşteri Ekle", Location = new Point(15, 260), Size = new Size(210, 38) };
            btnMusteriEkle.Click += BtnMusteriEkle_Click;
            grpMusteri.Controls.Add(btnMusteriEkle);

            // --- SAĞ TARAF: YENİ ARAÇ ---
            var grpArac = new GroupBox
            {
                Text = "Araç Yönetimi",
                Location = new Point(280, 20),
                Size = new Size(245, 325)
            };

            grpArac.Controls.Add(new Label { Text = "Plaka:", Location = new Point(15, 28), AutoSize = true });
            txtPlaka = new TextBox { Location = new Point(15, 48), Width = 210 };
            grpArac.Controls.Add(txtPlaka);

            grpArac.Controls.Add(new Label { Text = "Marka:", Location = new Point(15, 80), AutoSize = true });
            txtMarka = new TextBox { Location = new Point(15, 100), Width = 98 };
            grpArac.Controls.Add(txtMarka);

            grpArac.Controls.Add(new Label { Text = "Model:", Location = new Point(125, 80), AutoSize = true });
            txtModel = new TextBox { Location = new Point(125, 100), Width = 100 };
            grpArac.Controls.Add(txtModel);

            grpArac.Controls.Add(new Label { Text = "Günlük Ücret (TL):", Location = new Point(15, 132), AutoSize = true });
            numGunlukUcret = new NumericUpDown
            {
                Location = new Point(15, 152),
                Width = 210,
                Minimum = 500,
                Maximum = 50000,
                Increment = 100,
                Value = 1500
            };
            grpArac.Controls.Add(numGunlukUcret);

            var btnAracGuncelle = new Button { Text = "Güncelle", Location = new Point(15, 205), Size = new Size(100, 35) };
            btnAracGuncelle.Click += BtnAracGuncelle_Click;
            grpArac.Controls.Add(btnAracGuncelle);

            var btnAracSil = new Button { Text = "Araç Sil", Location = new Point(125, 205), Size = new Size(100, 35) };
            btnAracSil.Click += BtnAracSil_Click;
            grpArac.Controls.Add(btnAracSil);

            btnAracEkle = new Button { Text = "Araç Ekle", Location = new Point(15, 260), Size = new Size(210, 38) };
            btnAracEkle.Click += BtnAracEkle_Click;
            grpArac.Controls.Add(btnAracEkle);

            lblBilgi = new Label
            {
                Text = "Yeni kayıt ekledikten sonra pencereyi kapatıp ana ekrana dönebilirsiniz.",
                Location = new Point(20, 358),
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
            string telefon = string.IsNullOrWhiteSpace(txtTelefon.Text) ? "-" : txtTelefon.Text.Trim();
            string ehliyetNo = txtEhliyetNo.Text.Trim().ToUpperInvariant();

            if (string.IsNullOrWhiteSpace(adSoyad) || string.IsNullOrWhiteSpace(ehliyetNo))
            {
                lblBilgi.Text = "Lütfen ad soyad ve ehliyet numarasını eksiksiz girin.";
                lblBilgi.ForeColor = Color.Firebrick;
                return;
            }

            try
            {
                bool eklendi = _musteriManager.MusteriEkle(
                    adSoyad, telefon, ehliyetNo, dtpEhliyetBitis.Value.Date, (int)numEhliyetYili.Value);

                if (eklendi)
                {
                    lblBilgi.Text = $"Müşteri veritabanına eklendi: {adSoyad} ({ehliyetNo})";
                    lblBilgi.ForeColor = Color.DarkGreen;
                    txtAdSoyad.Clear();
                    txtTelefon.Clear();
                    txtEhliyetNo.Clear();
                }
                else
                {
                    lblBilgi.Text = "Bu ehliyet numarası zaten kayıtlı!";
                    lblBilgi.ForeColor = Color.Firebrick;
                }
            }
            catch (Exception ex)
            {
                lblBilgi.Text = "Veritabanı hatası: " + ex.Message;
                lblBilgi.ForeColor = Color.Firebrick;
            }
        }

        private void BtnAracEkle_Click(object? sender, EventArgs e)
        {
            string plaka = txtPlaka.Text.Trim().ToUpperInvariant();
            string marka = txtMarka.Text.Trim();
            string model = txtModel.Text.Trim();
            decimal ucret = numGunlukUcret.Value;

            if (string.IsNullOrWhiteSpace(plaka) || string.IsNullOrWhiteSpace(marka) || string.IsNullOrWhiteSpace(model))
            {
                lblBilgi.Text = "Lütfen plaka, marka ve model alanlarını eksiksiz girin.";
                lblBilgi.ForeColor = Color.Firebrick;
                return;
            }

            try
            {
                bool eklendi = _aracManager.AracEkle(plaka, marka, model, ucret);
                if (eklendi)
                {
                    lblBilgi.Text = $"Araç veritabanına eklendi: {plaka} - {marka} {model}";
                    lblBilgi.ForeColor = Color.DarkGreen;
                    txtPlaka.Clear();
                    txtMarka.Clear();
                    txtModel.Clear();
                }
                else
                {
                    lblBilgi.Text = $"{plaka} plakalı araç zaten kayıtlı!";
                    lblBilgi.ForeColor = Color.Firebrick;
                }
            }
            catch (Exception ex)
            {
                lblBilgi.Text = "Veritabanı hatası: " + ex.Message;
                lblBilgi.ForeColor = Color.Firebrick;
            }
        }

        private void BtnAracGuncelle_Click(object? sender, EventArgs e)
        {
            string plaka = txtPlaka.Text.Trim().ToUpperInvariant();
            string marka = txtMarka.Text.Trim();
            string model = txtModel.Text.Trim();
            decimal ucret = numGunlukUcret.Value;

            if (string.IsNullOrWhiteSpace(plaka) || string.IsNullOrWhiteSpace(marka) || string.IsNullOrWhiteSpace(model))
            {
                lblBilgi.Text = "Güncellemek için plaka, marka ve model girin.";
                lblBilgi.ForeColor = Color.Firebrick;
                return;
            }

            try
            {
                bool guncellendi = _aracManager.AracGuncelle(plaka, marka, model, ucret);
                lblBilgi.Text = guncellendi ? $"{plaka} güncellendi." : $"{plaka} bulunamadı.";
                lblBilgi.ForeColor = guncellendi ? Color.DarkGreen : Color.Firebrick;

                if (guncellendi)
                {
                    txtPlaka.Clear();
                    txtMarka.Clear();
                    txtModel.Clear();
                }
            }
            catch (Exception ex)
            {
                lblBilgi.Text = "Güncelleme hatası: " + ex.Message;
                lblBilgi.ForeColor = Color.Firebrick;
            }
        }

        private void BtnAracSil_Click(object? sender, EventArgs e)
        {
            string plaka = txtPlaka.Text.Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(plaka))
            {
                lblBilgi.Text = "Silmek için plaka girin.";
                lblBilgi.ForeColor = Color.Firebrick;
                return;
            }

            try
            {
                bool silindi = _aracManager.AracSil(plaka);
                lblBilgi.Text = silindi ? $"{plaka} silindi." : $"{plaka} bulunamadı.";
                lblBilgi.ForeColor = silindi ? Color.DarkGreen : Color.Firebrick;

                if (silindi)
                {
                    txtPlaka.Clear();
                    txtMarka.Clear();
                    txtModel.Clear();
                }
            }
            catch (Exception ex)
            {
                lblBilgi.Text = "Silme hatası (aktif kiralama kaydı olabilir): " + ex.Message;
                lblBilgi.ForeColor = Color.Firebrick;
            }
        }
    }
}
