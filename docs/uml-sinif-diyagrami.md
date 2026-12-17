# UML Diyagramları — G02 Araç Kiralama Sistemi

## 1. Sınıf Diyagramı (İki formun kullandığı sınıflar)

```mermaid
classDiagram
    direction TB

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

    class KiralamaManager {
        -List~Kiralama~ _kiralamalar
        +Kirala(Arac, Musteri, DateTime, int) Sonuc
        +TeslimAl(Arac, List~Musteri~, DateTime) Sonuc
    }

    class MusteriManager {
        -List~Musteri~ _musteriler
        +MusterileriGetir() List~Musteri~
    }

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

## 2. Katman / Proje Bağımlılık Diyagramı

```mermaid
flowchart TB
    UI["AracKiralama.UI<br/>(Windows Forms)"]
    BLL["AracKiralama.BLL<br/>(İş Kuralları)"]
    DAL["AracKiralama.DAL<br/>(Veri Erişimi)"]
    ENT["AracKiralama.Entities<br/>(Ortak Sınıflar)"]

    UI -.-> BLL
    UI -.-> ENT
    BLL -.-> DAL
    BLL -.-> ENT
    DAL -.-> ENT
```

## 3. Sıra (Sequence) Diyagramı (Yeni müşteri/araç eklenirken çağrıların sırası)

```mermaid
sequenceDiagram
    participant F1 as Form1
    participant YF as YonetimForm
    participant MM as MusteriManager
    participant L as _araclar (List)

    F1->>YF: ShowDialog(this)
    alt Müşteri Ekle
        YF->>MM: MusterileriGetir().Add(yeniMusteri)
        MM-->>YF: Eklendi
    else Araç Ekle
        YF->>L: Add(yeniArac)
        L-->>YF: Eklendi
    end
    YF-->>F1: Pencere kapatılır
    F1->>F1: VerileriYukle()
```

