using System;
using System.Collections.Generic;
using System.Text;

namespace AracKiralama.Entities
{
  
        public class Kiralama
        {
            private static readonly Random _rastgele = new Random();

            public int Id { get; set; }
            public int AracId { get; set; }
            public int MusteriId { get; set; }
            public DateTime BaslangicTarihi { get; set; }
            public DateTime? BitisTarihi { get; set; }
            public decimal GunlukUcret { get; set; }
            public decimal ToplamTutar { get; private set; }
            public HasarSeviyesi HasarSeviyesi { get; private set; }
            public decimal HasarBedeli { get; private set; }
            public bool AktifMi { get; private set; }

            public Kiralama()
            {
                BaslangicTarihi = DateTime.Now;
                HasarSeviyesi = HasarSeviyesi.Yok;
                HasarBedeli = 0;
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
                HasarSeviyesi = HasarSeviyesi.Yok;
                HasarBedeli = 0;
                AktifMi = true;
            }

            public bool KiralamayiTamamla(DateTime bitisTarihi, Musteri? musteri = null)
            {
                if (!AktifMi)
                    return false;

                BitisTarihi = bitisTarihi < BaslangicTarihi ? BaslangicTarihi : bitisTarihi;

                int gunSayisi = (BitisTarihi.Value.Date - BaslangicTarihi.Date).Days;
                if (gunSayisi < 1)
                    gunSayisi = 1;

                ToplamTutar = GunlukUcret * gunSayisi;

                // Teslim aninda 0..3 arasi rastgele hasar seviyesi secilir
                HasarSeviyesi = (HasarSeviyesi)_rastgele.Next(0, 4);

                HasarBedeli = HasarSeviyesi switch
                {
                    HasarSeviyesi.Yok => 0m,
                    HasarSeviyesi.Kucuk => GunlukUcret * 1m,
                    HasarSeviyesi.Orta => GunlukUcret * 3m,
                    HasarSeviyesi.Buyuk => GunlukUcret * 5m,
                    _ => 0m
                };

                if (musteri != null && HasarBedeli > 0)
                {
                    musteri.HasarBedeliEkle(HasarBedeli);
                }

                AktifMi = false;
                return true;
            }
        }
    }



