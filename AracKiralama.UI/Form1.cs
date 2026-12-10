#nullable disable
using AracKiralama.BLL;
using AracKiralama.BLL.AracKiralama.BLL;
using AracKiralama.Entities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace AracKiralama.UI;

public partial class Form1 : Form
{
    private readonly KiralamaManager _kiralamaManager = new KiralamaManager();
    private readonly List<Arac> _araclar = new List<Arac>();
    private readonly List<string> _gecmisSatirlari = new List<string>();

    public Form1()
    {
        InitializeComponent();
        Load += Form1_Load;
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        _araclar.AddRange(OrnekAraclar.ListeyiGetir());
        cmbArac.DisplayMember = nameof(Arac.Plaka);
        cmbArac.ValueMember = nameof(Arac.Id);
        cmbArac.DataSource = _araclar;
        DurumGuncelle();
    }

    private void SecimDegisti(object sender, EventArgs e)
    {
        DurumGuncelle();
    }

    private void BtnKirala_Click(object sender, EventArgs e)
    {
        var seciliArac = cmbArac.SelectedItem as Arac;
        if (seciliArac == null) return;

        seciliArac.KiradaMi = true;
        lblMesaj.Text = $"{seciliArac.Plaka} kiralandı.";
        _gecmisSatirlari.Add($"{DateTime.Now:HH:mm} - Kirala: {seciliArac.Plaka}");
        GecmisGuncelle();
        DurumGuncelle();
    }

    private void BtnTeslimAl_Click(object sender, EventArgs e)
    {
        var seciliArac = cmbArac.SelectedItem as Arac;
        if (seciliArac == null) return;

        seciliArac.KiradaMi = false;
        lblMesaj.Text = $"{seciliArac.Plaka} teslim alındı.";
        _gecmisSatirlari.Add($"{DateTime.Now:HH:mm} - Teslim al: {seciliArac.Plaka}");
        GecmisGuncelle();
        DurumGuncelle();
    }

    private void BtnKaydet_Click(object sender, EventArgs e)
    {
        if (dlgKaydet.ShowDialog() == DialogResult.OK)
        {
            File.WriteAllLines(dlgKaydet.FileName, _gecmisSatirlari);
            lblMesaj.Text = "İşlem geçmişi kaydedildi.";
        }
    }

    private void DurumGuncelle()
    {
        var seciliArac = cmbArac.SelectedItem as Arac;
        if (seciliArac == null)
        {
            lblDurum.Text = "";
            return;
        }

        string durumMetni = seciliArac.KiradaMi ? "Kirada" : "Müsait";
        lblDurum.Text = $"{seciliArac.Plaka} - {durumMetni}";
    }

    private void GecmisGuncelle()
    {
        if (_gecmisSatirlari.Count == 0)
        {
            lblGecmis.Text = "Bu oturumdaki işlemler";
            return;
        }

        lblGecmis.Text = "Bu oturumdaki işlemler:\n" + string.Join("\n", _gecmisSatirlari.TakeLast(6));
    }
}

