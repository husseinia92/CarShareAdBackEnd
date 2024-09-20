using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarShareAd.Migrations
{
    /// <inheritdoc />
    public partial class emailsnotify : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsStartEmailSent",
                table: "Advertisements",
                newName: "NotifyStart");

            migrationBuilder.RenameColumn(
                name: "IsFinishEmailSent",
                table: "Advertisements",
                newName: "NotifyEnd");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "NotifyStart",
                table: "Advertisements",
                newName: "IsStartEmailSent");

            migrationBuilder.RenameColumn(
                name: "NotifyEnd",
                table: "Advertisements",
                newName: "IsFinishEmailSent");
        }
    }
}
