using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyLeads.Identity.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddRegistrationType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "RegistrationAttempts",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Type",
                table: "RegistrationAttempts");
        }
    }
}
