using System;

namespace AracKiralama.Entities
{
    public abstract class Arac
    {
        public int Id { get; set; }
        public string Plaka { get; set; } = string.Empty;
        public string Marka { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public decimal GunlukUcret { get; set; }

        public bool KiradaMi { get; set; }
        public string? AktifMusteriBilgi { get; private set; }
        public bool MusaitMi => !KiradaMi;
        public decimal SonHasarBedeli { get; set; }

        public abstract string SinifEtiketi { get; }
        public string OzetBilgi => $"{Plaka} - {Marka} {Model} [{SinifEtiketi}] ({GunlukUcret:0.##} TL/gün)";

        protected Arac(int id, string plaka, string marka, string model, decimal gunlukUcret)
        {
            Id = id;
            Plaka = plaka.Trim().ToUpperInvariant();
            Marka = marka.Trim();
            Model = model.Trim();
            GunlukUcret = gunlukUcret > 0 ? gunlukUcret : 0;
            KiradaMi = false;
            AktifMusteriBilgi = null;
        }

        public abstract string KategoriAciklama();

        public bool KirayaVer(string musteriBilgi)
        {
            if (KiradaMi || string.IsNullOrWhiteSpace(musteriBilgi))
                return false;

            KiradaMi = true;
            AktifMusteriBilgi = musteriBilgi.Trim();
            return true;
        }

        public bool TeslimAl()
        {
            if (!KiradaMi)
                return false;

            KiradaMi = false;
            AktifMusteriBilgi = null;
            return true;
        }
    }

    public class EkonomiArac : Arac
    {
        public EkonomiArac(int id, string plaka, string marka, string model, decimal gunlukUcret)
            : base(id, plaka, marka, model, gunlukUcret) { }

        public override string SinifEtiketi => "Ekonomi";

        public override string KategoriAciklama()
        {
            return "Ekonomi sınıfı araç.";
        }
    }

    public class LuksArac : Arac
    {
        public LuksArac(int id, string plaka, string marka, string model, decimal gunlukUcret)
            : base(id, plaka, marka, model, gunlukUcret) { }

        public override string SinifEtiketi => "Lüks";

        public override string KategoriAciklama()
        {
            return "Lüks sınıfı araç.";
        }
    }
}


