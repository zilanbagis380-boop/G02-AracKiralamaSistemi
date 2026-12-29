using System.Collections.Generic;
using AracKiralama.DAL;
using AracKiralama.Entities;

namespace AracKiralama.BLL
{
    public class AracManager
    {
        private readonly AracRepository _depo = new();

        public List<Arac> AraclariGetir()
        {
            return _depo.Listele();
        }

        public bool AracEkle(string plaka, string marka, string model, decimal gunlukUcret)
        {
            if (string.IsNullOrWhiteSpace(plaka) ||
                string.IsNullOrWhiteSpace(marka) ||
                string.IsNullOrWhiteSpace(model) ||
                gunlukUcret <= 0)
                return false;

            return _depo.Ekle(plaka, marka, model, gunlukUcret);
        }

        public bool AracGuncelle(string plaka, string marka, string model, decimal gunlukUcret)
        {
            if (string.IsNullOrWhiteSpace(plaka) ||
                string.IsNullOrWhiteSpace(marka) ||
                string.IsNullOrWhiteSpace(model) ||
                gunlukUcret <= 0)
                return false;

            return _depo.Guncelle(plaka, marka, model, gunlukUcret);
        }

        public bool AracSil(string plaka)
        {
            if (string.IsNullOrWhiteSpace(plaka))
                return false;

            return _depo.Sil(plaka);
        }
    }
}
