# UML Sınıf Diyagramı — G02 Araç Kiralama Sistemi

```mermaid
classDiagram
    direction TB

    %% --- Entities Katmanı ---
    class Arac {
        +int Id
        +string Plaka
        +string Marka
        +string Model
        +decimal GunlukUcret
        +bool KiradaMi
        +string AktifMusteriBilgi
        +string OzetBilgi
    }

    class Musteri {
        +int Id
        +string AdSoyad
        +string EhliyetNo
        +DateTime EhliyetSonTarih
        +string BilgiOzeti
    }

    class Kiralama {
        +int Id
        +int AracId
        +int MusteriId
        +DateTime BaslangicTarihi
        +DateTime? BitisTarihi
        +decimal ToplamTutar
        +HasarSeviyesi HasarSeviyesi
        +decimal HasarBedeli
    }

    class HasarSeviyesi {
        <<enumeration>>
        Yok
        Hafif
        Orta
        Agir
    }

    class OrnekAraclar {
        <<static>>
        +ListeyiGetir() List~Arac~
    }

    %% --- BLL Katmanı ---
    class KiralamaManager {
        -List~Kiralama~ _kiralamalar
        +Kirala(Arac, Musteri, DateTime, int) Sonuc
        +TeslimAl(Arac, List~Musteri~, DateTime) Sonuc
    }

    class MusteriManager {
        -List~Musteri~ _musteriler
        +MusterileriGetir() List~Musteri~
    }

    %% --- UI Katmanı ---
    class Form1 {
        -KiralamaManager _kiralamaManager
        -MusteriManager _musteriManager
        -List~Arac~ _araclar
        -List~string~ _islemGecmisi
        -VerileriYukle()
        -TabloyuHazirla()
        -DurumuGuncelle()
        -BtnKirala_Click()
        -BtnTeslimAl_Click()
        -BtnKaydet_Click()
        -BtnYonetim_Click()
    }

    class YonetimForm {
        -MusteriManager _musteriManager
        -List~Arac~ _araclar
        -ArayuzuOlustur()
        -BtnMusteriEkle_Click()
        -BtnAracEkle_Click()
    }

    %% --- İlişkiler ---
    Kiralama --> HasarSeviyesi : kullanır
    Kiralama --> Arac : AracId
    Kiralama --> Musteri : MusteriId
    OrnekAraclar ..> Arac : üretir

    KiralamaManager "1" o-- "*" Kiralama : yönetir
    KiralamaManager ..> Arac : kontrol eder
    KiralamaManager ..> Musteri : kontrol eder
    MusteriManager "1" o-- "*" Musteri : yönetir

    Form1 --> KiralamaManager : kullanır
    Form1 --> MusteriManager : kullanır
    Form1 --> OrnekAraclar : başlangıç verisi
    Form1 --> YonetimForm : açar (ShowDialog)
    YonetimForm --> MusteriManager : paylaşır
    YonetimForm --> Arac : ekler
```
