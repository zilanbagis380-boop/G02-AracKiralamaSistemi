using System;
using System.Collections.Generic;
using System.Text;

namespace AracKiralama.BLL
{

    using global::AracKiralama.Entities;
    using System;
    using System.Linq;

    namespace AracKiralama.BLL
    {
        public class KiralamaManager
        {
            public (bool Basarili, string Mesaj) Kirala(
                Arac? arac,
                Musteri? musteri,
                DateTime baslangicTarihi,
                int gunSayisi = 1)
            {
                if (arac == null)
                    return (false, "Lütfen bir araç seçin.");

                if (musteri == null)
                    return (false, "Geçerli bir müşteri seçin.");

                if (!musteri.EhliyetGecerliMi)
                    return (false, "Müşterinin ehliyet süresi dolmuş; kiralama yapılamaz.");

                if (!musteri.IkiYillikEhliyetVarMi(baslangicTarihi))
                    return (false, "Kiralama yapılamadı: Ehliyet veriliş tarihinden itibaren en az 2 yıl geçmiş olmalıdır.");

                if (arac.KiradaMi)
                    return (false, $"{arac.Plaka} plakalı araç şu an zaten kirada.");

                int gecerliGun = gunSayisi > 0 ? gunSayisi : 1;
                decimal toplamTutar = arac.GunlukUcret * gecerliGun;
                string musteriOzeti = $"{musteri.AdSoyad} ({musteri.EhliyetNo})";

                if (!arac.KirayaVer(musteriOzeti))
                    return (false, "Araç kiraya verilemedi.");

                return (true, $"{arac.Plaka} plakalı araç {musteri.AdSoyad} adına {gecerliGun} günlüğüne kiralandı. Tutar: {toplamTutar:0.##} TL");
            }

            public (bool Basarili, string Mesaj) TeslimAl(Arac? arac)
            {
                if (arac == null)
                    return (false, "Lütfen teslim alınacak aracı seçin.");

                if (!arac.KiradaMi)
                    return (false, $"{arac.Plaka} plakalı araç zaten müsait (kirada değil).");

                if (!arac.TeslimAl())
                    return (false, "Araç teslim alınamadı.");

                return (true, $"{arac.Plaka} plakalı araç teslim alındı ve tekrar müsait duruma geçti.");
            }
        }
    }
}
