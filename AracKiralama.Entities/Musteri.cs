using System;

namespace AracKiralama.Entities
{
    public class Musteri
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; }
        public string Telefon { get; set; }
        public string EhliyetNo { get; set; }
        public DateTime EhliyetSonTarihi { get; set; }

        // Veritabanında yalnızca yıl tutulur (EhliyetYili); gün olarak o yılın 1 Ocak'ı kullanılır.
        public DateTime EhliyetVerilisTarihi { get; set; } = DateTime.Today;

        // Dışarıdan değiştirilemez; yalnızca HasarBedeliEkle ile artar.
        public decimal ToplamHasarBorcu { get; private set; }

        public bool EhliyetGecerliMi => EhliyetSonTarihi.Date >= DateTime.Today;

        public string BilgiOzeti => $"{AdSoyad} - Ehliyet: {EhliyetNo}";

        public Musteri(int id, string adSoyad, string telefon, string ehliyetNo, DateTime ehliyetSonTarihi)
        {
            Id = id;
            AdSoyad = adSoyad.Trim();
            Telefon = telefon.Trim();
            EhliyetNo = ehliyetNo.Trim().ToUpperInvariant();
            EhliyetSonTarihi = ehliyetSonTarihi.Date;
        }

        public bool IkiYillikEhliyetVarMi(DateTime tarih)
        {
            return EhliyetVerilisTarihi.Date.AddYears(2) <= tarih.Date;
        }

        public void HasarBedeliEkle(decimal tutar)
        {
            if (tutar > 0)
                ToplamHasarBorcu += tutar;
        }
    }
}
