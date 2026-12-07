using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyLeads.Identity.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddRegistrationFailureDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LastError",
                table: "RegistrationAttempts",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastFailedAtUtc",
                table: "RegistrationAttempts",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LastError",
                table: "RegistrationAttempts");

            migrationBuilder.DropColumn(
                name: "LastFailedAtUtc",
                table: "RegistrationAttempts");
        }
    }
}
