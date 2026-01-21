using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WypozyczalniaGier.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddDaysToRental : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DurationDays",
                table: "Rentals",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DurationDays",
                table: "Rentals");
        }
    }
}
