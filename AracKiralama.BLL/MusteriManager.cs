using System;
using System.Collections.Generic;
using AracKiralama.DAL;
using AracKiralama.Entities;

namespace AracKiralama.BLL
{
    public class MusteriManager
    {
        private readonly MusteriRepository _repo;

        public MusteriManager() : this(new MusteriRepository())
        {
        }

        public MusteriManager(MusteriRepository repo)
        {
            _repo = repo;
        }

        public List<Musteri> MusterileriListele()
        {
            return _repo.Listele();
        }

        public bool MusteriEkle(
            string adSoyad,
            string telefon,
            string ehliyetNo,
            DateTime ehliyetSonTarihi,
            int ehliyetYili,
            out string hata)
        {
            hata = string.Empty;
            adSoyad = (adSoyad ?? string.Empty).Trim();
            telefon = string.IsNullOrWhiteSpace(telefon) ? "-" : telefon.Trim();
            ehliyetNo = (ehliyetNo ?? string.Empty).Trim().ToUpperInvariant();

            if (string.IsNullOrWhiteSpace(adSoyad) || string.IsNullOrWhiteSpace(ehliyetNo))
            {
                hata = "Ad soyad ve ehliyet numarası zorunludur.";
                return false;
            }

            var musteri = new Musteri(0, adSoyad, telefon, ehliyetNo, ehliyetSonTarihi.Date)
            {
                EhliyetVerilisTarihi = new DateTime(Math.Clamp(ehliyetYili, 1970, DateTime.Today.Year), 1, 1)
            };

            return _repo.Ekle(musteri) || SetHata("Bu ehliyet numarası zaten kayıtlı.", out hata);
        }

        public bool MusteriGuncelle(
            int id,
            string adSoyad,
            string telefon,
            string ehliyetNo,
            DateTime ehliyetSonTarihi,
            int ehliyetYili,
            out string hata)
        {
            hata = string.Empty;
            adSoyad = (adSoyad ?? string.Empty).Trim();
            telefon = string.IsNullOrWhiteSpace(telefon) ? "-" : telefon.Trim();
            ehliyetNo = (ehliyetNo ?? string.Empty).Trim().ToUpperInvariant();

            if (id <= 0)
            {
                hata = "Geçerli bir müşteri seçin.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(adSoyad) || string.IsNullOrWhiteSpace(ehliyetNo))
            {
                hata = "Ad soyad ve ehliyet numarası zorunludur.";
                return false;
            }

            var musteri = new Musteri(id, adSoyad, telefon, ehliyetNo, ehliyetSonTarihi.Date)
            {
                EhliyetVerilisTarihi = new DateTime(Math.Clamp(ehliyetYili, 1970, DateTime.Today.Year), 1, 1)
            };

            return _repo.Guncelle(musteri) || SetHata("Müşteri güncellenemedi.", out hata);
        }

        public bool MusteriSil(int id, out string hata)
        {
            hata = string.Empty;
            if (id <= 0)
            {
                hata = "Geçerli bir müşteri seçin.";
                return false;
            }

            return _repo.Sil(id) || SetHata("Müşteri silinemedi (kiralama kaydı olabilir).", out hata);
        }

        public bool HasarBorcuGuncelle(int musteriId, decimal yeniToplamBorc)
        {
            if (musteriId <= 0)
                return false;

            return _repo.HasarBorcuGuncelle(musteriId, yeniToplamBorc);
        }

        private static bool SetHata(string mesaj, out string hata)
        {
            hata = mesaj;
            return false;
        }
    }
}
