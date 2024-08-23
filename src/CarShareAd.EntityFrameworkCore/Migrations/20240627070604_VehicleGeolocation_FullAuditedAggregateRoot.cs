using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarShareAd.Migrations
{
    /// <inheritdoc />
    public partial class VehicleGeolocation_FullAuditedAggregateRoot : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreationTime",
                table: "VehicleGeolocations",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatorId",
                table: "VehicleGeolocations",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeleterId",
                table: "VehicleGeolocations",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "VehicleGeolocations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "VehicleGeolocations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModificationTime",
                table: "VehicleGeolocations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifierId",
                table: "VehicleGeolocations",
                type: "uniqueidentifier",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreationTime",
                table: "VehicleGeolocations");

            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "VehicleGeolocations");

            migrationBuilder.DropColumn(
                name: "DeleterId",
                table: "VehicleGeolocations");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "VehicleGeolocations");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "VehicleGeolocations");

            migrationBuilder.DropColumn(
                name: "LastModificationTime",
                table: "VehicleGeolocations");

            migrationBuilder.DropColumn(
                name: "LastModifierId",
                table: "VehicleGeolocations");
        }
    }
}
