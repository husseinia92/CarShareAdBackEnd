using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarShareAd.Migrations
{
    /// <inheritdoc />
    public partial class Advertisers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VehicleGeolocations_Vehicles_VehicleId",
                table: "VehicleGeolocations");

            migrationBuilder.AddColumn<Guid>(
                name: "AdvertiserId",
                table: "AbpUsers",
                type: "uniqueidentifier",
                nullable: true,
                defaultValue: null);

            migrationBuilder.CreateTable(
                name: "Advertisers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CommercialNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LineOfBusiness = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Advertisers", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AbpUsers_AdvertiserId",
                table: "AbpUsers",
                column: "AdvertiserId");

            migrationBuilder.AddForeignKey(
                name: "FK_AbpUsers_Advertisers_AdvertiserId",
                table: "AbpUsers",
                column: "AdvertiserId",
                principalTable: "Advertisers",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleGeolocations_Vehicles_VehicleId",
                table: "VehicleGeolocations",
                column: "VehicleId",
                principalTable: "Vehicles",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AbpUsers_Advertisers_AdvertiserId",
                table: "AbpUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleGeolocations_Vehicles_VehicleId",
                table: "VehicleGeolocations");

            migrationBuilder.DropTable(
                name: "Advertisers");

            migrationBuilder.DropIndex(
                name: "IX_AbpUsers_AdvertiserId",
                table: "AbpUsers");

            migrationBuilder.DropColumn(
                name: "AdvertiserId",
                table: "AbpUsers");

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleGeolocations_Vehicles_VehicleId",
                table: "VehicleGeolocations",
                column: "VehicleId",
                principalTable: "Vehicles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
