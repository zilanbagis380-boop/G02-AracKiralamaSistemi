Araç Kiralama Sistemi
Dönem Projesi Raporu
Grup: G02 – Ecem Ergün, Zilan Bağış
Ders: IYZ2209 Nesne Yönelimli Programlama, 2026–2027 Güz
Kurum: Bursa Uludağ Üniversitesi, İnegöl İşletme Fakültesi, Yönetim Bilişim Sistemleri
1. Amaç ve Kapsam
Proje, bir araç kiralama masasında çalışan personel için geliştirilmiş masaüstü uygulamasıdır. Personel araç ve müşteri kayıtlarını yönetir, araç kiralar, teslim alır ve hasar bedeli dahil toplam tutarı görür.
Kapsam tek ofis ve tek kullanıcı rolüyle sınırlıdır. Kullanıcı girişi, çevrim içi ödeme ve ileri tarihli rezervasyon kapsam dışındadır. Uygulama C# (.NET 8), Windows Forms ve MySQL ile geliştirilmiştir.
2. Temel İşlevler
•	Araç yönetimi: ekleme, listeleme, güncelleme ve silme.
•	Müşteri yönetimi: ekleme, listeleme, güncelleme ve silme.
•	Kiralama: araç, müşteri ve gün sayısı seçilerek kayıt oluşturma.
•	Teslim alma: hasar seviyesine göre toplam tutarı hesaplama ve aracı yeniden müsait yapma.
•	İşlem geçmişi: oturumdaki işlemleri tabloda gösterme ve .txt dosyasına kaydetme.
3. Nesne Yönelimli Sınıf Tasarımı
 
Şekil 1. Varlık sınıfları ve ilişkileri
Kavram	Projedeki karşılığı
Soyutlama	Arac soyut bir sınıftır, doğrudan nesnesi oluşturulamaz. KategoriAciklama() ve SinifEtiketi üyelerini türeyen sınıflar tanımlar.
Kalıtım	EkonomiArac ve LuksArac, ortak özellik ve davranışları Arac sınıfından alır.
Çok biçimlilik	Ana ekran, seçilen aracın türünü sorgulamadan KategoriAciklama() metodunu çağırır; sonuç araç sınıfına göre değişir.
Kapsülleme	Kiralama.ToplamTutar, Kiralama.AktifMi ve Musteri.ToplamHasarBorcu dışarıdan atanamaz; yalnızca ilgili sınıfın metotlarıyla değişir.

KiralamaSonucu sınıfı bir işlemin başarılı olup olmadığını, kullanıcıya gösterilecek mesajı ve ilgili kiralama kaydını birlikte taşır.
4. Katmanlı Mimari
Katman	Görevi	Sınıflar
UI	Formlar ve kullanıcı etkileşimi	Form1, YonetimForm
BLL	İş kuralları ve doğrulamalar	AracManager, MusteriManager, KiralamaManager
DAL	MySQL bağlantısı ve SQL işlemleri	VeritabaniBaglantisi, AracRepository, MusteriRepository, KiralamaRepository
Entities	Katmanların ortak kullandığı varlıklar	Arac, EkonomiArac, LuksArac, Musteri, Kiralama, KiralamaSonucu, HasarSeviyesi

Çağrılar UI → BLL → DAL → MySQL yönünde ilerler. UI katmanı DAL sınıflarına erişmez.
Örnek veri akışı (kiralama): Form1 seçilen aracı, müşteriyi ve gün sayısını KiralamaManager.Kirala() metoduna verir. Metot ehliyet ve müsaitlik kurallarını denetler, ardından KiralamaRepository.Ekle() çağrılır. Bu metot aracı kirada yapar ve kiralama kaydını aynı transaction içinde ekler. Sonuç KiralamaSonucu nesnesiyle ekrana döner.
5. MySQL Veri Modeli
 
