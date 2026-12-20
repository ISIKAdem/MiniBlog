# MiniBlog - Duyuru ve İçerik Yönetim Sistemi

BLM5227 Web Programlama dersi dönem projesi. ASP.NET Core MVC (.NET 8) ve SQL Server ile geliştirilmiş basit bir duyuru / blog uygulamasıdır.

Hazırlayan: Adem IŞIK (25574655)

## Özellikler

- Kayıt olma, giriş ve çıkış (cookie tabanlı kimlik doğrulama)
- Rol tabanlı yetkilendirme: Ziyaretçi, Üye ve Admin
- Kategori ve yazı yönetimi: ekleme, listeleme, düzenleme, silme (Admin)
- Yazılara yorum ekleme ve silme (sayfa yenilenmeden, AJAX ile)
- Ana sayfada canlı arama (AJAX) ve kategoriye göre filtreleme
- Veritabanı önce tasarlandı, modeller Scaffold-DbContext ile veritabanından üretildi (Database First)

## Roller

| İşlem | Ziyaretçi | Üye | Admin |
|---|:---:|:---:|:---:|
| Yazıları görüntüleme, arama | ✓ | ✓ | ✓ |
| Yorum ekleme | | ✓ | ✓ |
| Kendi yorumunu silme | | ✓ | ✓ |
| Başkasının yorumunu silme | | | ✓ |
| Admin paneli, kategori ve yazı yönetimi | | | ✓ |

## Kullanılan teknolojiler

ASP.NET Core MVC (.NET 8), Entity Framework Core 8, SQL Server Express, Razor, Bootstrap 5, jQuery, jQuery Validation

## Kurulum

1. Veritabanını oluşturun: `Database/VeritabaniniKur.bat` dosyasını çalıştırın ya da `Database/MiniBlogDb.sql` scriptini SQL Server üzerinde çalıştırın. Varsayılan sunucu adı `.\SQLEXPRESS`'tir; farklıysa `MiniBlog/appsettings.json` içindeki bağlantı cümlesini değiştirin.
2. `MiniBlog` klasöründe `dotnet run` komutunu çalıştırın veya `MiniBlog.sln` dosyasını Visual Studio ile açıp F5'e basın.
3. Tarayıcıda http://localhost:5066 adresini açın.

Modelleri veritabanından yeniden üretmek için (MiniBlog klasöründe):

```
dotnet ef dbcontext scaffold "Server=.\SQLEXPRESS;Database=MiniBlogDb;Trusted_Connection=True;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer --output-dir Models --context BlogDbContext --no-onconfiguring --force
```

## Test hesapları

| Rol | E-posta | Şifre |
|---|---|---|
| Admin | admin@blog.com | Admin123! |
| Üye | uye@blog.com | Uye123! |

## Ekran görüntüleri

Ana sayfa ve canlı arama

![Ana sayfa](docs/arama.png)

Admin paneli

![Admin paneli](docs/admin-paneli.png)

Yazı detayı ve yorumlar

![Yorumlar](docs/yorumlar.png)
