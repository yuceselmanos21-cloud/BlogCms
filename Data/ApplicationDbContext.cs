using BlogCms.Models;
using Microsoft.EntityFrameworkCore;

namespace BlogCms.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Yazar> Yazarlar => Set<Yazar>();
    public DbSet<Makale> Makaleler => Set<Makale>();
    public DbSet<Yorum> Yorumlar => Set<Yorum>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Yazar>()
            .HasMany(y => y.Makaleler)
            .WithOne(m => m.Yazar)
            .HasForeignKey(m => m.YazarId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Makale>()
            .HasMany(m => m.Yorumlar)
            .WithOne(y => y.Makale)
            .HasForeignKey(y => y.MakaleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
