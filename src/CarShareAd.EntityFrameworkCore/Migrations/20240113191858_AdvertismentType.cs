using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarShareAd.Migrations
{
    /// <inheritdoc />
    public partial class AdvertismentType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "Advertisements",
                newName: "AdvertiserId");

            migrationBuilder.RenameColumn(
                name: "CarShownCount",
                table: "Advertisements",
                newName: "AdvertismentType");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AdvertismentType",
                table: "Advertisements",
                newName: "CarShownCount");

            migrationBuilder.RenameColumn(
                name: "AdvertiserId",
                table: "Advertisements",
                newName: "UserId");
        }
    }
}
