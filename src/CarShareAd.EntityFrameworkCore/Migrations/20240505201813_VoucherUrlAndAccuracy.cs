using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarShareAd.Migrations
{
    /// <inheritdoc />
    public partial class VoucherUrlAndAccuracy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Accuracy",
                table: "VehicleGeolocations",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "LeadUrl",
                table: "AdvertisementsSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VoucherUrl",
                table: "AdvertisementsSettings",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Accuracy",
                table: "VehicleGeolocations");

            migrationBuilder.DropColumn(
                name: "LeadUrl",
                table: "AdvertisementsSettings");

            migrationBuilder.DropColumn(
                name: "VoucherUrl",
                table: "AdvertisementsSettings");
        }
    }
}
