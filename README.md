# Blog CMS

ASP.NET Core MVC ile geliştirilmiş blog / içerik yönetim sistemi (Makaleler, Yazarlar, Yorumlar).

**Canlı depo:** https://github.com/yuceselmanos21-cloud/BlogCms

## Gereksinimler

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Çalıştırma

```powershell
git clone https://github.com/yuceselmanos21-cloud/BlogCms.git
cd BlogCms
dotnet restore
dotnet run
```

Tarayıcı: **http://localhost:5000**

İlk çalıştırmada SQLite veritabanı (`blogcms.db`) otomatik oluşur ve örnek veriler yüklenir.

## Proje yapısı

| Klasör | Açıklama |
|--------|----------|
| `Models/` | Entity sınıfları ve validasyon |
| `Data/` | Entity Framework DbContext |
| `Controllers/` | CRUD iş mantığı |
| `Views/` | Razor görünümler |
| `Migrations/` | Veritabanı şeması |

## Güvenlik

- Repoda **şifre, API anahtarı veya kişisel token bulunmaz**.
- Veritabanı dosyası (`.db`) `.gitignore` ile repoya eklenmez.
- Yerel geliştirme için yalnızca SQLite bağlantı dizesi kullanılır.

## İlişkiler

- Yazar → Makale (1-N)
- Makale → Yorum (1-N)
