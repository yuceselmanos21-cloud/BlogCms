using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlogCms.Migrations;

/// <inheritdoc />
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Yazarlar",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Ad = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Soyad = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Email = table.Column<string>(type: "TEXT", nullable: false),
                Biyografi = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Yazarlar", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Makaleler",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Baslik = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Icerik = table.Column<string>(type: "TEXT", maxLength: 10000, nullable: false),
                YayinTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                YazarId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Makaleler", x => x.Id);
                table.ForeignKey(
                    name: "FK_Makaleler_Yazarlar_YazarId",
                    column: x => x.YazarId,
                    principalTable: "Yazarlar",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Yorumlar",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                YorumcuAdi = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Metin = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                Tarih = table.Column<DateTime>(type: "TEXT", nullable: false),
                MakaleId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Yorumlar", x => x.Id);
                table.ForeignKey(
                    name: "FK_Yorumlar_Makaleler_MakaleId",
                    column: x => x.MakaleId,
                    principalTable: "Makaleler",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Makaleler_YazarId",
            table: "Makaleler",
            column: "YazarId");

        migrationBuilder.CreateIndex(
            name: "IX_Yorumlar_MakaleId",
            table: "Yorumlar",
            column: "MakaleId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Yorumlar");
        migrationBuilder.DropTable(name: "Makaleler");
        migrationBuilder.DropTable(name: "Yazarlar");
    }
}
