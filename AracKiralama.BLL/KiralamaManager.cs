using System;
using System.Collections.Generic;
using System.Text;

namespace AracKiralama.BLL
{
    using AracKiralama.Entities;
    using global::AracKiralama.Entities;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    
        public class KiralamaManager
        {
            private readonly List<Kiralama> _kiralamalar = new List<Kiralama>();
            private int _sonrakiKiralamaId = 1;

            public IReadOnlyList<Kiralama> Kiralamalar => _kiralamalar.AsReadOnly();

            public (bool Basarili, string Mesaj, Kiralama? Kayit) Kirala(
                Arac? arac,
                Musteri? musteri,
                DateTime baslangicTarihi,
                int gunSayisi = 1)
            {
                if (arac == null)
                    return (false, "Lütfen bir araç seçin.", null);

                if (musteri == null)
                    return (false, "Geçerli bir müşteri seçin.", null);

                if (!musteri.EhliyetGecerliMi)
                    return (false, "Müşterinin ehliyet süresi dolmuş; kiralama yapılamaz.", null);

                if (arac.KiradaMi)
                    return (false, $"{arac.Plaka} plakalı araç şu an zaten kirada.", null);

                int gecerliGun = gunSayisi > 0 ? gunSayisi : 1;
                string musteriOzeti = $"{musteri.AdSoyad} ({musteri.EhliyetNo})";

                if (!arac.KirayaVer(musteriOzeti))
                    return (false, "Araç kiraya verilemedi.", null);

                var yeniKiralama = new Kiralama(
                    _sonrakiKiralamaId++,
                    arac.Id,
                    musteri.Id,
                    baslangicTarihi,
                    arac.GunlukUcret,
                    gecerliGun);

                _kiralamalar.Add(yeniKiralama);
                return (true, $"{arac.Plaka} plakalı araç {musteri.AdSoyad} adına kiralandı.", yeniKiralama);
            }

            public (bool Basarili, string Mesaj, Kiralama? Kayit) TeslimAl(
                Arac? arac,
                List<Musteri> musteriler,
                DateTime bitisTarihi)
            {
                if (arac == null)
                    return (false, "Lütfen teslim alınacak aracı seçin.", null);

                if (!arac.KiradaMi)
                    return (false, $"{arac.Plaka} plakalı araç zaten müsait (kirada değil).", null);

                var aktifKiralama = _kiralamalar.LastOrDefault(k => k.AracId == arac.Id && k.AktifMi);
                var ilgiliMusteri = aktifKiralama != null
                    ? musteriler.FirstOrDefault(m => m.Id == aktifKiralama.MusteriId)
                    : null;

                if (!arac.TeslimAl())
                    return (false, "Araç teslim alınamadı.", null);

                if (aktifKiralama != null)
                {
                    aktifKiralama.KiralamayiTamamla(bitisTarihi, ilgiliMusteri);

                    string hasarBilgisi = aktifKiralama.HasarBedeli > 0
                        ? $"Hasar tespit edildi ({aktifKiralama.HasarSeviyesi}): {aktifKiralama.HasarBedeli:0.##} TL bedel işlendi."
                        : "Hasar tespit edilmedi (0 TL).";

                    return (true, $"{arac.Plaka} teslim alındı. {hasarBilgisi}", aktifKiralama);
                }

                return (true, $"{arac.Plaka} teslim alındı.", null);
            }
        }
    }


