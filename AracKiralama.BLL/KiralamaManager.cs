using System;
using System.Collections.Generic;
using System.Linq;
using AracKiralama.DAL;
using AracKiralama.Entities;

namespace AracKiralama.BLL
{
    public class KiralamaManager
    {
        private readonly KiralamaRepository _kiralamaRepo = new();
        private readonly AracRepository _aracRepo = new();
        private readonly MusteriRepository _musteriRepo = new();
        private List<Kiralama> _kiralamalar = new();

        public KiralamaManager()
        {
            KiralamalariYenile();
        }

        public void KiralamalariYenile()
        {
            _kiralamalar = _kiralamaRepo.Listele();
        }

        public IReadOnlyList<Kiralama> Kiralamalar => _kiralamalar.AsReadOnly();

        public KiralamaSonucu Kirala(
            Arac? arac,
            Musteri? musteri,
            DateTime baslangicTarihi,
            int gunSayisi = 1)
        {
            if (arac == null)
                return new KiralamaSonucu(false, "Lütfen bir araç seçin.");

            if (musteri == null)
                return new KiralamaSonucu(false, "Geçerli bir müşteri seçin.");

            if (arac.KiradaMi)
                return new KiralamaSonucu(false, $"{arac.Plaka} plakalı araç şu an zaten kirada.");

            if (!musteri.EhliyetGecerliMi)
                return new KiralamaSonucu(false, "Müşterinin ehliyet süresi dolmuş; kiralama yapılamaz.");

            if (!musteri.IkiYillikEhliyetVarMi(baslangicTarihi))
                return new KiralamaSonucu(false, "Kiralama için en az 2 yıllık ehliyet gerekir.");

            int gecerliGun = gunSayisi > 0 ? gunSayisi : 1;
            DateTime bitisTarihi = baslangicTarihi.AddDays(gecerliGun);
            decimal tahminiToplam = gecerliGun * arac.GunlukUcret;

            int yeniId = _kiralamaRepo.Ekle(arac.Id, musteri.Id, baslangicTarihi, bitisTarihi, arac.GunlukUcret, tahminiToplam);
            _aracRepo.MusaitlikGuncelle(arac.Id, false);

            arac.KirayaVer($"{musteri.AdSoyad} ({musteri.EhliyetNo})");
            var yeniKiralama = new Kiralama(yeniId, arac.Id, musteri.Id, baslangicTarihi, arac.GunlukUcret, gecerliGun);
            yeniKiralama.BitisTarihi = bitisTarihi;
            _kiralamalar.Add(yeniKiralama);

            return new KiralamaSonucu(true, $"{arac.Plaka} plakalı araç {musteri.AdSoyad} adına {gecerliGun} günlüğüne kiralandı.", yeniKiralama);
        }

        public KiralamaSonucu TeslimAl(
            Arac? arac,
            List<Musteri> musteriler,
            DateTime bitisTarihi,
            HasarSeviyesi hasarSeviyesi)
        {
            if (arac == null)
                return new KiralamaSonucu(false, "Lütfen teslim alınacak aracı seçin.");

            if (!arac.KiradaMi)
                return new KiralamaSonucu(false, $"{arac.Plaka} plakalı araç zaten müsait.");

            var aktifKiralama = _kiralamalar.LastOrDefault(k => k.AracId == arac.Id && k.AktifMi);
            if (aktifKiralama == null)
                return new KiralamaSonucu(false, "Bu araç için aktif kiralama kaydı bulunamadı.");

            var ilgiliMusteri = musteriler.FirstOrDefault(m => m.Id == aktifKiralama.MusteriId);

            DateTime hesapBitis = aktifKiralama.BitisTarihi.HasValue && aktifKiralama.BitisTarihi.Value > bitisTarihi
                ? aktifKiralama.BitisTarihi.Value
                : bitisTarihi;

            aktifKiralama.KiralamayiTamamla(hesapBitis, hasarSeviyesi, ilgiliMusteri);
            arac.TeslimAl();

            _kiralamaRepo.TeslimAlGuncelle(
                aktifKiralama.Id,
                aktifKiralama.BitisTarihi!.Value,
                aktifKiralama.ToplamTutar,
                aktifKiralama.HasarSeviyesi,
                aktifKiralama.HasarBedeli);

            _aracRepo.MusaitlikGuncelle(arac.Id, true);

            if (ilgiliMusteri != null && aktifKiralama.HasarBedeli > 0)
            {
                _musteriRepo.HasarBorcuGuncelle(ilgiliMusteri.Id, ilgiliMusteri.ToplamHasarBorcu);
            }

            int gunSayisi = (aktifKiralama.BitisTarihi.Value.Date - aktifKiralama.BaslangicTarihi.Date).Days;
            if (gunSayisi < 1) gunSayisi = 1;

            decimal kiraBedeli = gunSayisi * aktifKiralama.GunlukUcret;
            string teslimEden = ilgiliMusteri != null ? ilgiliMusteri.AdSoyad : "Bilinmeyen";
            string mesaj = $"{arac.Plaka} ({teslimEden}) teslim alındı. {gunSayisi} gün Kira: {kiraBedeli:0.##} TL | Hasar ({hasarSeviyesi}): {aktifKiralama.HasarBedeli:0.##} TL | Toplam: {aktifKiralama.ToplamTutar:0.##} TL.";

            return new KiralamaSonucu(true, mesaj, aktifKiralama);
        }
    }
}
