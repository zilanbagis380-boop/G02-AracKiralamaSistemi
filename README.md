# G02-AracKiralamaSistemi

- **Grup Üyeleri:** Ecem Ergün, Zilan Bağış
- **Teknolojiler:** C#, .NET, Windows Forms, SQL Server
- **Mimari Yapı:** Katmanlı Mimari (`Entities`, `DAL`, `BLL`, `UI`)

---

## 1. Uygulamanın Amacı ve Kullanıcısı
Bu masaüstü uygulaması, bir araç kiralama ofisindeki günlük operasyonları (araç filosu yönetimi, müşteri kaydı, araç kiralama ve teslim alma süreçleri) dijital ortamda takip etmek amacıyla geliştirilmektedir. Uygulamayı doğrudan kiralama ofisi personeli kullanır; müşteriler sisteme giriş yapmaz, yalnızca müşteri kaydı olarak tutulur.

## 2. Sistemdeki Ekranlar ve İş Akışı
* **Araç Yönetimi Ekranı:** Personel yeni araç ekler, mevcut araç bilgilerini günceller, aracı bakıma alır veya pasife çeker; araçları durumuna göre ("Müsait", "Kirada", "Bakımda") filtreler.
* **Müşteri Yönetimi Ekranı:** Personel ofise gelen müşterinin bilgilerini (TC Kimlik/Ehliyet No, Ad Soyad, Telefon, Ehliyet Alış Tarihi) kaydeder ve mevcut müşteriler arasında arama yapar.
* **Kiralama Oluşturma Ekranı:** Personel kayıtlı bir müşteriyi ve durumu "Müsait" olan bir aracı seçerek alış–teslim tarihlerini girer. Sistem araç kategorisine göre toplam ücreti hesaplar ve kiralamayı "Aktif" durumuyla başlatır.
* **Teslim Alma ve Takip Ekranı:** Personel aktif kiralamaları listeler. Müşteri aracı getirdiğinde "Teslim Al" işlemi uygulanır, varsa gecikme bedeli hesaplanır, kiralama "Tamamlandı" durumuna geçer ve araç tekrar "Müsait" olarak güncellenir.

## 3. NYP Sınıf Tasarımı ve Kavramlar
* **Sınıflar (Entities):** `Arac` (taban soyut sınıf), `EkonomikArac`, `SUV`, `LuksArac`, `Musteri`, `Kiralama`.
* **Kapsülleme (Encapsulation):** `Arac.Durum` ve `Kiralama.Durum` özellikleri dışarıdan doğrudan değiştirilemeyecek şekilde `private set` ile korunur; durum geçişleri yalnızca `KirayaVer()`, `TeslimAl()` ve `BakimaAl()` metotları üzerinden yapılır.
* **Kalıtım ve Çok Biçimlilik (Inheritance & Polymorphism):** `EkonomikArac`, `SUV` ve `LuksArac` sınıfları `Arac` sınıfından türer. Günlük kira bedeli ve gecikme/depozito çarpanını hesaplayan `UcretHesapla(int gunSayisi)` metodu her araç türünde farklı çalışır.
* **Soyutlama (Abstraction):** Veri erişim katmanında (DAL) `IAracDeposu`, `IMusteriDeposu` ve `IKiralamaDeposu` arayüzleri kullanılır.

## 4. İş Kuralları ve Somut Örnekler
* **Tarih Geçerliliği Kuralı:** Kiralama bitiş tarihi başlangıç tarihinden önce veya aynı gün olamaz; en az 1 günlük kiralama yapılabilir.
  * *Örnek:* Başlangıç tarihi `15.12.2026` seçilen bir kiralama için bitiş tarihi `14.12.2026` veya `15.12.2026` girilirse sistem uyarı verir ve kaydı reddeder.
* **Araç Müsaitlik Kuralı:** Durumu "Kirada" veya "Bakımda" olan bir araç yeni bir kiralamaya atanamaz.
  * *Örnek:* `34 ABC 123` plakalı araç aktif kiradayken personel bu aracı başka bir müşteriye seçmeye çalışırsa işlem engellenir.
* **Ehliyet Süresi Kuralı:** `LuksArac` kategorisindeki araçlar yalnızca en az 2 yıllık ehliyete sahip müşterilere kiralanabilir.
  * *Örnek:* Ehliyet alış tarihi `01.06.2025` olan bir müşteriye `LuksArac` seçildiğinde sistem kaydı reddeder; `EkonomikArac` seçildiğinde onaylar.
* **Ücret ve Gecikme Hesabı Kuralı:** Ücret, seçilen araç sınıfının günlük tarifesi üzerinden hesaplanır; teslim tarihini aşan her gün için günlük tarifenin %50 fazlası gecikme bedeli olarak eklenir.
  * *Örnek:* Günlüğü `1.000 TL` olan `EkonomikArac` 3 günlüğüne kiralandığında başlangıç tutarı `3.000 TL` olur. Araç 1 gün gecikmeli teslim edilirse `1.500 TL` gecikme bedeli eklenerek toplam `4.500 TL` üzerinden kapatılır.
* **Tekrar Teslim Engeli Kuralı:** Zaten "Tamamlandı" durumuna geçmiş bir kiralama kaydı üzerinde ikinci kez teslim alma işlemi yapılamaz.
  * *Örnek:* Teslim alınmış bir kiralama satırı seçilip tekrar "Teslim Al" butonuna basıldığında sistem işlemin daha önce tamamlandığını bildirir.

## 5. Örnek Kullanım Senaryoları (Test Planı)
1. **Senaryo 1 (Başarılı Kiralama):** Müsait durumdaki bir `SUV` araç, 4 yıllık ehliyeti olan kayıtlı müşteriye 3 günlüğüne kiralanır $\rightarrow$ Kayıt oluşur, araç durumu "Kirada" olur.
2. **Senaryo 2 (Başarısız Kiralama - Müsait Olmayan Araç):** Durumu "Kirada" olan aynı araç başka bir müşteriye kiralanmaya çalışılır $\rightarrow$ Sistem reddeder, veritabanında kayıt oluşmaz.
3. **Senaryo 3 (Başarısız Kiralama - Yetersiz Ehliyet):** 1 yıllık ehliyeti olan müşteriye `LuksArac` kiralanmaya çalışılır $\rightarrow$ Sistem kural hatası verir, kayıt eklenmez.
4. **Senaryo 4 (Başarısız Kiralama - Hatalı Tarih):** Bitiş tarihi başlangıç tarihinden önce girilir $\rightarrow$ Sistem doğrulama hatası verir.
5. **Senaryo 5 (Zamanında Teslim Alma):** Aktif bir kiralama söz verilen tarihte teslim alınır $\rightarrow$ Ek ücret çıkmaz, kiralama "Tamamlandı", araç "Müsait" olur.
6. **Senaryo 6 (Gecikmeli Teslim Alma ve Tekrar Teslim Denemesi):** Süresi 2 gün geçmiş kiralama teslim alınır $\rightarrow$ Gecikme bedeli hesaplanır ve kapatılır; aynı kayda tekrar teslim basıldığında işlem engellenir.
