using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TurnuvaOtomasyon.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Turnuvalar",
                columns: table => new
                {
                    TurnuvaId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TurnuvaAdi = table.Column<string>(type: "TEXT", nullable: false),
                    Sezon = table.Column<string>(type: "TEXT", nullable: false),
                    BaslangicTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Durum = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Turnuvalar", x => x.TurnuvaId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserName = table.Column<string>(type: "TEXT", nullable: false),
                    Password = table.Column<string>(type: "TEXT", nullable: false),
                    Role = table.Column<string>(type: "TEXT", nullable: false),
                    Durum = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Takimlar",
                columns: table => new
                {
                    TakimId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TakimAdi = table.Column<string>(type: "TEXT", nullable: false),
                    FormaRengi = table.Column<string>(type: "TEXT", nullable: false),
                    LogoYolu = table.Column<string>(type: "TEXT", nullable: true),
                    TurnuvaId = table.Column<int>(type: "INTEGER", nullable: false),
                    Durum = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Takimlar", x => x.TakimId);
                    table.ForeignKey(
                        name: "FK_Takimlar_Turnuvalar_TurnuvaId",
                        column: x => x.TurnuvaId,
                        principalTable: "Turnuvalar",
                        principalColumn: "TurnuvaId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Maclar",
                columns: table => new
                {
                    MacId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TurnuvaId = table.Column<int>(type: "INTEGER", nullable: false),
                    EvSahibiTakimId = table.Column<int>(type: "INTEGER", nullable: false),
                    DeplasmanTakimId = table.Column<int>(type: "INTEGER", nullable: false),
                    EvSahibiSkor = table.Column<int>(type: "INTEGER", nullable: true),
                    DeplasmanSkor = table.Column<int>(type: "INTEGER", nullable: true),
                    MacTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    OynandiMi = table.Column<int>(type: "INTEGER", nullable: false),
                    Durum = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Maclar", x => x.MacId);
                    table.ForeignKey(
                        name: "FK_Maclar_Takimlar_DeplasmanTakimId",
                        column: x => x.DeplasmanTakimId,
                        principalTable: "Takimlar",
                        principalColumn: "TakimId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Maclar_Takimlar_EvSahibiTakimId",
                        column: x => x.EvSahibiTakimId,
                        principalTable: "Takimlar",
                        principalColumn: "TakimId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Maclar_Turnuvalar_TurnuvaId",
                        column: x => x.TurnuvaId,
                        principalTable: "Turnuvalar",
                        principalColumn: "TurnuvaId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Oyuncular",
                columns: table => new
                {
                    OyuncuId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ad = table.Column<string>(type: "TEXT", nullable: false),
                    Soyad = table.Column<string>(type: "TEXT", nullable: false),
                    FormaNo = table.Column<int>(type: "INTEGER", nullable: false),
                    Mevki = table.Column<string>(type: "TEXT", nullable: false),
                    Yas = table.Column<int>(type: "INTEGER", nullable: false),
                    GolSayisi = table.Column<int>(type: "INTEGER", nullable: false),
                    ResimYolu = table.Column<string>(type: "TEXT", nullable: true),
                    TakimId = table.Column<int>(type: "INTEGER", nullable: false),
                    Durum = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Oyuncular", x => x.OyuncuId);
                    table.ForeignKey(
                        name: "FK_Oyuncular_Takimlar_TakimId",
                        column: x => x.TakimId,
                        principalTable: "Takimlar",
                        principalColumn: "TakimId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Turnuvalar",
                columns: new[] { "TurnuvaId", "BaslangicTarihi", "Durum", "Sezon", "TurnuvaAdi" },
                values: new object[] { 1, new DateTime(2026, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "2026-2027", "İstanbul Amatör Süper Kupa" });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "Durum", "Password", "Role", "UserName" },
                values: new object[,]
                {
                    { 1, 1, "1234", "Admin", "admin" },
                    { 2, 1, "1234", "User", "uye" }
                });

            migrationBuilder.InsertData(
                table: "Takimlar",
                columns: new[] { "TakimId", "Durum", "FormaRengi", "LogoYolu", "TakimAdi", "TurnuvaId" },
                values: new object[,]
                {
                    { 1, 1, "Sarı - Lacivert", null, "Kadıköy Gücü SK", 1 },
                    { 2, 1, "Siyah - Beyaz", null, "Beşiktaş Kartalları", 1 },
                    { 3, 1, "Kırmızı - Beyaz", null, "Üsküdar Yıldızları", 1 },
                    { 4, 1, "Yeşil - Siyah", null, "Bakırköy Fırtınası", 1 }
                });

            migrationBuilder.InsertData(
                table: "Maclar",
                columns: new[] { "MacId", "DeplasmanSkor", "DeplasmanTakimId", "Durum", "EvSahibiSkor", "EvSahibiTakimId", "MacTarihi", "OynandiMi", "TurnuvaId" },
                values: new object[,]
                {
                    { 1, 2, 2, 1, 3, 1, new DateTime(2026, 9, 20, 18, 0, 0, 0, DateTimeKind.Unspecified), 1, 1 },
                    { 2, 1, 4, 1, 1, 3, new DateTime(2026, 9, 21, 19, 0, 0, 0, DateTimeKind.Unspecified), 1, 1 },
                    { 3, 0, 3, 1, 2, 1, new DateTime(2026, 9, 27, 17, 30, 0, 0, DateTimeKind.Unspecified), 1, 1 },
                    { 4, 1, 4, 1, 4, 2, new DateTime(2026, 9, 28, 20, 0, 0, 0, DateTimeKind.Unspecified), 1, 1 },
                    { 5, null, 1, 1, null, 4, new DateTime(2026, 10, 4, 18, 0, 0, 0, DateTimeKind.Unspecified), 0, 1 },
                    { 6, null, 3, 1, null, 2, new DateTime(2026, 10, 5, 19, 30, 0, 0, DateTimeKind.Unspecified), 0, 1 }
                });

            migrationBuilder.InsertData(
                table: "Oyuncular",
                columns: new[] { "OyuncuId", "Ad", "Durum", "FormaNo", "GolSayisi", "Mevki", "ResimYolu", "Soyad", "TakimId", "Yas" },
                values: new object[,]
                {
                    { 1, "Ahmet", 1, 9, 7, "Forvet", null, "Yılmaz", 1, 24 },
                    { 2, "Mert", 1, 10, 4, "Orta Saha", null, "Kaya", 1, 26 },
                    { 3, "Emre", 1, 1, 0, "Kaleci", null, "Demir", 1, 28 },
                    { 4, "Burak", 1, 11, 6, "Forvet", null, "Şahin", 2, 23 },
                    { 5, "Can", 1, 8, 3, "Orta Saha", null, "Öztürk", 2, 25 },
                    { 6, "Hakan", 0, 4, 1, "Defans", null, "Çelik", 2, 29 },
                    { 7, "Kerem", 1, 7, 5, "Forvet", null, "Arslan", 3, 22 },
                    { 8, "Yusuf", 1, 6, 2, "Orta Saha", null, "Aydın", 3, 27 },
                    { 9, "Serkan", 1, 5, 1, "Defans", null, "Koç", 3, 30 },
                    { 10, "Oğuz", 1, 9, 4, "Forvet", null, "Kurt", 4, 25 },
                    { 11, "Furkan", 1, 14, 2, "Orta Saha", null, "Özdemir", 4, 21 },
                    { 12, "Volkan", 1, 1, 0, "Kaleci", null, "Aksoy", 4, 27 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Maclar_DeplasmanTakimId",
                table: "Maclar",
                column: "DeplasmanTakimId");

            migrationBuilder.CreateIndex(
                name: "IX_Maclar_EvSahibiTakimId",
                table: "Maclar",
                column: "EvSahibiTakimId");

            migrationBuilder.CreateIndex(
                name: "IX_Maclar_TurnuvaId",
                table: "Maclar",
                column: "TurnuvaId");

            migrationBuilder.CreateIndex(
                name: "IX_Oyuncular_TakimId",
                table: "Oyuncular",
                column: "TakimId");

            migrationBuilder.CreateIndex(
                name: "IX_Takimlar_TurnuvaId",
                table: "Takimlar",
                column: "TurnuvaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Maclar");

            migrationBuilder.DropTable(
                name: "Oyuncular");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Takimlar");

            migrationBuilder.DropTable(
                name: "Turnuvalar");
        }
    }
}
