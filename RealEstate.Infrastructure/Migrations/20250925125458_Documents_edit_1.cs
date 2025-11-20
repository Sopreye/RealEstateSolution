using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RealEstate.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Documents_edit_1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FilePath",
                table: "PropertyDocuments");

            migrationBuilder.DropColumn(
                name: "UploadedAt",
                table: "PropertyDocuments");

            migrationBuilder.RenameColumn(
                name: "DocumentNumber",
                table: "PropertyDocuments",
                newName: "Document");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Document",
                table: "PropertyDocuments",
                newName: "DocumentNumber");

            migrationBuilder.AddColumn<string>(
                name: "FilePath",
                table: "PropertyDocuments",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "UploadedAt",
                table: "PropertyDocuments",
                type: "timestamp with time zone",
                nullable: true);
        }
    }
}
