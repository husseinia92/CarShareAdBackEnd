using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarShareAd.Migrations
{
    /// <inheritdoc />
    public partial class IsEmailSent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsEmailSent",
                table: "AdvertisementLeads",
                type: "bit",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsEmailSent",
                table: "AdvertisementLeads");
        }
    }
}
