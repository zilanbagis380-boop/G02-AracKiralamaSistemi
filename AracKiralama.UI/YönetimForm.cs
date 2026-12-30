using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using AracKiralama.BLL;
using AracKiralama.Entities;

namespace AracKiralama.UI
{
    public partial class YonetimForm : Form
    {
        private readonly MusteriManager _musteriManager;
        private readonly AracManager _aracManager;

        private List<Musteri> _musteriler = new List<Musteri>();

        private ComboBox cmbMusteriSec = null!;
        private TextBox txtAdSoyad = null!;
        private TextBox txtTelefon = null!;
        private TextBox txtEhliyetNo = null!;
        private NumericUpDown numEhliyetYili = null!;
        private DateTimePicker dtpEhliyetBitis = null!;
        private Button btnMusteriGuncelle = null!;
        private Button btnMusteriSil = null!;
        private Button btnMusteriEkle = null!;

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

            // Liste form açılırken yüklenir; kurucuda seçim temizlenemez.
            Load += (_, _) => MusterileriYukle();
        }

        private void ArayuzuOlustur()
        {
            Text = "Araç ve Müşteri Yönetimi";
            Size = new Size(580, 485);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var grpMusteri = new GroupBox
            {
                Text = "Müşteri Yönetimi",
                Location = new Point(20, 20),
                Size = new Size(260, 375)
            };

            grpMusteri.Controls.Add(new Label { Text = "Kayıtlı Müşteri:", Location = new Point(15, 24), AutoSize = true });
            cmbMusteriSec = new ComboBox
            {
                Location = new Point(15, 44),
                Width = 230,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbMusteriSec.SelectedIndexChanged += CmbMusteriSec_SelectedIndexChanged;
            grpMusteri.Controls.Add(cmbMusteriSec);

            grpMusteri.Controls.Add(new Label { Text = "Ad Soyad:", Location = new Point(15, 76), AutoSize = true });
            txtAdSoyad = new TextBox { Location = new Point(15, 96), Width = 230 };
            grpMusteri.Controls.Add(txtAdSoyad);

            grpMusteri.Controls.Add(new Label { Text = "Telefon:", Location = new Point(15, 128), AutoSize = true });
            txtTelefon = new TextBox { Location = new Point(15, 148), Width = 230 };
            grpMusteri.Controls.Add(txtTelefon);

            grpMusteri.Controls.Add(new Label { Text = "Ehliyet No:", Location = new Point(15, 180), AutoSize = true });
            txtEhliyetNo = new TextBox { Location = new Point(15, 200), Width = 230 };
            grpMusteri.Controls.Add(txtEhliyetNo);

            grpMusteri.Controls.Add(new Label { Text = "Ehliyet Alış Yılı:", Location = new Point(15, 232), AutoSize = true });
            numEhliyetYili = new NumericUpDown
            {
                Location = new Point(15, 252),
                Width = 105,
                Minimum = 1970,
                Maximum = DateTime.Today.Year,
                Value = DateTime.Today.Year - 3
            };
            grpMusteri.Controls.Add(numEhliyetYili);

            grpMusteri.Controls.Add(new Label { Text = "Bitiş Tarihi:", Location = new Point(130, 232), AutoSize = true });
            dtpEhliyetBitis = new DateTimePicker
            {
                Location = new Point(130, 252),
                Width = 115,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today.AddYears(5)
            };
            grpMusteri.Controls.Add(dtpEhliyetBitis);

            btnMusteriGuncelle = new Button { Text = "Güncelle", Location = new Point(15, 290), Size = new Size(110, 32) };
            btnMusteriGuncelle.Click += BtnMusteriGuncelle_Click;
            grpMusteri.Controls.Add(btnMusteriGuncelle);

            btnMusteriSil = new Button { Text = "Müşteri Sil", Location = new Point(135, 290), Size = new Size(110, 32) };
            btnMusteriSil.Click += BtnMusteriSil_Click;
            grpMusteri.Controls.Add(btnMusteriSil);

            btnMusteriEkle = new Button { Text = "Müşteri Ekle", Location = new Point(15, 328), Size = new Size(230, 34) };
            btnMusteriEkle.Click += BtnMusteriEkle_Click;
            grpMusteri.Controls.Add(btnMusteriEkle);

            var grpArac = new GroupBox
            {
                Text = "Araç Yönetimi",
                Location = new Point(295, 20),
                Size = new Size(250, 375)
            };

            grpArac.Controls.Add(new Label { Text = "Plaka:", Location = new Point(15, 28), AutoSize = true });
            txtPlaka = new TextBox { Location = new Point(15, 48), Width = 220 };
            grpArac.Controls.Add(txtPlaka);

            grpArac.Controls.Add(new Label { Text = "Marka:", Location = new Point(15, 80), AutoSize = true });
            txtMarka = new TextBox { Location = new Point(15, 100), Width = 105 };
            grpArac.Controls.Add(txtMarka);

            grpArac.Controls.Add(new Label { Text = "Model:", Location = new Point(130, 80), AutoSize = true });
            txtModel = new TextBox { Location = new Point(130, 100), Width = 105 };
            grpArac.Controls.Add(txtModel);

            grpArac.Controls.Add(new Label { Text = "Günlük Ücret (TL):", Location = new Point(15, 132), AutoSize = true });
            numGunlukUcret = new NumericUpDown
            {
                Location = new Point(15, 152),
                Width = 220,
                Minimum = 500,
                Maximum = 50000,
                Increment = 100,
                Value = 1500
            };
            grpArac.Controls.Add(numGunlukUcret);

            var btnAracGuncelle = new Button { Text = "Güncelle", Location = new Point(15, 290), Size = new Size(105, 32) };
            btnAracGuncelle.Click += BtnAracGuncelle_Click;
            grpArac.Controls.Add(btnAracGuncelle);

            var btnAracSil = new Button { Text = "Araç Sil", Location = new Point(130, 290), Size = new Size(105, 32) };
            btnAracSil.Click += BtnAracSil_Click;
            grpArac.Controls.Add(btnAracSil);

            btnAracEkle = new Button { Text = "Araç Ekle", Location = new Point(15, 328), Size = new Size(220, 34) };
            btnAracEkle.Click += BtnAracEkle_Click;
            grpArac.Controls.Add(btnAracEkle);

            lblBilgi = new Label
            {
                Text = "Yeni kayıt ekledikten sonra pencereyi kapatıp ana ekrana dönebilirsiniz.",
                Location = new Point(20, 408),
                Size = new Size(525, 35),
                ForeColor = Color.DarkSlateGray
            };

            Controls.Add(grpMusteri);
            Controls.Add(grpArac);
            Controls.Add(lblBilgi);
        }

        private void MusterileriYukle()
        {
            try
            {
                _musteriler = _musteriManager.MusterileriListele();
                cmbMusteriSec.DataSource = null;
                cmbMusteriSec.DisplayMember = "AdSoyad";
                cmbMusteriSec.ValueMember = "Id";
                cmbMusteriSec.DataSource = _musteriler;

                // İlk müşteri kendiliğinden seçilip alanları doldurmasın.
                cmbMusteriSec.SelectedIndex = -1;
                MusteriAlanlariniTemizle();
            }
            catch (Exception ex)
            {
                lblBilgi.Text = "Müşteri listesi yüklenemedi: " + ex.Message;
                lblBilgi.ForeColor = Color.Firebrick;
            }
        }

        private void CmbMusteriSec_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbMusteriSec.SelectedItem is not Musteri secili)
                return;

