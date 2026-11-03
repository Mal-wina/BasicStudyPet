using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BasicStudyPet.Migrations
{
    /// <inheritdoc />
    public partial class AchievementImgUrl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImgUrl",
                table: "achievements",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImgUrl",
                table: "achievements");
        }
    }
}
