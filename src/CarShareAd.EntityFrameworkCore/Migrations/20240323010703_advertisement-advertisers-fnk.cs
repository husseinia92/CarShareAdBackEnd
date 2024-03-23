using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarShareAd.Migrations
{
    /// <inheritdoc />
    public partial class advertisementadvertisersfnk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.CreateIndex(
                name: "IX_Advertisements_AdvertiserId",
                table: "Advertisements",
                column: "AdvertiserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Advertisements_Advertisers_AdvertiserId",
                table: "Advertisements",
                column: "AdvertiserId",
                principalTable: "Advertisers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Advertisements_Advertisers_AdvertiserId",
                table: "Advertisements");

            migrationBuilder.DropIndex(
                name: "IX_Advertisements_AdvertiserId",
                table: "Advertisements");
        }
    }
}
