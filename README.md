# G02 — Araç Kiralama Sistemi

- **Grup Üyeleri:** Ecem Ergün, Zilan Bağış
- **Ders:** Nesne Yönelimli Programlama (Yönetim Bilişim Sistemleri — 2. Sınıf, Bursa Uludağ Üniversitesi)
- **Teknolojiler:** C#, .NET, Windows Forms
- **Mimari Yapı:** Katmanlı Mimari (`Entities`, `DAL`, `BLL`, `UI`)

---

## Uygulamanın Amacı ve Kullanıcısı

Bu masaüstü uygulaması, bir araç kiralama ofisindeki günlük operasyonları (araç filosu yönetimi, müşteri kaydı, araç kiralama ve teslim alma süreçleri) dijital ortamda takip etmek amacıyla geliştirilmiştir. Uygulamayı kiralama ofisi personeli kullanır; müşteriler sisteme giriş yapmaz, yalnızca müşteri kaydı olarak tutulur.

## Özellikler

- **Araç Kiralama ve Teslim Alma:** Müsait araçların müşterilere kiralanması, kiradaki araç için çift kiralama engeli ve ehliyet bitiş tarihi kontrolü.
- **Ücret ve Hasar Hesaplama:** Minimum 1 gün kuralı (`Math.Ceiling`), teslim alırken rastgele hasar seviyesi (`Yok`, `Hafif`, `Orta`, `Agir`) ve hasar bedeli belirlenerek toplam tutarın ayrı ayrı hesaplanması.
- **Araç ve Müşteri Yönetimi (`YonetimForm`):** Ana ekrandan açılan ikinci form üzerinden çalışma zamanında yeni müşteri ve araç ekleme; pencere kapandığında ana formdaki listelerin otomatik güncellenmesi.
- **İşlem Geçmişi ve Kayıt:** Yapılan tüm kiralama ve teslim alma işlemlerinin `dgvGecmis` (`DataGridView`) tablosunda saat, işlem, plaka, müşteri, gün, kira bedeli, hasar bedeli ve toplam tutar sütunlarıyla izlenmesi ve `.txt` dosyasına aktarılması.

## Proje Mimarisi

Çözüm 4 katmandan oluşmaktadır:

- **`AracKiralama.Entities`**: Ortak veri modelleri ve sabitler (`Arac`, `Musteri`, `Kiralama`, `HasarSeviyesi`, `OrnekAraclar`).
- **`AracKiralama.DAL`**: Veri erişim katmanı.
- **`AracKiralama.BLL`**: İş kuralları ve yöneticiler (`KiralamaManager`, `MusteriManager`).
- **`AracKiralama.UI`**: Kullanıcı arayüzü formları (`Form1`, `YonetimForm`).

> **Not:** Mevcut sürümde veriler bellek içi (in-memory) `List<>` yapılarında tutulmaktadır. Veritabanı (SQL Server) bağlantısı ders kapsamı gereği bu sürüme dahil edilmemiştir.

## UML Diyagramları

Projenin sınıf, katman bağımlılık ve sıra (sequence) diyagramlarına [docs/uml-sinif-diyagrami.md](docs/uml-sinif-diyagrami.md) dosyasından ulaşabilirsiniz.

## Nasıl Çalıştırılır?

1. Depoyu bilgisayarınıza klonlayın veya ZIP olarak indirip çıkarın.
2. `G02-AracKiralamaSistemi.slnx` dosyasını Visual Studio ile açın.
3. Başlangıç projesi olarak **`AracKiralama.UI`** seçili olduğundan emin olun.
4. **`F5`** tuşuna basarak uygulamayı başlatın.
