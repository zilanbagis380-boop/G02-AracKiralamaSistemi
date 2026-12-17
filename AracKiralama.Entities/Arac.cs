using System;
using System.Collections.Generic;
using System.Text;

namespace AracKiralama.Entities
{
 
        public class Arac
        {
            public int Id { get; set; }
            public string Plaka { get; set; } = string.Empty;
            public string Marka { get; set; } = string.Empty;
            public string Model { get; set; } = string.Empty;
            public decimal GunlukUcret { get; set; }

            // Dışarıdan doğrudan bozulmasın diye yalnızca sınıf içi metotlarla değişir
            public bool KiradaMi { get; set; }
            public string? AktifMusteriBilgi { get; private set; }

            // Durumu tek merkezden okuyan salt okunur özellik (UML {readOnly} karşılığı)
            public bool MusaitMi => !KiradaMi;

        public decimal SonHasarBedeli { get; set; }

        public string OzetBilgi => $"{Plaka} - {Marka} {Model} ({GunlukUcret:0.##} TL/gün) ";


        public Arac()
            {
            }

            public Arac(int id, string plaka, string marka, string model, decimal gunlukUcret)
            {
                Id = id;
                Plaka = plaka.Trim().ToUpperInvariant();
                Marka = marka.Trim();
                Model = model.Trim();
                GunlukUcret = gunlukUcret > 0 ? gunlukUcret : 0;
                KiradaMi = false;
                AktifMusteriBilgi = null;
            }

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
    }



