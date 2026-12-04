using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IssueDesk.Migrations
{
    /// <inheritdoc />
    public partial class AddAiSuggestion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AiIssueAnalysisJson",
                table: "Issues",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AiIssueAnalysisJson",
                table: "Issues");
        }
    }
}
