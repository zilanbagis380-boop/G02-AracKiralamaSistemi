using System;
using System.Collections.Generic;
using System.Text;

namespace AracKiralama.Entities
{
    
        namespace AracKiralama.Entities
    {
        public class Musteri
        {
            public int Id { get; set; }
            public string AdSoyad { get; set; } = string.Empty;
            public string Telefon { get; set; } = string.Empty;
            public string EhliyetNo { get; set; } = string.Empty;

            public string BilgiOzeti => $"{AdSoyad} ({EhliyetNo})";

            public Musteri()
            {
            }

            public Musteri(int id, string adSoyad, string telefon, string ehliyetNo)
            {
                Id = id;
                AdSoyad = adSoyad.Trim();
                Telefon = telefon.Trim();
                EhliyetNo = ehliyetNo.Trim().ToUpperInvariant();
            }
        }
    }

}

