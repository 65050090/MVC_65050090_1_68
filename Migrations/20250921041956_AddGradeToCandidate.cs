using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mvc_65050090.Migrations
{
    /// <inheritdoc />
    public partial class AddGradeToCandidate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Grade",
                table: "Candidates",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Grade",
                table: "Candidates");
        }
    }
}
