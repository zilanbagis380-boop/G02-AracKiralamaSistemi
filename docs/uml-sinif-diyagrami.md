# UML Diyagramları — G02 Araç Kiralama Sistemi

## 1. Sınıf Diyagramı (Güncel Katmanlı Mimari)

```mermaid
classDiagram
    direction TB

    namespace AracKiralama.Entities {
        class HasarSeviyesi {
            <<enumeration>>
            Yok = 0
            Kucuk = 1
            Orta = 2
            Buyuk = 3
        }

        class Arac {
            <<abstract>>
            +int Id
            +string Plaka
            +string Marka
            +string Model
            +decimal GunlukUcret
            +bool KiradaMi
            +string? AktifMusteriBilgi
            +bool MusaitMi
            +decimal SonHasarBedeli
            +string SinifEtiketi*
            +string OzetBilgi
            +KategoriAciklama()* string
            +KirayaVer(string) bool
            +TeslimAl() bool
        }

        class EkonomiArac {
            +string SinifEtiketi
            +KategoriAciklama() string
        }

        class LuksArac {
            +string SinifEtiketi
            +KategoriAciklama() string
        }

        class Musteri {
            +int Id
            +string AdSoyad
            +string Telefon
            +string EhliyetNo
            +DateTime EhliyetSonTarihi
            +DateTime EhliyetVerilisTarihi
            +decimal ToplamHasarBorcu
            +bool EhliyetGecerliMi
            +string BilgiOzeti
            +IkiYillikEhliyetVarMi(DateTime) bool
            +HasarBedeliEkle(decimal) void
        }

        class Kiralama {
            +int Id
            +int AracId
            +int MusteriId
            +DateTime BaslangicTarihi
            +DateTime? BitisTarihi
            +decimal GunlukUcret
            +decimal ToplamTutar
            +HasarSeviyesi HasarSeviyesi
            +decimal HasarBedeli
            +bool AktifMi
            +VeritabanindanOlustur(...)$ Kiralama
            +KiralamayiTamamla(DateTime, HasarSeviyesi, Musteri?) bool
        }

        class KiralamaSonucu {
            <<sealed>>
            +bool Basarili
            +string Mesaj
            +Kiralama? Kayit
        }
    }

    namespace AracKiralama.DAL {
        class VeritabaniBaglantisi {
            <<static>>
            +BaglantiAl()$ MySqlConnection
            +BaglantiyiSina()$ bool
        }

        class AracRepository {
            +Listele() List~Arac~
            +Ekle(string, string, string, decimal) bool
            +MusaitlikGuncelle(int, bool) bool
            +Guncelle(string, string, string, decimal) bool
            +Sil(string) bool
        }

        class MusteriRepository {
            +Listele() List~Musteri~
            +MusterileriListele() List~Musteri~
            +MusteriEkle(Musteri, out string) bool
            +MusteriGuncelle(Musteri, out string) bool
            +MusteriSil(int, out string) bool
            +HasarBorcuGuncelle(int, decimal) bool
        }

        class KiralamaRepository {
            +Listele() List~Kiralama~
            +Ekle(int, int, DateTime, DateTime, decimal, decimal) int
            +TeslimAlGuncelle(...) bool
        }
    }

    namespace AracKiralama.BLL {
        class AracManager {
            -AracRepository _depo
            +AraclariGetir() List~Arac~
            +AracEkle(string, string, string, decimal) bool
            +AracGuncelle(string, string, string, decimal) bool
            +AracSil(string) bool
        }

        class MusteriManager {
            -MusteriRepository _repo
            +MusterileriListele() List~Musteri~
            +MusteriEkle(...) bool
            +MusteriGuncelle(...) bool
            +MusteriSil(int, out string) bool
            +HasarBorcuGuncelle(int, decimal) bool
        }

        class KiralamaManager {
            -KiralamaRepository _kiralamaRepo
            -List~Kiralama~ _kiralamalar
            +KiralamalariYenile() void
            +Kirala(Arac?, Musteri?, DateTime, int) KiralamaSonucu
            +TeslimAl(Arac?, List~Musteri~, DateTime, HasarSeviyesi) KiralamaSonucu
        }
    }

    namespace AracKiralama.UI {
        class Form1 {
            -AracManager _aracManager
            -MusteriManager _musteriManager
            -KiralamaManager _kiralamaManager
            -List~Arac~ _araclar
            -List~Musteri~ _musteriler
            -List~string~ _islemGecmisi
        }

        class YonetimForm {
            -MusteriManager _musteriManager
            -AracManager _aracManager
            -List~Musteri~ _musteriler
        }
    }

    Arac <|-- EkonomiArac
    Arac <|-- LuksArac
    Kiralama --> HasarSeviyesi
    KiralamaSonucu o-- Kiralama
    AracRepository ..> VeritabaniBaglantisi
    MusteriRepository ..> VeritabaniBaglantisi
    KiralamaRepository ..> VeritabaniBaglantisi
    AracManager --> AracRepository
    MusteriManager --> MusteriRepository
    KiralamaManager --> KiralamaRepository
    Form1 --> AracManager
    Form1 --> MusteriManager
    Form1 --> KiralamaManager
    Form1 ..> YonetimForm
    YonetimForm --> MusteriManager
    YonetimForm --> AracManager
