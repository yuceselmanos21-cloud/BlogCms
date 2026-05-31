using BlogCms.Models;

namespace BlogCms.Data;

public static class SeedData
{
    public static void Initialize(ApplicationDbContext context)
    {
        if (context.Yazarlar.Any())
            return;

        var yazar1 = new Yazar
        {
            Ad = "Ahmet",
            Soyad = "Yılmaz",
            Email = "ahmet@ornek.com",
            Biyografi = "Teknoloji ve yazılım üzerine yazılar."
        };
        var yazar2 = new Yazar
        {
            Ad = "Ayşe",
            Soyad = "Kaya",
            Email = "ayse@ornek.com",
            Biyografi = "Eğitim ve MVC konularında içerik üreticisi."
        };

        context.Yazarlar.AddRange(yazar1, yazar2);
        context.SaveChanges();

        var makale1 = new Makale
        {
            Baslik = "ASP.NET Core MVC Nedir?",
            Icerik = "MVC (Model-View-Controller), uygulama mantığını üç katmana ayıran bir mimari desendir. Model veritabanı ve iş kurallarını, View kullanıcı arayüzünü, Controller ise istek yönlendirmesini ve iş mantığını yönetir.",
            YayinTarihi = DateTime.Today.AddDays(-5),
            YazarId = yazar1.Id
        };
        var makale2 = new Makale
        {
            Baslik = "Entity Framework ile Veri Erişimi",
            Icerik = "Entity Framework, .NET uygulamalarında ORM (Object-Relational Mapping) sağlayan bir araçtır. LINQ sorguları ile veritabanı işlemleri tip güvenli şekilde yapılabilir.",
            YayinTarihi = DateTime.Today.AddDays(-2),
            YazarId = yazar2.Id
        };

        context.Makaleler.AddRange(makale1, makale2);
        context.SaveChanges();

        context.Yorumlar.AddRange(
            new Yorum
            {
                YorumcuAdi = "Mehmet",
                Metin = "Çok açıklayıcı bir makale, teşekkürler!",
                Tarih = DateTime.Now.AddDays(-1),
                MakaleId = makale1.Id
            },
            new Yorum
            {
                YorumcuAdi = "Zeynep",
                Metin = "LINQ örnekleri için devam yazısı bekliyorum.",
                Tarih = DateTime.Now,
                MakaleId = makale2.Id
            });

        context.SaveChanges();
    }
}
