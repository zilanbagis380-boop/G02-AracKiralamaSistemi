using System;
using System.Collections.Generic;
using System.Text;

namespace AracKiralama.Entities
{
    using System;

    namespace AracKiralama.Entities
    {
        public class Kiralama
        {
            public int Id { get; set; }
            public int AracId { get; set; }
            public int MusteriId { get; set; }
            public DateTime BaslangicTarihi { get; set; }
            public DateTime? BitisTarihi { get; set; }
            public decimal GunlukUcret { get; set; }
            public decimal ToplamTutar { get; private set; }
            public bool AktifMi { get; private set; }

            public Kiralama()
            {
                BaslangicTarihi = DateTime.Now;
                AktifMi = true;
            }

            public Kiralama(int id, int aracId, int musteriId, DateTime baslangicTarihi, decimal gunlukUcret, int gunSayisi = 1)
            {
                Id = id;
                AracId = aracId;
                MusteriId = musteriId;
                BaslangicTarihi = baslangicTarihi;
                GunlukUcret = gunlukUcret > 0 ? gunlukUcret : 0;

                int gecerliGun = gunSayisi > 0 ? gunSayisi : 1;
                ToplamTutar = GunlukUcret * gecerliGun;
                AktifMi = true;
            }

            public bool KiralamayiTamamla(DateTime bitisTarihi)
            {
                if (!AktifMi)
                    return false;

                BitisTarihi = bitisTarihi < BaslangicTarihi ? BaslangicTarihi : bitisTarihi;

                int gunSayisi = (BitisTarihi.Value.Date - BaslangicTarihi.Date).Days;
                if (gunSayisi < 1)
                    gunSayisi = 1;

                ToplamTutar = GunlukUcret * gunSayisi;
                AktifMi = false;
                return true;
            }
        }
    }

}
