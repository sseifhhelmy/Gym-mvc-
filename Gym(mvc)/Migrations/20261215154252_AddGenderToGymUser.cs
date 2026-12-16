using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gym_mvc_.Migrations
{
    /// <inheritdoc />
    public partial class AddGenderToGymUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Ginder",
                table: "Trainers",
                newName: "Gender");

            migrationBuilder.RenameColumn(
                name: "Ginder",
                table: "Members",
                newName: "Gender");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Gender",
                table: "Trainers",
                newName: "Ginder");

            migrationBuilder.RenameColumn(
                name: "Gender",
                table: "Members",
                newName: "Ginder");
        }
    }
}
