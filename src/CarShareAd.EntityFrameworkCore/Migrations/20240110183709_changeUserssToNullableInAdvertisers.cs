using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarShareAd.Migrations
{
    /// <inheritdoc />
    public partial class changeUserssToNullableInAdvertisers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AbpUsers_Advertisers_AdvertiserId",
                table: "AbpUsers");

            migrationBuilder.AlterColumn<Guid>(
                name: "AdvertiserId",
                table: "AbpUsers",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddForeignKey(
                name: "FK_AbpUsers_Advertisers_AdvertiserId",
                table: "AbpUsers",
                column: "AdvertiserId",
                principalTable: "Advertisers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AbpUsers_Advertisers_AdvertiserId",
                table: "AbpUsers");

            migrationBuilder.AlterColumn<Guid>(
                name: "AdvertiserId",
                table: "AbpUsers",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpUsers_Advertisers_AdvertiserId",
                table: "AbpUsers",
                column: "AdvertiserId",
                principalTable: "Advertisers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
