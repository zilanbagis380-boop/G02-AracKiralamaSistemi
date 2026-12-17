using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace AracKiralama.UI;

public partial class Form1 : Form
{
    private System.ComponentModel.IContainer components = null;
    private Label lblArac;
    private ComboBox cmbArac;
    private Label lblMusteri;
    private ComboBox cmbMusteri;
    private Label lblDurum;
    private Button btnKirala;
    private Button btnTeslimAl;
    private Button btnKaydet;
    private SaveFileDialog dlgKaydet;
    private Label lblMesaj;
    private Label lblGecmis;
    private DataGridView dgvGecmis;
    private Button btnYonetim;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        dlgKaydet = new SaveFileDialog();
        lblArac = new Label();
        cmbArac = new ComboBox();
        lblMusteri = new Label();
        cmbMusteri = new ComboBox();
        lblDurum = new Label();
        btnKirala = new Button();
        btnTeslimAl = new Button();
        btnKaydet = new Button();
        lblMesaj = new Label();
        lblGecmis = new Label();
        dgvGecmis = new DataGridView();
        btnYonetim = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvGecmis).BeginInit();
        SuspendLayout();
        // 
        // dlgKaydet
        // 
        dlgKaydet.DefaultExt = "txt";
        dlgKaydet.FileName = "kiralama-gecmisi.txt";
        dlgKaydet.Filter = "Metin dosyası (*.txt)|*.txt";
        dlgKaydet.Title = "İşlem geçmişini kaydet";
        // 
        // lblArac
        // 
        lblArac.Location = new Point(27, 31);
        lblArac.Name = "lblArac";
        lblArac.Size = new Size(146, 32);
        lblArac.TabIndex = 0;
        lblArac.Text = "Araç";
        lblArac.Click += lblArac_Click;
        // 
        // cmbArac
        // 
        cmbArac.AccessibleName = "Araç seçimi";
        cmbArac.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbArac.Location = new Point(183, 27);
        cmbArac.Margin = new Padding(3, 4, 3, 4);
        cmbArac.Name = "cmbArac";
        cmbArac.Size = new Size(427, 28);
        cmbArac.TabIndex = 1;
        cmbArac.SelectedIndexChanged += SecimDegisti;
        // 
        // lblMusteri
        // 
        lblMusteri.Location = new Point(27, 93);
        lblMusteri.Name = "lblMusteri";
        lblMusteri.Size = new Size(151, 32);
        lblMusteri.TabIndex = 2;
        lblMusteri.Text = "Müşteri";
        // 
        // cmbMusteri
        // 
        cmbMusteri.AccessibleName = "Müşteri seçimi";
        cmbMusteri.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMusteri.Location = new Point(183, 88);
        cmbMusteri.Margin = new Padding(3, 4, 3, 4);
        cmbMusteri.Name = "cmbMusteri";
        cmbMusteri.Size = new Size(427, 28);
        cmbMusteri.TabIndex = 3;
        // 
        // lblDurum
        // 
        lblDurum.Location = new Point(27, 159);
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(395, 53);
        lblDurum.TabIndex = 4;
        // 
        // btnKirala
        // 
        btnKirala.Location = new Point(27, 229);
        btnKirala.Margin = new Padding(3, 4, 3, 4);
        btnKirala.Name = "btnKirala";
        btnKirala.Size = new Size(189, 51);
        btnKirala.TabIndex = 5;
        btnKirala.Text = "Kirala";
        btnKirala.UseVisualStyleBackColor = true;
        btnKirala.Click += BtnKirala_Click;
        // 
        // btnTeslimAl
        // 
        btnTeslimAl.Location = new Point(233, 229);
        btnTeslimAl.Margin = new Padding(3, 4, 3, 4);
        btnTeslimAl.Name = "btnTeslimAl";
        btnTeslimAl.Size = new Size(189, 51);
        btnTeslimAl.TabIndex = 6;
        btnTeslimAl.Text = "Teslim al";
        btnTeslimAl.UseVisualStyleBackColor = true;
        btnTeslimAl.Click += BtnTeslimAl_Click;
        // 
        // btnKaydet
        // 
        btnKaydet.Location = new Point(439, 229);
        btnKaydet.Margin = new Padding(3, 4, 3, 4);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(171, 51);
        btnKaydet.TabIndex = 7;
        btnKaydet.Text = "Geçmişi kaydet";
        btnKaydet.UseVisualStyleBackColor = true;
        btnKaydet.Click += BtnKaydet_Click;
        // 
        // lblMesaj
        // 
        lblMesaj.Location = new Point(27, 300);
        lblMesaj.Name = "lblMesaj";
        lblMesaj.Size = new Size(594, 45);
        lblMesaj.TabIndex = 8;
        lblMesaj.Text = "Bir araç seçerek başlayın.";
        // 
        // lblGecmis
        // 
        lblGecmis.Location = new Point(27, 364);
        lblGecmis.Name = "lblGecmis";
        lblGecmis.Size = new Size(594, 30);
        lblGecmis.TabIndex = 9;
        lblGecmis.Text = "Bu oturumdaki işlemler";
        // 
        // dgvGecmis
        // 
        dgvGecmis.AllowUserToAddRows = false;
        dgvGecmis.AllowUserToDeleteRows = false;
        dgvGecmis.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvGecmis.Location = new Point(27, 404);
        dgvGecmis.Name = "dgvGecmis";
        dgvGecmis.ReadOnly = true;
        dgvGecmis.RowHeadersWidth = 51;
        dgvGecmis.Size = new Size(583, 188);
        dgvGecmis.TabIndex = 10;
        // 
        // btnYonetim
        // 
        btnYonetim.Location = new Point(439, 170);
        btnYonetim.Name = "btnYonetim";
        btnYonetim.Size = new Size(171, 35);
        btnYonetim.TabIndex = 11;
        btnYonetim.Text = "Araç / Müşteri Ekle";
        btnYonetim.UseVisualStyleBackColor = true;
        btnYonetim.Click += BtnYonetim_Click;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(646, 604);
        Controls.Add(btnYonetim);
        Controls.Add(dgvGecmis);
        Controls.Add(lblArac);
        Controls.Add(cmbArac);
        Controls.Add(lblMusteri);
        Controls.Add(cmbMusteri);
        Controls.Add(lblDurum);
        Controls.Add(btnKirala);
        Controls.Add(btnTeslimAl);
        Controls.Add(btnKaydet);
        Controls.Add(lblMesaj);
        Controls.Add(lblGecmis);
        Margin = new Padding(3, 4, 3, 4);
        MinimumSize = new Size(661, 640);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Araç kiralama masası";
        Load += Form1_Load;
        ((System.ComponentModel.ISupportInitialize)dgvGecmis).EndInit();
        ResumeLayout(false);
    
    }
    

}
