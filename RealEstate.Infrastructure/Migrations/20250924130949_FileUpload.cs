using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RealEstate.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FileUpload : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FileUrl",
                table: "PropertyDocuments",
                newName: "FilePath");

            migrationBuilder.AddColumn<DateTime>(
                name: "UploadedAt",
                table: "PropertyDocuments",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UploadedAt",
                table: "PropertyDocuments");

            migrationBuilder.RenameColumn(
                name: "FilePath",
                table: "PropertyDocuments",
                newName: "FileUrl");
        }
    }
}
