using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace My_Project.Migrations
{
    /// <inheritdoc />
    public partial class AddCertificateFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CertificateID",
                table: "Enrollments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CompletedDate",
                table: "Enrollments",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CertificateID",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "CompletedDate",
                table: "Enrollments");
        }
    }
}
