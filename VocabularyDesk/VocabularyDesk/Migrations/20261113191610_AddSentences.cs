using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VocabularyDesk.Migrations
{
    /// <inheritdoc />
    public partial class AddSentences : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Sentences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Text = table.Column<string>(type: "TEXT", nullable: false),
                    Translation = table.Column<string>(type: "TEXT", nullable: true),
                    Notes = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sentences", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EntrySentence",
                columns: table => new
                {
                    SentenceId = table.Column<int>(type: "INTEGER", nullable: false),
                    VocabularyEntriesId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntrySentence", x => new { x.SentenceId, x.VocabularyEntriesId });
                    table.ForeignKey(
                        name: "FK_EntrySentence_Entries_VocabularyEntriesId",
                        column: x => x.VocabularyEntriesId,
                        principalTable: "Entries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EntrySentence_Sentences_SentenceId",
                        column: x => x.SentenceId,
                        principalTable: "Sentences",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EntrySentence_VocabularyEntriesId",
                table: "EntrySentence",
                column: "VocabularyEntriesId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EntrySentence");

            migrationBuilder.DropTable(
                name: "Sentences");
        }
    }
}
