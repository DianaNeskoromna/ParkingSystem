using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkingApp.Migrations
{
    /// <inheritdoc />
    public partial class AddUserNameToSpotOccupancy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserName",
                table: "SpotOccupancies",
                type: "TEXT",
                nullable: true,
                defaultValue: "");
            
            migrationBuilder.Sql("UPDATE SpotOccupancies SET UserName = 'admin@local' WHERE UserName IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserName",
                table: "SpotOccupancies");
        }
    }
}
