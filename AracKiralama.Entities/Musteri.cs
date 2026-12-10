using System;
using System.Collections.Generic;
using System.Text;

namespace AracKiralama.Entities
{
    
        public class Musteri
        {
            public int Id { get; set; }
            public string AdSoyad { get; set; } = string.Empty;
            public string Telefon { get; set; } = string.Empty;
            public string EhliyetNo { get; set; } = string.Empty;
            public DateTime EhliyetSonTarihi { get; set; }
            public decimal ToplamHasarBorcu { get; private set; }

            public bool EhliyetGecerliMi => EhliyetSonTarihi.Date >= DateTime.Today;
            public bool HasarKaydiVarMi => ToplamHasarBorcu > 0;
            public string BilgiOzeti => $"{AdSoyad} ({EhliyetNo})";

            public Musteri()
            {
                EhliyetSonTarihi = DateTime.Today.AddYears(1);
            }

            public Musteri(int id, string adSoyad, string telefon, string ehliyetNo, DateTime ehliyetSonTarihi)
            {
                Id = id;
                AdSoyad = adSoyad.Trim();
                Telefon = telefon.Trim();
                EhliyetNo = ehliyetNo.Trim().ToUpperInvariant();
                EhliyetSonTarihi = ehliyetSonTarihi;
                ToplamHasarBorcu = 0;
            }

            public void HasarBedeliEkle(decimal tutar)
            {
                if (tutar > 0)
                {
                    ToplamHasarBorcu += tutar;
                }
            }
            public DateTime EhliyetVerilisTarihi { get; set; }

            public bool IkiYillikEhliyetVarMi(DateTime kontrolTarihi)
          {
            return kontrolTarihi.Date >= EhliyetVerilisTarihi.Date.AddYears(2);
          }

    }
}



