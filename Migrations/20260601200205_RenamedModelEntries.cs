using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace cSharp2022.Migrations
{
    public partial class RenamedModelEntries : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "title",
                table: "Recs",
                newName: "Title");

            migrationBuilder.RenameColumn(
                name: "length",
                table: "Recs",
                newName: "Length");

            migrationBuilder.RenameColumn(
                name: "fileName",
                table: "Recs",
                newName: "FileName");

            migrationBuilder.RenameColumn(
                name: "desc",
                table: "Recs",
                newName: "Desc");

            migrationBuilder.RenameColumn(
                name: "artist",
                table: "Recs",
                newName: "Artist");

            migrationBuilder.RenameColumn(
                name: "role",
                table: "Gears",
                newName: "Role");

            migrationBuilder.RenameColumn(
                name: "desc",
                table: "Gears",
                newName: "Desc");

            migrationBuilder.RenameColumn(
                name: "title",
                table: "Gears",
                newName: "Name");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Title",
                table: "Recs",
                newName: "title");

            migrationBuilder.RenameColumn(
                name: "Length",
                table: "Recs",
                newName: "length");

            migrationBuilder.RenameColumn(
                name: "FileName",
                table: "Recs",
                newName: "fileName");

            migrationBuilder.RenameColumn(
                name: "Desc",
                table: "Recs",
                newName: "desc");

            migrationBuilder.RenameColumn(
                name: "Artist",
                table: "Recs",
                newName: "artist");

            migrationBuilder.RenameColumn(
                name: "Role",
                table: "Gears",
                newName: "role");

            migrationBuilder.RenameColumn(
                name: "Desc",
                table: "Gears",
                newName: "desc");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Gears",
                newName: "title");
        }
    }
}
