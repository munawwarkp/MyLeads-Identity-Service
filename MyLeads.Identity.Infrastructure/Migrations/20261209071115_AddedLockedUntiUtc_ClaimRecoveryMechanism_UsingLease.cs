using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyLeads.Identity.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddedLockedUntiUtc_ClaimRecoveryMechanism_UsingLease : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LockedUntilUtc",
                table: "InboxMessages",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LockedUntilUtc",
                table: "InboxMessages");
        }
    }
}
