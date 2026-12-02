using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KosMbakMerry.Migrations
{
    /// <inheritdoc />
    public partial class HapusKolomPembayaranPenghuni : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Pembayaran",
                table: "Penghuni");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Pembayaran",
                table: "Penghuni",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
