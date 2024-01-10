using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarShareAd.Migrations
{
    /// <inheritdoc />
    public partial class CompositeTableTabletAdvertisment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AdvertisementTablet",
                columns: table => new
                {
                    AdvertisementsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TabletsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdvertisementTablet", x => new { x.AdvertisementsId, x.TabletsId });
                    table.ForeignKey(
                        name: "FK_AdvertisementTablet_Advertisements_AdvertisementsId",
                        column: x => x.AdvertisementsId,
                        principalTable: "Advertisements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AdvertisementTablet_Tablets_TabletsId",
                        column: x => x.TabletsId,
                        principalTable: "Tablets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AdvertisementTablet_TabletsId",
                table: "AdvertisementTablet",
                column: "TabletsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdvertisementTablet");
        }
    }
}
