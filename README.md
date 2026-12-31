# G02 – Araç Kiralama Sistemi

- **Grup Kodu:** G02
- **Grup Üyeleri:** Ecem Ergün, Zilan Bağış
- **Ders:** IYZ2209 – Nesne Yönelimli Programlama (2026–2027 Güz)
- **Bölüm:** Bursa Uludağ Üniversitesi, İnegöl İşletme Fakültesi, Yönetim Bilişim Sistemleri
- **Teknolojiler:** C#, .NET 8, Windows Forms, MySQL 8+ (MySqlConnector)

## Projenin Amacı

Kiralama masasındaki personelin araç ve müşteri kayıtlarını yönetebilmesi, kiralama ve teslim alma süreçlerini takip edebilmesi, hasar bedeli ile toplam tutarı hesaplayabilmesi için geliştirilmiş 4 katmanlı masaüstü uygulamasıdır.

## Katmanlı Mimari

| Katman | Görevi | Sınıflar |
|---|---|---|
| `AracKiralama.Entities` | Veri modelleri ve OOP sınıfları | `Arac` (soyut) → `EkonomiArac`, `LuksArac`; `Musteri`, `Kiralama`, `KiralamaSonucu`, `HasarSeviyesi` (enum) |
| `AracKiralama.DAL` | MySQL bağlantısı ve SQL işlemleri | `VeritabaniBaglantisi`, `AracRepository`, `MusteriRepository`, `KiralamaRepository` |
| `AracKiralama.BLL` | İş kuralları ve doğrulamalar | `AracManager`, `MusteriManager`, `KiralamaManager` |
| `AracKiralama.UI` | Windows Forms ekranları | `Form1`, `YonetimForm` |

Çağrı yönü `UI → BLL → DAL → MySQL` şeklindedir. UI katmanı DAL'a doğrudan erişmez. `Entities` sınıfları tüm katmanlarda ortak kullanılır.

## Veritabanı

| Tablo | İçerik | Desteklenen işlemler |
|---|---|---|
| `Araclar` | Plaka, marka, model, günlük ücret, müsaitlik | Ekleme, listeleme, güncelleme, silme |
| `Musteriler` | Kişi, ehliyet ve toplam hasar borcu bilgileri | Ekleme, listeleme, güncelleme, silme |
| `Kiralamalar` | Kiralama tarihleri, ücret, hasar ve aktiflik durumu | Ekleme (kiralama), listeleme, güncelleme (teslim alma) |

`Kiralamalar` tablosu, `AracId` ve `MusteriId` yabancı anahtarlarıyla diğer iki tabloya bağlıdır. Geçmiş kayıtların korunması için kiralama silme işlemi yoktur.

## Temel İş Kuralları

- Aynı `Plaka` veya aynı `EhliyetNo` ikinci kez kaydedilemez (UNIQUE kısıtı ve MySQL 1062 hatasının yakalanması).
- Kiradaki araç ikinci kez kiralanamaz, müsait araç teslim alınamaz. Bu durum veritabanında da kontrol edilir.
- Kiradaki araç ile kiralama geçmişi olan araç veya müşteri silinemez.
- Ehliyetinin geçerlilik süresi dolmuş müşteriye kiralama yapılamaz.
- Kiralama için en az 2 yıllık ehliyet gerekir (`IkiYillikEhliyetVarMi`). Yalnızca ehliyet yılı tutulduğu için başlangıç, o yılın 1 Ocak günü kabul edilir.
- Günlük ücreti 4000 TL ve üzerinde olan araçlar **Lüks**, diğerleri **Ekonomi** sınıfındadır.
- Kiralama ve teslim alma işlemleri transaction ile yürütülür; adımlardan biri başarısız olursa hiçbiri kaydedilmez.
- Tüm SQL sorguları parametreli (`@parametre`) çalıştırılır (SQL Injection koruması).

### Tutar Hesabı

`Toplam tutar = gün sayısı × günlük ücret + hasar bedeli`

- Gün sayısı en az 1'dir. Erken iadede planlanan süre, geç iadede gerçek teslim tarihi esas alınır.
- Hasar bedeli müşterinin toplam hasar borcuna da eklenir.

| Hasar seviyesi | Hasar bedeli |
|---|---|
| `Yok` | 0 |
| `Kucuk` | 1 × günlük ücret |
| `Orta` | 3 × günlük ücret |
| `Buyuk` | 5 × günlük ücret |

## Kurulum ve Çalıştırma

1. MySQL sunucunuzda bir veritabanı oluşturun, bu veritabanını seçin ve `sql/01_Kurulum.sql` betiğini çalıştırın. Betik tabloları ve örnek olarak 2 araç ile 2 müşteri kaydını oluşturur.
2. Bağlantı bilgileri güvenlik nedeniyle kodda tutulmaz. Aşağıdaki ortam değişkenlerini tanımlayın:

   | Değişken | Açıklama | Varsayılan |
   |---|---|---|
   | `ARAC_DB_SERVER` | Sunucu adresi | `localhost` |
   | `ARAC_DB_PORT` | Port | `3306` |
   | `ARAC_DB_NAME` | Veritabanı adı | zorunlu |
   | `ARAC_DB_USER` | Kullanıcı adı | zorunlu |
   | `ARAC_DB_PASS` | Şifre | boş |

   Windows komut satırı örneği:

   ```bat
   setx ARAC_DB_NAME "veritabani_adi"
   setx ARAC_DB_USER "kullanici_adi"
   setx ARAC_DB_PASS "sifre"
   ```

3. Değişkenlerin okunması için Visual Studio'yu kapatıp yeniden açın.
4. `G02-AracKiralamaSistemi.slnx` çözümünü açın, başlangıç projesi olarak `AracKiralama.UI` seçin ve F5 ile çalıştırın.

## Kullanım

1. **Araç / Müşteri Ekle** düğmesiyle yönetim ekranını açın; araç ve müşteri ekleyin, güncelleyin veya silin. Araç güncelleme ve silmede plaka yazılır, müşteride listeden seçim yapılır.
2. Pencereyi kapatın. Ana ekrandaki listeler veritabanından yenilenir.
3. Aracı ve müşteriyi seçip **Kirala** düğmesine basın, gün sayısını girin.
4. Teslimde aracı seçip **Teslim al** düğmesine basın, hasar seviyesini seçin. Kira, hasar ve toplam tutar ekranda gösterilir.
5. **Geçmişi kaydet** ile o oturumdaki işlemleri `.txt` dosyasına aktarın.

## Depo Yapısı

```text
AracKiralama.Entities/     Varlık sınıfları
AracKiralama.DAL/          Veri erişim katmanı
AracKiralama.BLL/          İş kuralları
AracKiralama.UI/           Windows Forms arayüzü
sql/01_Kurulum.sql         Tablolar ve örnek veriler
docs/Proje_Raporu.pdf      Proje raporu
docs/Proje_Tanitim.mp4     Tanıtım videosu
```
