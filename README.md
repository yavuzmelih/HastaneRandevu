# Hastane Randevu Sistemi

C# (Windows Forms) ve SQL Server ile geliştirilmiş, rol tabanlı bir hastane randevu yönetim uygulaması.
Hasta, doktor ve sekreter için ayrı ekranlar içerir; randevu kuralları birim testleriyle doğrulanmıştır.

## Özellikler

**Hasta**
- Bölüm ve doktor seçerek tarih/saat bazlı randevu alma
- Geçmiş ve aktif randevuları listeleme, aktif randevuyu iptal etme
- Ceza durumunda uyarı: ceza süresince yeni randevu alınamaz

**Doktor**
- Kendi randevularını listeleme, "sadece bugünün randevuları" filtresi
- Randevuyu "Tamamlandı", "Gelmedi" veya "İptal" olarak işaretleme

**Sekreter**
- Hasta adına randevu oluşturma ve randevu saatini değiştirme
- Yeni hasta / doktor / sekreter kaydı
- Hasta cezasını kaldırma

**İş kuralları**
- Hasta art arda 3 randevuya gelmezse 15 gün randevu alma cezası
- Aynı doktora aynı saate çift randevu ve aynı hastaya aynı saate ikinci randevu engellenir
- Geçmiş tarihli randevu alınamaz, iptal edilemez veya saati değiştirilemez

## Teknolojiler

- C#, .NET Framework 4.7.2, Windows Forms
- Microsoft SQL Server (Express), ADO.NET, parametreli sorgular
- MSTest ile 19 birim testi (`HastaneRandevu.Tests`)

## Proje Yapısı

```
HastaneRandevu/
├── Form1.cs              # Giriş ekranı (TC + şifre, role göre yönlendirme)
├── HastaForm.cs          # Hasta paneli
├── DoktorForm.cs         # Doktor paneli
├── SekreterForm.cs       # Sekreter paneli
├── RandevuKurallari.cs   # Veritabanından bağımsız iş kuralları (test edilebilir)
└── SqlHelper.cs          # Veritabanı bağlantısı
HastaneRandevu.Tests/
└── UnitTest1.cs          # Ceza, iptal, saat değiştirme ve zaman kurallarının testleri
database.sql              # Veritabanı kurulum betiği
```

## Kurulum

1. SQL Server Express ve SQL Server Management Studio'yu kurun.
2. `database.sql` dosyasını SSMS'te açıp çalıştırın.
3. `HastaneRandevu.slnx` dosyasını Visual Studio ile açın.
4. Gerekirse `SqlHelper.cs` içindeki bağlantı cümlesini kendi SQL Server adınıza göre düzenleyin
   (varsayılan: `.\SQLEXPRESS`, Windows kimlik doğrulaması).
5. Projeyi çalıştırın. Örnek sekreter girişi: TC `11111111111`, şifre `1234`.

## Testler

Visual Studio'da **Test → Run All Tests** ile çalıştırılır. Testler ceza süresi, 3 kez gelmeme kuralı,
iptal ve saat değiştirme koşullarını sınır durumlarıyla birlikte kontrol eder.

## Geliştirilebilecek Noktalar

- Şifrelerin veritabanında hash'lenerek saklanması
- Bağlantı cümlesinin `App.config` dosyasına taşınması
- Randevu hatırlatma bildirimleri

---
Geliştiren: Melih Yavuz · Trakya Üniversitesi, Bilgisayar Programcılığı
