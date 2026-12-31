# Araç Kiralama Sistemi — Proje Kapsamı
- **Grup Kodu:** G02
- **Grup Üyeleri:** Ecem Ergün, Zilan Bağış
- **Ders:** IYZ2209 – Nesne Yönelimli Programlama (2026–2027 Güz)
- **Bölüm:** Bursa Uludağ Üniversitesi, İnegöl İşletme Fakültesi, Yönetim Bilişim Sistemleri
- **Teknolojiler:** C#, .NET 8, Windows Forms, MySQL 8+ (MySqlConnector)

## Amaç ve Kullanıcı
Kiralama masasındaki personelin araç ve müşteri kayıtlarını yönetebilmesi, kiralama/teslim alma süreçlerini yürütmesi, hasar bedeli ile toplam tutarı hesaplaması ve oturum geçmişini `.txt` olarak kaydedebilmesi için geliştirilen 4 katmanlı masaüstü uygulamasıdır. Müşteriler sisteme giriş yapmaz; yalnızca kayıt olarak tutulur.

## Katmanlı Mimari
- **AracKiralama.Entities:** `Arac` (soyut) → `EkonomiArac`, `LuksArac`; `Musteri`, `Kiralama`, `KiralamaSonucu`, `HasarSeviyesi`
- **AracKiralama.DAL:** `VeritabaniBaglantisi`, `AracRepository`, `MusteriRepository`, `KiralamaRepository`
- **AracKiralama.BLL:** `AracManager`, `MusteriManager`, `KiralamaManager`
- **AracKiralama.UI:** `Form1`, `YonetimForm`
- **Akış:** `UI → BLL → DAL → MySQL` (UI katmanı DAL'a doğrudan erişmez; bağlantı bilgileri `ARAC_DB_*` ortam değişkenlerinden okunur.)

## Veritabanı ve İş Kuralları
- **Tablolar:** `Araclar`, `Musteriler`, `Kiralamalar` (`AracId` ve `MusteriId` yabancı anahtarları ile bağlı; geçmişin korunması için kiralama silme yoktur.)
- **Kurallar:** Tekil plaka/ehliyet (MySQL 1062), mükerrer kiralama ve erken/hatalı teslim engeli, kiralama geçmişi olan araç/müşteri silme engeli, geçerli ehliyet ve en az 2 yıllık ehliyet kontrolü, `4000 TL+` günlük ücret için Lüks sınıfı, transaction bütünlüğü ve parametreli SQL sorguları.
- **Tutar:** `gün × günlük ücret + hasar bedeli` (`Yok: 0`, `Kucuk: 1×`, `Orta: 3×`, `Buyuk: 5×` günlük ücret; hasar toplam borca eklenir).
