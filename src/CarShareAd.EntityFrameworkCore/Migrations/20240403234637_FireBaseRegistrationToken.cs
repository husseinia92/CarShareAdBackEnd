using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarShareAd.Migrations
{
    /// <inheritdoc />
    public partial class FireBaseRegistrationToken : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FireBaseRegistrationToken",
                table: "Tablets",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FireBaseRegistrationToken",
                table: "Tablets");
        }
    }
}
