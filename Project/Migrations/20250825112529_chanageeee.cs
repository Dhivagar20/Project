using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Project.Migrations
{
    /// <inheritdoc />
    public partial class chanageeee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "date",
                table: "Docter");

            migrationBuilder.RenameColumn(
                name: "time",
                table: "Docter",
                newName: "timeslot");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "timeslot",
                table: "Docter",
                newName: "time");

            migrationBuilder.AddColumn<string>(
                name: "date",
                table: "Docter",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
