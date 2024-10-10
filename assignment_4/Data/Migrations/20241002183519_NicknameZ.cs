using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace assignment_4.Data.Migrations
{
    /// <inheritdoc />
    public partial class NicknameZ : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Nickname",
                table: "BlogPosts",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Nickname",
                table: "BlogPosts");
        }
    }
}
