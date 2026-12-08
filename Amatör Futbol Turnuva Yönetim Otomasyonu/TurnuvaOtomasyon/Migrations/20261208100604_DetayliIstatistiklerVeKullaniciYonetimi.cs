using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TurnuvaOtomasyon.Migrations
{
    /// <inheritdoc />
    public partial class DetayliIstatistiklerVeKullaniciYonetimi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AsistSayisi",
                table: "Oyuncular",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "MacPerformanslar",
                columns: table => new
                {
                    MacPerformansId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    MacId = table.Column<int>(type: "INTEGER", nullable: false),
                    OyuncuId = table.Column<int>(type: "INTEGER", nullable: false),
                    Gol = table.Column<int>(type: "INTEGER", nullable: false),
                    Asist = table.Column<int>(type: "INTEGER", nullable: false),
                    Reyting = table.Column<double>(type: "REAL", nullable: false),
                    SariKart = table.Column<int>(type: "INTEGER", nullable: false),
                    KirmiziKart = table.Column<int>(type: "INTEGER", nullable: false),
                    Durum = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MacPerformanslar", x => x.MacPerformansId);
                    table.ForeignKey(
                        name: "FK_MacPerformanslar_Maclar_MacId",
                        column: x => x.MacId,
                        principalTable: "Maclar",
                        principalColumn: "MacId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MacPerformanslar_Oyuncular_OyuncuId",
                        column: x => x.OyuncuId,
                        principalTable: "Oyuncular",
                        principalColumn: "OyuncuId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "MacPerformanslar",
                columns: new[] { "MacPerformansId", "Asist", "Durum", "Gol", "KirmiziKart", "MacId", "OyuncuId", "Reyting", "SariKart" },
                values: new object[,]
                {
                    { 1, 1, 1, 2, 0, 1, 1, 9.0999999999999996, 0 },
                    { 2, 2, 1, 1, 0, 1, 2, 8.4000000000000004, 1 },
                    { 3, 0, 1, 0, 0, 1, 3, 7.2000000000000002, 0 },
                    { 4, 0, 1, 2, 0, 1, 4, 8.5, 0 },
                    { 5, 2, 1, 0, 0, 1, 5, 7.7999999999999998, 1 },
                    { 6, 0, 1, 0, 1, 1, 6, 6.0999999999999996, 2 },
                    { 7, 0, 1, 1, 0, 2, 7, 8.0, 0 },
                    { 8, 1, 1, 0, 0, 2, 8, 7.5, 1 },
                    { 9, 0, 1, 0, 0, 2, 9, 7.2999999999999998, 0 },
                    { 10, 0, 1, 1, 0, 2, 10, 7.9000000000000004, 0 },
                    { 11, 1, 1, 0, 0, 2, 11, 7.4000000000000004, 0 },
                    { 12, 0, 1, 0, 0, 2, 12, 7.5999999999999996, 0 },
                    { 13, 1, 1, 1, 0, 3, 1, 8.6999999999999993, 0 },
                    { 14, 1, 1, 1, 0, 3, 2, 8.1999999999999993, 0 },
                    { 15, 0, 1, 0, 0, 3, 3, 8.0, 0 },
                    { 16, 0, 1, 0, 0, 3, 7, 6.5999999999999996, 1 },
                    { 17, 0, 1, 0, 0, 3, 8, 6.7999999999999998, 0 },
                    { 18, 0, 1, 0, 0, 3, 9, 6.5, 1 },
                    { 19, 1, 1, 3, 0, 4, 4, 9.5, 0 },
                    { 20, 2, 1, 1, 0, 4, 5, 8.8000000000000007, 0 },
                    { 21, 0, 1, 1, 0, 4, 10, 7.0999999999999996, 1 },
                    { 22, 1, 1, 0, 0, 4, 11, 6.9000000000000004, 0 },
                    { 23, 0, 1, 0, 0, 4, 12, 6.2000000000000002, 0 }
                });

            migrationBuilder.UpdateData(
                table: "Oyuncular",
                keyColumn: "OyuncuId",
                keyValue: 1,
                columns: new[] { "AsistSayisi", "GolSayisi", "Mevki" },
                values: new object[] { 2, 3, "Santrafor (SNT)" });

            migrationBuilder.UpdateData(
                table: "Oyuncular",
                keyColumn: "OyuncuId",
                keyValue: 2,
                columns: new[] { "AsistSayisi", "GolSayisi", "Mevki" },
                values: new object[] { 3, 2, "Ofansif Orta Saha (MOO)" });

            migrationBuilder.UpdateData(
                table: "Oyuncular",
                keyColumn: "OyuncuId",
                keyValue: 3,
                columns: new[] { "AsistSayisi", "Mevki" },
                values: new object[] { 0, "Kaleci (KL)" });

            migrationBuilder.UpdateData(
                table: "Oyuncular",
                keyColumn: "OyuncuId",
                keyValue: 4,
                columns: new[] { "AsistSayisi", "GolSayisi", "Mevki" },
                values: new object[] { 1, 5, "Sağ Kanat (SĞK)" });

            migrationBuilder.UpdateData(
                table: "Oyuncular",
                keyColumn: "OyuncuId",
                keyValue: 5,
                columns: new[] { "AsistSayisi", "GolSayisi", "Mevki" },
                values: new object[] { 4, 1, "Merkez Orta Saha (MO)" });

            migrationBuilder.UpdateData(
                table: "Oyuncular",
                keyColumn: "OyuncuId",
                keyValue: 6,
                columns: new[] { "AsistSayisi", "GolSayisi", "Mevki" },
                values: new object[] { 0, 0, "Stoper (STP)" });

            migrationBuilder.UpdateData(
                table: "Oyuncular",
                keyColumn: "OyuncuId",
                keyValue: 7,
                columns: new[] { "AsistSayisi", "GolSayisi", "Mevki" },
                values: new object[] { 0, 1, "Sol Kanat (SLK)" });

            migrationBuilder.UpdateData(
                table: "Oyuncular",
                keyColumn: "OyuncuId",
                keyValue: 8,
                columns: new[] { "AsistSayisi", "GolSayisi", "Mevki" },
                values: new object[] { 1, 0, "Ön Libero (MDO)" });

            migrationBuilder.UpdateData(
                table: "Oyuncular",
                keyColumn: "OyuncuId",
                keyValue: 9,
                columns: new[] { "AsistSayisi", "FormaNo", "GolSayisi", "Mevki" },
                values: new object[] { 0, 2, 0, "Sağ Bek (SĞB)" });

            migrationBuilder.UpdateData(
                table: "Oyuncular",
                keyColumn: "OyuncuId",
                keyValue: 10,
                columns: new[] { "AsistSayisi", "GolSayisi", "Mevki" },
                values: new object[] { 0, 2, "Santrafor (SNT)" });

            migrationBuilder.UpdateData(
                table: "Oyuncular",
                keyColumn: "OyuncuId",
                keyValue: 11,
                columns: new[] { "AsistSayisi", "FormaNo", "GolSayisi", "Mevki" },
                values: new object[] { 2, 3, 0, "Sol Bek (SLB)" });

            migrationBuilder.UpdateData(
                table: "Oyuncular",
                keyColumn: "OyuncuId",
                keyValue: 12,
                columns: new[] { "AsistSayisi", "Mevki" },
                values: new object[] { 0, "Kaleci (KL)" });

            migrationBuilder.CreateIndex(
                name: "IX_MacPerformanslar_MacId",
                table: "MacPerformanslar",
                column: "MacId");

            migrationBuilder.CreateIndex(
                name: "IX_MacPerformanslar_OyuncuId",
                table: "MacPerformanslar",
                column: "OyuncuId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MacPerformanslar");

            migrationBuilder.DropColumn(
                name: "AsistSayisi",
                table: "Oyuncular");

            migrationBuilder.UpdateData(
                table: "Oyuncular",
                keyColumn: "OyuncuId",
                keyValue: 1,
                columns: new[] { "GolSayisi", "Mevki" },
                values: new object[] { 7, "Forvet" });

            migrationBuilder.UpdateData(
                table: "Oyuncular",
                keyColumn: "OyuncuId",
                keyValue: 2,
                columns: new[] { "GolSayisi", "Mevki" },
                values: new object[] { 4, "Orta Saha" });

            migrationBuilder.UpdateData(
                table: "Oyuncular",
                keyColumn: "OyuncuId",
                keyValue: 3,
                column: "Mevki",
                value: "Kaleci");

            migrationBuilder.UpdateData(
                table: "Oyuncular",
                keyColumn: "OyuncuId",
                keyValue: 4,
                columns: new[] { "GolSayisi", "Mevki" },
                values: new object[] { 6, "Forvet" });

            migrationBuilder.UpdateData(
                table: "Oyuncular",
                keyColumn: "OyuncuId",
                keyValue: 5,
                columns: new[] { "GolSayisi", "Mevki" },
                values: new object[] { 3, "Orta Saha" });

            migrationBuilder.UpdateData(
                table: "Oyuncular",
                keyColumn: "OyuncuId",
                keyValue: 6,
                columns: new[] { "GolSayisi", "Mevki" },
                values: new object[] { 1, "Defans" });

            migrationBuilder.UpdateData(
                table: "Oyuncular",
                keyColumn: "OyuncuId",
                keyValue: 7,
                columns: new[] { "GolSayisi", "Mevki" },
                values: new object[] { 5, "Forvet" });

            migrationBuilder.UpdateData(
                table: "Oyuncular",
                keyColumn: "OyuncuId",
                keyValue: 8,
                columns: new[] { "GolSayisi", "Mevki" },
                values: new object[] { 2, "Orta Saha" });

            migrationBuilder.UpdateData(
                table: "Oyuncular",
                keyColumn: "OyuncuId",
                keyValue: 9,
                columns: new[] { "FormaNo", "GolSayisi", "Mevki" },
                values: new object[] { 5, 1, "Defans" });

            migrationBuilder.UpdateData(
                table: "Oyuncular",
                keyColumn: "OyuncuId",
                keyValue: 10,
                columns: new[] { "GolSayisi", "Mevki" },
                values: new object[] { 4, "Forvet" });

            migrationBuilder.UpdateData(
                table: "Oyuncular",
                keyColumn: "OyuncuId",
                keyValue: 11,
                columns: new[] { "FormaNo", "GolSayisi", "Mevki" },
                values: new object[] { 14, 2, "Orta Saha" });

            migrationBuilder.UpdateData(
                table: "Oyuncular",
                keyColumn: "OyuncuId",
                keyValue: 12,
                column: "Mevki",
                value: "Kaleci");
        }
    }
}
