using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Project.Migrations
{
    /// <inheritdoc />
    public partial class @new : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AvailabilityScheduleTime",
                table: "Docter");

            migrationBuilder.AddColumn<bool>(
                name: "IsFree",
                table: "Docter",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsFree",
                table: "Docter");

            migrationBuilder.AddColumn<string>(
                name: "AvailabilityScheduleTime",
                table: "Docter",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
