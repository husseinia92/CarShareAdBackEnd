using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarShareAd.Migrations
{
    /// <inheritdoc />
    public partial class lockmode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LockModeDate",
                table: "Tablets",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "LockModeStatus",
                table: "Tablets",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LockModeDate",
                table: "Tablets");

            migrationBuilder.DropColumn(
                name: "LockModeStatus",
                table: "Tablets");
        }
    }
}
