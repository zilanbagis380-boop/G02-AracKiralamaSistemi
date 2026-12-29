using System;
using System.Collections.Generic;
using AracKiralama.DAL;
using AracKiralama.Entities;

namespace AracKiralama.BLL
{
    public class MusteriManager
    {
        private readonly MusteriRepository _depo = new();

        public List<Musteri> MusterileriGetir()
        {
            return _depo.Listele();
        }

        public bool MusteriEkle(string adSoyad, string telefon, string ehliyetNo, DateTime ehliyetSonTarihi, int ehliyetYili)
        {
            if (string.IsNullOrWhiteSpace(adSoyad) || string.IsNullOrWhiteSpace(ehliyetNo))
                return false;

            return _depo.Ekle(adSoyad, telefon, ehliyetNo, ehliyetSonTarihi, ehliyetYili);
        }

        public bool MusteriSil(string ehliyetNo)
        {
            if (string.IsNullOrWhiteSpace(ehliyetNo))
                return false;

            return _depo.Sil(ehliyetNo);
        }
    }
}

