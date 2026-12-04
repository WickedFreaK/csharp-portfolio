using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VocabularyDesk.Migrations
{
    /// <inheritdoc />
    public partial class InitialVocabulary : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Entries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Type = table.Column<int>(type: "INTEGER", nullable: false),
                    Lemma = table.Column<string>(type: "TEXT", nullable: false),
                    Meaning = table.Column<string>(type: "TEXT", nullable: false),
                    Gender = table.Column<int>(type: "INTEGER", nullable: true),
                    PreteriteErSieEs = table.Column<string>(type: "TEXT", nullable: true),
                    PerfectErSieEs = table.Column<string>(type: "TEXT", nullable: true),
                    Comparative = table.Column<string>(type: "TEXT", nullable: true),
                    Superlative = table.Column<string>(type: "TEXT", nullable: true),
                    Features = table.Column<string>(type: "TEXT", nullable: true),
                    Example = table.Column<string>(type: "TEXT", nullable: true),
                    Notes = table.Column<string>(type: "TEXT", nullable: true),
                    KnownByUser = table.Column<bool>(type: "INTEGER", nullable: true),
                    Plurals = table.Column<string>(type: "TEXT", nullable: true),
                    Present = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Entries", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Entries");
        }
    }
}
