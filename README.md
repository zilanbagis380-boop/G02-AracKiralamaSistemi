# G02 — Araç Kiralama Sistemi

- **Grup Kodu:** G02
- **Grup Üyeleri:** Ecem Ergün, Zilan Bağış
- **Ders:** IYZ2209 — Nesne Yönelimli Programlama (2026–2027 Güz)
- **Bölüm:** Bursa Uludağ Üniversitesi, İnegöl İşletme Fakültesi, Yönetim Bilişim Sistemleri
- **Teknolojiler:** C#, .NET, Windows Forms, MySQL (`MySqlConnector`)

## Projenin Amacı
Kiralama masasındaki personellerin araç ve müşteri kayıtlarını yönetebilmesi, kiralama/teslim alma süreçlerini takip edebilmesi, hasar bedeli ve toplam tutar hesabı yapabilmesi için geliştirilmiş 4 katmanlı masaüstü uygulamasıdır.

## Katmanlı Mimari
- **`AracKiralama.Entities`**: Veri modelleri ve OOP sınıfları (`Arac` soyut sınıfı → `EkonomiArac`, `LuksArac`, `Musteri`, `Kiralama`, `HasarSeviyesi`, `KiralamaSonucu`).
- **`AracKiralama.DAL`**: MySQL veritabanı bağlantısı ve CRUD işlemleri (`VeritabaniBaglantisi`, `AracRepository`, `MusteriRepository`, `KiralamaRepository`).
- **`AracKiralama.BLL`**: İş kuralları ve doğrulamalar (`AracManager`, `MusteriManager`, `KiralamaManager`).
- **`AracKiralama.UI`**: Windows Forms ekranları (`Form1`, `YonetimForm`).

## Temel İş Kuralları
- Aynı **Plaka** veya aynı **EhliyetNo** ikinci kez kaydedilemez (`UNIQUE` kısıtı + MySQL `1062` hata yakalama).
- Kiradaki bir araç ikinci kez kiralanamaz; müsait bir araç teslim alınamaz.
- Müşterinin ehliyet geçerlilik süresi dolmuşsa kiralama engellenir.
- Kiralama için en az **2 yıllık ehliyet** şartı kontrol edilir (`IkiYillikEhliyetVarMi`).
- Teslim alma sırasında personel hasar seviyesini seçer (`Yok`, `Kucuk`, `Orta`, `Buyuk`) ve toplam tutar **gün sayısı × günlük ücret + hasar bedeli** olarak hesaplanır.
- Tüm SQL sorguları parametreli (`@parametre`) çalıştırılır (SQL Injection koruması).

## Kurulum ve Çalıştırma
1. MySQL sunucunuzda kendi veritabanınızı oluşturun ve `sql/01_Kurulum.sql` betiğini çalıştırın.
2. `VeritabaniBaglantisi.cs` dosyası güvenlik nedeniyle gerçek bağlantı bilgilerini içermez. Çalıştırmadan önce aşağıdaki ortam değişkenlerini tanımlayın:
   - `ARAC_DB_SERVER`
   - `ARAC_DB_PORT`
   - `ARAC_DB_NAME`
   - `ARAC_DB_USER`
   - `ARAC_DB_PASS`
3. Çözümü Visual Studio'da açın (`G02-AracKiralamaSistemi.slnx`), başlangıç projesi olarak `AracKiralama.UI` seçin ve **F5** ile çalıştırın.

## Teslim Dosyaları
- `sql/01_Kurulum.sql` — Veritabanı kurulum ve örnek veri betiği
- `docs/Proje_Raporu.pdf` — Proje raporu
- `docs/Proje_Tanitim.mp4` — Uygulama tanıtım videosu (en fazla 90 sn)

