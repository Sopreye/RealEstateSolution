using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RealEstate.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SplitEverything : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PropertyDocuments_Properties_PropertyId",
                table: "PropertyDocuments");

            migrationBuilder.DropForeignKey(
                name: "FK_PropertyMedias_Properties_PropertyId",
                table: "PropertyMedias");

            migrationBuilder.DropTable(
                name: "Properties");

            migrationBuilder.CreateTable(
                name: "BaseProperty",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Price = table.Column<decimal>(type: "numeric", nullable: false),
                    PropertyType = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    LandSizeSqm = table.Column<double>(type: "double precision", nullable: true),
                    City = table.Column<string>(type: "text", nullable: false),
                    State = table.Column<string>(type: "text", nullable: false),
                    Latitude = table.Column<double>(type: "double precision", nullable: false),
                    Longitude = table.Column<double>(type: "double precision", nullable: false),
                    HasRoadAccess = table.Column<bool>(type: "boolean", nullable: false),
                    HasWater = table.Column<bool>(type: "boolean", nullable: false),
                    HasElectricity = table.Column<bool>(type: "boolean", nullable: false),
                    IsApproved = table.Column<bool>(type: "boolean", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    AgentId = table.Column<Guid>(type: "uuid", nullable: false),
                    Discriminator = table.Column<string>(type: "character varying(34)", maxLength: 34, nullable: false),
                    Bedrooms = table.Column<int>(type: "integer", nullable: true),
                    Bathrooms = table.Column<int>(type: "integer", nullable: true),
                    Capacity = table.Column<int>(type: "integer", nullable: true),
                    Floors = table.Column<int>(type: "integer", nullable: true),
                    ZoningType = table.Column<string>(type: "text", nullable: true),
                    DevelopmentStatus = table.Column<string>(type: "text", nullable: true),
                    ResidentialProperty_Bedrooms = table.Column<int>(type: "integer", nullable: true),
                    ResidentialProperty_Bathrooms = table.Column<int>(type: "integer", nullable: true),
                    SpecialUseProperty_Bedrooms = table.Column<int>(type: "integer", nullable: true),
                    SpecialUseProperty_Bathrooms = table.Column<int>(type: "integer", nullable: true),
                    MinimumStay = table.Column<int>(type: "integer", nullable: true),
                    Amenities = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BaseProperty", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_PropertyDocuments_BaseProperty_PropertyId",
                table: "PropertyDocuments",
                column: "PropertyId",
                principalTable: "BaseProperty",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PropertyMedias_BaseProperty_PropertyId",
                table: "PropertyMedias",
                column: "PropertyId",
                principalTable: "BaseProperty",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PropertyDocuments_BaseProperty_PropertyId",
                table: "PropertyDocuments");

            migrationBuilder.DropForeignKey(
                name: "FK_PropertyMedias_BaseProperty_PropertyId",
                table: "PropertyMedias");

            migrationBuilder.DropTable(
                name: "BaseProperty");

            migrationBuilder.CreateTable(
                name: "Properties",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Bathrooms = table.Column<int>(type: "integer", nullable: true),
                    Bedrooms = table.Column<int>(type: "integer", nullable: true),
                    City = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    HasElectricity = table.Column<bool>(type: "boolean", nullable: false),
                    HasRoadAccess = table.Column<bool>(type: "boolean", nullable: false),
                    HasWater = table.Column<bool>(type: "boolean", nullable: false),
                    IsApproved = table.Column<bool>(type: "boolean", nullable: false),
                    LandSizeSqm = table.Column<double>(type: "double precision", nullable: true),
                    Latitude = table.Column<double>(type: "double precision", nullable: false),
                    Longitude = table.Column<double>(type: "double precision", nullable: false),
                    OwnerId = table.Column<string>(type: "text", nullable: false),
                    Price = table.Column<decimal>(type: "numeric", nullable: false),
                    PropertyType = table.Column<string>(type: "text", nullable: false),
                    State = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Properties", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_PropertyDocuments_Properties_PropertyId",
                table: "PropertyDocuments",
                column: "PropertyId",
                principalTable: "Properties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PropertyMedias_Properties_PropertyId",
                table: "PropertyMedias",
                column: "PropertyId",
                principalTable: "Properties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
