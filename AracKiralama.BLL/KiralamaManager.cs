using System;
using System.Collections.Generic;
using System.Linq;
using AracKiralama.DAL;
using AracKiralama.Entities;

namespace AracKiralama.BLL
{
    public class KiralamaManager
    {
        private readonly List<Kiralama> _kiralamalar = new List<Kiralama>();
        private readonly KiralamaRepository _kiralamaRepository = new KiralamaRepository();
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

            if (arac.KiradaMi)
                return (false, $"{arac.Plaka} plakalı araç şu an zaten kirada.", null);

            if (!musteri.EhliyetGecerliMi)
                return (false, $"Müşterinin ehliyet süresi dolmuş; kiralama yapılamaz.", null);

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

            // Veritabanına kaydetmeyi dene (sunucu kapalıysa program çökmez)
            try
            {
                DateTime bitisTarihi = baslangicTarihi.AddDays(gecerliGun);
                decimal tahminiToplam = gecerliGun * arac.GunlukUcret;
                _kiralamaRepository.Ekle(arac.Id, musteri.Id, baslangicTarihi, bitisTarihi, tahminiToplam);
            }
            catch (Exception ex)
            {
                return (true, $"{arac.Plaka} plakalı araç {musteri.AdSoyad} adına bellekte kiralandı. (Veritabanına yazılamadı: {ex.Message})", yeniKiralama);
            }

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

                int gunSayisi = (int)Math.Ceiling((bitisTarihi - aktifKiralama.BaslangicTarihi).TotalDays);
                if (gunSayisi < 1) gunSayisi = 1;

                decimal kiraBedeli = gunSayisi * arac.GunlukUcret;
                decimal toplamTutar = kiraBedeli + aktifKiralama.HasarBedeli;

                string hasarBilgisi = aktifKiralama.HasarBedeli > 0
                    ? $"Hasar ({aktifKiralama.HasarSeviyesi}): {aktifKiralama.HasarBedeli:0.##} TL"
                    : "Hasar: Yok (0 TL)";

                string teslimEden = ilgiliMusteri != null ? ilgiliMusteri.AdSoyad : "Bilinmeyen";
                string mesaj = $"{arac.Plaka} ({teslimEden}) teslim alındı. {gunSayisi} gün x {arac.GunlukUcret:0.##} TL = Kira: {kiraBedeli:0.##} TL | {hasarBilgisi} | Toplam: {toplamTutar:0.##} TL.";

                return (true, mesaj, aktifKiralama);
            }

            return (true, $"{arac.Plaka} teslim alındı.", null);
        }
    }
}
