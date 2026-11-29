using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KosMbakMerry.Migrations
{
    /// <inheritdoc />
    public partial class TambahPembayaranDanTanggalKeluar : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "TanggalKeluar",
                table: "Penghuni",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Pembayaran",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    PenghuniId = table.Column<int>(type: "int", nullable: false),
                    Periode = table.Column<string>(type: "varchar(7)", maxLength: 7, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TanggalBayar = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Jumlah = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pembayaran", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pembayaran_Penghuni_PenghuniId",
                        column: x => x.PenghuniId,
                        principalTable: "Penghuni",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Pembayaran_PenghuniId",
                table: "Pembayaran",
                column: "PenghuniId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Pembayaran");

            migrationBuilder.DropColumn(
                name: "TanggalKeluar",
                table: "Penghuni");
        }
    }
}
