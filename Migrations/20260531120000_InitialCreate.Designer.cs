using System;
using BlogCms.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace BlogCms.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20260531120000_InitialCreate")]
partial class InitialCreate
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder.HasAnnotation("ProductVersion", "10.0.0");

        modelBuilder.Entity("BlogCms.Models.Makale", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("INTEGER");

                b.Property<string>("Baslik")
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasColumnType("TEXT");

                b.Property<string>("Icerik")
                    .IsRequired()
                    .HasMaxLength(10000)
                    .HasColumnType("TEXT");

                b.Property<int>("YazarId")
                    .HasColumnType("INTEGER");

                b.Property<DateTime>("YayinTarihi")
                    .HasColumnType("TEXT");

                b.HasKey("Id");

                b.HasIndex("YazarId");

                b.ToTable("Makaleler");
            });

        modelBuilder.Entity("BlogCms.Models.Yazar", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("INTEGER");

                b.Property<string>("Ad")
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnType("TEXT");

                b.Property<string>("Biyografi")
                    .HasMaxLength(500)
                    .HasColumnType("TEXT");

                b.Property<string>("Email")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.Property<string>("Soyad")
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnType("TEXT");

                b.HasKey("Id");

                b.ToTable("Yazarlar");
            });

        modelBuilder.Entity("BlogCms.Models.Yorum", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("INTEGER");

                b.Property<int>("MakaleId")
                    .HasColumnType("INTEGER");

                b.Property<string>("Metin")
                    .IsRequired()
                    .HasMaxLength(1000)
                    .HasColumnType("TEXT");

                b.Property<DateTime>("Tarih")
                    .HasColumnType("TEXT");

                b.Property<string>("YorumcuAdi")
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnType("TEXT");

                b.HasKey("Id");

                b.HasIndex("MakaleId");

                b.ToTable("Yorumlar");
            });

        modelBuilder.Entity("BlogCms.Models.Makale", b =>
            {
                b.HasOne("BlogCms.Models.Yazar", "Yazar")
                    .WithMany("Makaleler")
                    .HasForeignKey("YazarId")
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired();

                b.Navigation("Yazar");
            });

        modelBuilder.Entity("BlogCms.Models.Yorum", b =>
            {
                b.HasOne("BlogCms.Models.Makale", "Makale")
                    .WithMany("Yorumlar")
                    .HasForeignKey("MakaleId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                b.Navigation("Makale");
            });

        modelBuilder.Entity("BlogCms.Models.Makale", b =>
            {
                b.Navigation("Yorumlar");
            });

        modelBuilder.Entity("BlogCms.Models.Yazar", b =>
            {
                b.Navigation("Makaleler");
            });
#pragma warning restore 612, 618
    }
}
