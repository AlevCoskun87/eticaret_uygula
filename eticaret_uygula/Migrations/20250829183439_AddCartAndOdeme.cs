using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace eticaret_uygula.Migrations
{
    public partial class AddCartAndOdeme : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Durum",
                table: "Odemeler");

            migrationBuilder.DropColumn(
                name: "KullaniciId",
                table: "Odemeler");

            migrationBuilder.RenameColumn(
                name: "Tutar",
                table: "Odemeler",
                newName: "Toplam");

            migrationBuilder.RenameColumn(
                name: "OdemeYontemi",
                table: "Odemeler",
                newName: "UserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "Odemeler",
                newName: "OdemeYontemi");

            migrationBuilder.RenameColumn(
                name: "Toplam",
                table: "Odemeler",
                newName: "Tutar");

            migrationBuilder.AddColumn<string>(
                name: "Durum",
                table: "Odemeler",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "KullaniciId",
                table: "Odemeler",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