            txtAdSoyad.Text = secili.AdSoyad;
            txtTelefon.Text = secili.Telefon == "-" ? string.Empty : secili.Telefon;
            txtEhliyetNo.Text = secili.EhliyetNo == "-" ? string.Empty : secili.EhliyetNo;
            dtpEhliyetBitis.Value = secili.EhliyetSonTarihi;
            numEhliyetYili.Value = Math.Clamp(
                secili.EhliyetVerilisTarihi.Year,
                (int)numEhliyetYili.Minimum,
                (int)numEhliyetYili.Maximum);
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
                    adSoyad, telefon, ehliyetNo, dtpEhliyetBitis.Value.Date, (int)numEhliyetYili.Value, out string hata);

                if (eklendi)
                {
                    lblBilgi.Text = $"Müşteri veritabanına eklendi: {adSoyad} ({ehliyetNo})";
                    lblBilgi.ForeColor = Color.DarkGreen;
                    MusteriAlanlariniTemizle();
                    MusterileriYukle();
                }
                else
                {
                    lblBilgi.Text = string.IsNullOrWhiteSpace(hata) ? "Bu ehliyet numarası zaten kayıtlı!" : hata;
                    lblBilgi.ForeColor = Color.Firebrick;
                }
            }
            catch (Exception ex)
            {
                lblBilgi.Text = "Veritabanı hatası: " + ex.Message;
                lblBilgi.ForeColor = Color.Firebrick;
            }
        }

        private void BtnMusteriGuncelle_Click(object? sender, EventArgs e)
        {
            if (cmbMusteriSec.SelectedItem is not Musteri secili)
            {
                lblBilgi.Text = "Önce güncellenecek müşteriyi seçin.";
                lblBilgi.ForeColor = Color.Firebrick;
                return;
            }

            string adSoyad = txtAdSoyad.Text.Trim();
            string telefon = string.IsNullOrWhiteSpace(txtTelefon.Text) ? "-" : txtTelefon.Text.Trim();
            string ehliyetNo = txtEhliyetNo.Text.Trim().ToUpperInvariant();

            if (string.IsNullOrWhiteSpace(adSoyad) || string.IsNullOrWhiteSpace(ehliyetNo))
            {
                lblBilgi.Text = "Güncellemek için ad soyad ve ehliyet numarası girin.";
                lblBilgi.ForeColor = Color.Firebrick;
                return;
            }

            try
            {
                bool guncellendi = _musteriManager.MusteriGuncelle(
                    secili.Id,
                    adSoyad,
                    telefon,
                    ehliyetNo,
                    dtpEhliyetBitis.Value.Date,
                    (int)numEhliyetYili.Value,
                    out string hata);

                if (guncellendi)
                {
                    lblBilgi.Text = $"Müşteri güncellendi: {adSoyad}";
                    lblBilgi.ForeColor = Color.DarkGreen;
                    MusteriAlanlariniTemizle();
                    MusterileriYukle();
                }
                else
                {
                    lblBilgi.Text = string.IsNullOrWhiteSpace(hata) ? "Müşteri güncellenemedi." : hata;
                    lblBilgi.ForeColor = Color.Firebrick;
                }
            }
            catch (Exception ex)
            {
                lblBilgi.Text = "Güncelleme hatası: " + ex.Message;
                lblBilgi.ForeColor = Color.Firebrick;
            }
        }

        private void BtnMusteriSil_Click(object? sender, EventArgs e)
        {
            if (cmbMusteriSec.SelectedItem is not Musteri secili)
            {
                lblBilgi.Text = "Önce silinecek müşteriyi seçin.";
                lblBilgi.ForeColor = Color.Firebrick;
                return;
            }

            var onay = MessageBox.Show(
                $"{secili.AdSoyad} kaydı silinsin mi?",
                "Müşteri Sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
                return;

            try
            {
                bool silindi = _musteriManager.MusteriSil(secili.Id, out string hata);
                if (silindi)
                {
                    lblBilgi.Text = $"Müşteri silindi: {secili.AdSoyad}";
                    lblBilgi.ForeColor = Color.DarkGreen;
                    MusteriAlanlariniTemizle();
                    MusterileriYukle();
                }
                else
                {
                    lblBilgi.Text = string.IsNullOrWhiteSpace(hata) ? "Müşteri silinemedi." : hata;
                    lblBilgi.ForeColor = Color.Firebrick;
                }
            }
            catch (Exception ex)
            {
                lblBilgi.Text = "Silme hatası: " + ex.Message;
                lblBilgi.ForeColor = Color.Firebrick;
            }
        }

        private void MusteriAlanlariniTemizle()
        {
            txtAdSoyad.Clear();
            txtTelefon.Clear();
            txtEhliyetNo.Clear();
            numEhliyetYili.Value = DateTime.Today.Year - 3;
            dtpEhliyetBitis.Value = DateTime.Today.AddYears(5);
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

            var onay = MessageBox.Show(
                $"{plaka} plakalı araç silinsin mi?",
                "Araç Sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
                return;

            try
            {
                bool silindi = _aracManager.AracSil(plaka);
                lblBilgi.Text = silindi
                    ? $"{plaka} silindi."
                    : $"{plaka} silinemedi: araç bulunamadı, şu an kirada veya geçmiş kiralama kaydı var.";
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
                lblBilgi.Text = "Silme hatası: " + ex.Message;
                lblBilgi.ForeColor = Color.Firebrick;
            }
        }
    }
}
