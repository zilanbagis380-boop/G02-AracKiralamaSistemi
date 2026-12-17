using AracKiralama.DAL;
using AracKiralama.Entities;
using System.Collections.Generic;
using System;
using System.Text;
namespace AracKiralama.BLL
{
    public class MusteriManager
    {
        private readonly VeriDeposu _depo = new();

        public List<Musteri> MusterileriGetir()
        {
            return _depo.Musteriler;
        }

        public bool MusteriEkle(Musteri yeniMusteri)
        {
            if (yeniMusteri == null || string.IsNullOrWhiteSpace(yeniMusteri.AdSoyad))
                return false;

            yeniMusteri.Id = _depo.Musteriler.Count + 1;
            _depo.Musteriler.Add(yeniMusteri);
            return true;
        }
    }
}
