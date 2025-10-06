using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Musteri_Bakiye_Seyri.Migrations
{
    /// <inheritdoc />
    public partial class Mig1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "musteris",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UNVAN = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_musteris", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "musteri_fatura_tables",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FATURA_TARIHI = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FATURA_TUTARI = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ODEME_TARIHI = table.Column<DateTime>(type: "datetime2", nullable: false),
                    musteri_ID = table.Column<int>(type: "int", nullable: true),
                    musteri_tanım_tableID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_musteri_fatura_tables", x => x.ID);
                    table.ForeignKey(
                        name: "FK_musteri_fatura_tables_musteris_musteri_tanım_tableID",
                        column: x => x.musteri_tanım_tableID,
                        principalTable: "musteris",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_musteri_fatura_tables_musteri_tanım_tableID",
                table: "musteri_fatura_tables",
                column: "musteri_tanım_tableID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "musteri_fatura_tables");

            migrationBuilder.DropTable(
                name: "musteris");
        }
    }
}
