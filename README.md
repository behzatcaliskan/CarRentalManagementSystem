# Araç Kiralama Yönetim Sistemi

Bu proje, ASP.NET Core MVC kullanılarak geliştirilmiş kapsamlı bir araç kiralama yönetim sistemidir. Projede admin ve kullanıcı rolleri üzerinden araç, kiralama, mesaj ve raporlama süreçleri yönetilmektedir.

Proje yalnızca temel CRUD işlemlerinden oluşmamaktadır. Repository Pattern, Unit of Work, loglama, cache yönetimi, PDF/Excel raporlama ve kullanıcı giriş sistemi gibi gerçek projelerde kullanılan yapılar uygulanmıştır.

## Kullanılan Teknolojiler

- ASP.NET Core MVC
- C#
- Entity Framework Core
- SQL Server
- Repository Pattern
- Unit of Work
- Session Based Authentication
- Serilog
- MemoryCache
- ClosedXML
- PdfSharpCore
- Bootstrap
- HTML / CSS / JavaScript

## Proje Özellikleri

- Admin giriş sistemi
- Kullanıcı giriş ve kayıt sistemi
- Araç tipi yönetimi
- Araç ekleme, güncelleme ve silme işlemleri
- Araç görseli yükleme
- Kiralama talep yönetimi
- Kullanıcı mesaj yönetimi
- Admin dashboard ekranı
- Log kayıt sistemi
- Cache yönetimi
- PDF rapor çıktısı
- Excel rapor çıktısı
- Admin ve kullanıcı tarafı ayrımı

## Mimari Yapı

Projede Data, Model ve UI katmanları ayrıştırılmıştır. Veri işlemleri Repository Pattern ve Unit of Work yapısı üzerinden yönetilmiştir. Bu yapı sayesinde controller tarafında doğrudan DbContext kullanımı azaltılmış ve daha sürdürülebilir bir proje mimarisi oluşturulmuştur.

## Öne Çıkan Teknik Noktalar

- Entity Framework Core ile veritabanı yönetimi
- Repository Pattern ile merkezi veri erişimi
- Unit of Work ile kayıt işlemlerinin tek noktadan yönetilmesi
- Serilog ile dosya tabanlı loglama
- MemoryCache ile dashboard verilerinin önbelleğe alınması
- ClosedXML ile Excel raporu oluşturma
- PdfSharpCore ile PDF raporu oluşturma
- Session kullanarak rol bazlı yönlendirme

## Proje Amacı

Bu proje, ASP.NET Core MVC tarafında gerçek bir iş senaryosuna yakın yönetim paneli geliştirme pratiği yapmak amacıyla hazırlanmıştır. Admin paneli, kullanıcı yönetimi, raporlama, veri listeleme ve sistem takibi gibi kurumsal uygulamalarda sık kullanılan yapılar uygulanmıştır.
