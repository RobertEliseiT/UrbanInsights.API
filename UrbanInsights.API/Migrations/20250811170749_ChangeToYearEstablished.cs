using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UrbanInsights.API.Migrations
{
    /// <inheritdoc />
    public partial class ChangeToYearEstablished : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateEstablished",
                table: "Cities");

            migrationBuilder.AddColumn<int>(
                name: "YearEstablished",
                table: "Cities",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "YearEstablished",
                table: "Cities");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateEstablished",
                table: "Cities",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
