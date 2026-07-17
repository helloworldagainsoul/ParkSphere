using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NationalParkAPIjgd.Migrations
{
    /// <inheritdoc />
    public partial class AddPictureUrl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PictureUrl",
                table: "NationalParks",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PictureUrl",
                table: "NationalParks");
        }
    }
}