Şekil 2. Tablolar ve ilişkiler
Bir araç ve bir müşteri birden çok kiralamada yer alabilir. Yabancı anahtarlar, kiralama geçmişi olan araç veya müşterinin silinmesini engeller. Plaka ve EhliyetNo alanları benzersizdir. Kurulum betiği (sql/01_Kurulum.sql) tablolarla birlikte 2 araç ve 2 müşteri örnek kaydı oluşturur.
Bağlantı bilgileri kodda tutulmaz, ARAC_DB_* ortam değişkenlerinden okunur. Bütün sorgular parametrelidir.
6. İş Kuralları
•	Aynı plaka veya aynı ehliyet numarası ikinci kez kaydedilemez.
•	Kiradaki araç yeniden kiralanamaz, müsait araç teslim alınamaz. Müsaitlik kayıt anında veritabanında da denetlenir.
•	Ehliyetinin süresi dolmuş müşteriye araç kiralanamaz.
•	Kiralama için en az 2 yıllık ehliyet gerekir. Yalnızca ehliyet yılı tutulduğu için başlangıç o yılın 1 Ocak günü kabul edilir.
•	Günlük ücreti 4000 TL ve üzerindeki araçlar Lüks, diğerleri Ekonomi sınıfındadır.
•	Kiradaki araç ile kiralama geçmişi olan araç veya müşteri silinemez.
Tutar hesabı: Toplam = gün sayısı × günlük ücret + hasar bedeli. Gün sayısı en az 1’dir. Erken iadede planlanan süre, geç iadede gerçek teslim tarihi esas alınır. Hasar bedeli Yok için 0; Kucuk, Orta ve Buyuk için sırasıyla günlük ücretin 1, 3 ve 5 katıdır ve müşterinin hasar borcuna eklenir.
7. Kullanım Senaryoları ve Sonuçları
Senaryolar kurulum betiğindeki örnek veriler ve deneme kayıtlarıyla sırayla çalıştırılmıştır.
No	Yapılan işlem	Gözlenen sonuç	Durum
1	1200 TL ücretli 16 DEM 003 plakalı araç eklendi, ücreti 1300 TL yapıldı.	Araç Ekonomi sınıfında listelendi, yeni ücret veritabanına yazıldı.	Başarılı
2	Kayıtlı 16 TST 001 plakası yeniden eklendi.	Kayıt reddedildi, araç sayısı değişmedi.	Başarılı
3	Ehliyet yılı 2026 olan müşteriye kiralama denendi.	“Kiralama için en az 2 yıllık ehliyet gerekir.” Kayıt oluşmadı.	Başarılı
4	Ehliyet süresi dolmuş müşteriye kiralama denendi.	“Müşterinin ehliyet süresi dolmuş; kiralama yapılamaz.”	Başarılı
5	16 TST 001 (1500 TL) Ahmet Yilmaz adına 3 günlüğüne kiralandı.	Kiralama kaydı oluştu, araç kirada durumuna geçti.	Başarılı
6	Kiradaki araç yeniden kiralanmak istendi.	“16 TST 001 plakalı araç şu an zaten kirada.” Önceki kayıt değişmedi.	Başarılı
7	Araç aynı gün Orta hasarla teslim alındı.	Kira 4500 + hasar 4500 = 9000 TL. Müşterinin hasar borcu 4500 TL oldu.	Başarılı
8	Aynı araç ikinci kez teslim alınmak istendi.	“16 TST 001 plakalı araç zaten müsait.”	Başarılı
9	Geçmişi olan araç ve müşteri silinmek istendi.	İki silme de engellendi, geçmiş kayıtlar korundu.	Başarılı
10	Veritabanı kapalıyken uygulama açıldı.	Form açıldı ve “Veritabanına bağlanılamadı” mesajı gösterildi.	Başarılı

8. Bilinen Eksikler
•	Hasar borcunun tahsil edilip düşürüldüğü bir ödeme ekranı yoktur.
•	Kullanıcı girişi ve yetkilendirme yoktur.
•	Ana ekrandaki tablo yalnızca o oturumun işlemlerini gösterir; geçmiş kiralamalar için ayrı liste ekranı yoktur.
•	Yönetim ekranında araç listesi ve arama yoktur; güncelleme ve silme plaka yazılarak yapılır.
•	Ehliyetin kiralama süresi içinde dolup dolmayacağı denetlenmez, yalnızca işlem günündeki geçerliliğine bakılır.
9. Yararlanılan Kaynaklar
•	Microsoft Learn, C# ve .NET belgeleri: https://learn.microsoft.com/dotnet/
•	Microsoft Learn, Windows Forms belgeleri: https://learn.microsoft.com/dotnet/desktop/winforms/
•	MySqlConnector belgeleri: https://mysqlconnector.net/
•	MySQL 8 Reference Manual: https://dev.mysql.com/doc/refman/8.0/en/
•	Kod denetimi, hata düzeltme ve rapor metninin hazırlanmasında yapay zekâ aracı Claude’dan yararlanılmıştır.
