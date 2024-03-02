using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarShareAd.Migrations
{
    /// <inheritdoc />
    public partial class AdvertisementSettingnewcolumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DurationBetweenAdvertisements",
                table: "AdvertisementsSettings",
                newName: "DurationBetweenScreenBrightnessPercentageUpdateInSeconds");

            //migrationBuilder.AlterColumn<int>(
            //    name: "UniqueNumber",
            //    table: "Tablets",
            //    type: "int",
            //    nullable: false,
            //    oldClrType: typeof(int),
            //    oldType: "int")
            //    .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<int>(
                name: "DurationBetweenAdvertisementsDisplayStatisticsUpdateInSeconds",
                table: "AdvertisementsSettings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DurationBetweenAdvertisementsInSeconds",
                table: "AdvertisementsSettings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DurationBetweenAdvertisementsSyncInSeconds",
                table: "AdvertisementsSettings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DurationBetweenBatteryChargePercentageUpdateInSeconds",
                table: "AdvertisementsSettings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DurationBetweenGeolocationUpdateInSeconds",
                table: "AdvertisementsSettings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "FirstThresholdBatteryChargePercentageValue",
                table: "AdvertisementsSettings",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "SecondThresholdBatteryChargePercentageValue",
                table: "AdvertisementsSettings",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ThirdThresholdBatteryChargePercentageValue",
                table: "AdvertisementsSettings",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DurationBetweenAdvertisementsDisplayStatisticsUpdateInSeconds",
                table: "AdvertisementsSettings");

            migrationBuilder.DropColumn(
                name: "DurationBetweenAdvertisementsInSeconds",
                table: "AdvertisementsSettings");

            migrationBuilder.DropColumn(
                name: "DurationBetweenAdvertisementsSyncInSeconds",
                table: "AdvertisementsSettings");

            migrationBuilder.DropColumn(
                name: "DurationBetweenBatteryChargePercentageUpdateInSeconds",
                table: "AdvertisementsSettings");

            migrationBuilder.DropColumn(
                name: "DurationBetweenGeolocationUpdateInSeconds",
                table: "AdvertisementsSettings");

            migrationBuilder.DropColumn(
                name: "FirstThresholdBatteryChargePercentageValue",
                table: "AdvertisementsSettings");

            migrationBuilder.DropColumn(
                name: "SecondThresholdBatteryChargePercentageValue",
                table: "AdvertisementsSettings");

            migrationBuilder.DropColumn(
                name: "ThirdThresholdBatteryChargePercentageValue",
                table: "AdvertisementsSettings");

            migrationBuilder.RenameColumn(
                name: "DurationBetweenScreenBrightnessPercentageUpdateInSeconds",
                table: "AdvertisementsSettings",
                newName: "DurationBetweenAdvertisements");

            migrationBuilder.AlterColumn<int>(
                name: "UniqueNumber",
                table: "Tablets",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("SqlServer:Identity", "1, 1");
        }
    }
}
