using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Project.Migrations
{
    /// <inheritdoc />
    public partial class chanageee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "timeslot",
                table: "Docter");

            migrationBuilder.RenameColumn(
                name: "AvailabilitySchedule",
                table: "Docter",
                newName: "AvailabilityScheduleTime");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AvailabilityScheduleTime",
                table: "Docter",
                newName: "AvailabilitySchedule");

            migrationBuilder.AddColumn<string>(
                name: "timeslot",
                table: "Docter",
                type: "nvarchar(max)",
                rowVersion: true,
                nullable: false,
                defaultValue: "");
        }
    }
}
