using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace QuizMaster.Core.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Quizzes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    Category = table.Column<string>(type: "TEXT", nullable: false),
                    IsPublished = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quizzes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PlayerScores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PlayerName = table.Column<string>(type: "TEXT", nullable: false),
                    Score = table.Column<int>(type: "INTEGER", nullable: false),
                    TimeTaken = table.Column<int>(type: "INTEGER", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    QuizId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayerScores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlayerScores_Quizzes_QuizId",
                        column: x => x.QuizId,
                        principalTable: "Quizzes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Questions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Text = table.Column<string>(type: "TEXT", nullable: false),
                    Type = table.Column<int>(type: "INTEGER", nullable: false),
                    Points = table.Column<int>(type: "INTEGER", nullable: false),
                    Order = table.Column<int>(type: "INTEGER", nullable: false),
                    QuizId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Questions_Quizzes_QuizId",
                        column: x => x.QuizId,
                        principalTable: "Quizzes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Answers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Text = table.Column<string>(type: "TEXT", nullable: false),
                    IsCorrect = table.Column<bool>(type: "INTEGER", nullable: false),
                    Order = table.Column<int>(type: "INTEGER", nullable: false),
                    QuestionId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Answers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Answers_Questions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "Questions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Quizzes",
                columns: new[] { "Id", "Category", "CreatedAt", "Description", "IsPublished", "Title" },
                values: new object[,]
                {
                    { 1, "General", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Test your general knowledge!", true, "General Knowledge" },
                    { 2, "History", new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "How well do you know history?", true, "History 101" },
                    { 3, "Math", new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Put your math skills to the test!", true, "Math Challenge" }
                });

            migrationBuilder.InsertData(
                table: "PlayerScores",
                columns: new[] { "Id", "CompletedAt", "PlayerName", "QuizId", "Score", "TimeTaken" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Alice", 1, 30, 45 },
                    { 2, new DateTime(2025, 2, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Bob", 1, 20, 60 },
                    { 3, new DateTime(2025, 2, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Charlie", 2, 30, 38 },
                    { 4, new DateTime(2025, 2, 4, 0, 0, 0, 0, DateTimeKind.Utc), "Diana", 2, 10, 90 },
                    { 5, new DateTime(2025, 2, 5, 0, 0, 0, 0, DateTimeKind.Utc), "Eve", 3, 20, 55 }
                });

            migrationBuilder.InsertData(
                table: "Questions",
                columns: new[] { "Id", "Order", "Points", "QuizId", "Text", "Type" },
                values: new object[,]
                {
                    { 1, 1, 10, 1, "What is the capital of France?", 0 },
                    { 2, 2, 10, 1, "The Earth is flat.", 1 },
                    { 3, 3, 10, 1, "Which planet is known as the Red Planet?", 0 },
                    { 4, 1, 10, 2, "In which year did World War II end?", 0 },
                    { 5, 2, 10, 2, "The Great Wall of China is visible from space.", 1 },
                    { 6, 3, 10, 2, "Who was the first President of the United States?", 0 },
                    { 7, 1, 10, 3, "What is 15 × 7?", 0 },
                    { 8, 2, 10, 3, "The square root of 144 is 12.", 1 }
                });

            migrationBuilder.InsertData(
                table: "Answers",
                columns: new[] { "Id", "IsCorrect", "Order", "QuestionId", "Text" },
                values: new object[,]
                {
                    { 1, false, 1, 1, "London" },
                    { 2, true, 2, 1, "Paris" },
                    { 3, false, 3, 1, "Berlin" },
                    { 4, false, 1, 2, "True" },
                    { 5, true, 2, 2, "False" },
                    { 6, false, 1, 3, "Venus" },
                    { 7, true, 2, 3, "Mars" },
                    { 8, false, 3, 3, "Jupiter" },
                    { 9, false, 1, 4, "1943" },
                    { 10, true, 2, 4, "1945" },
                    { 11, false, 3, 4, "1950" },
                    { 12, false, 1, 5, "True" },
                    { 13, true, 2, 5, "False" },
                    { 14, false, 1, 6, "Thomas Jefferson" },
                    { 15, true, 2, 6, "George Washington" },
                    { 16, false, 3, 6, "Abraham Lincoln" },
                    { 17, false, 1, 7, "95" },
                    { 18, true, 2, 7, "105" },
                    { 19, false, 3, 7, "115" },
                    { 20, true, 1, 8, "True" },
                    { 21, false, 2, 8, "False" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Answers_QuestionId",
                table: "Answers",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_PlayerScores_QuizId",
                table: "PlayerScores",
                column: "QuizId");

            migrationBuilder.CreateIndex(
                name: "IX_Questions_QuizId",
                table: "Questions",
                column: "QuizId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Answers");

            migrationBuilder.DropTable(
                name: "PlayerScores");

            migrationBuilder.DropTable(
                name: "Questions");

            migrationBuilder.DropTable(
                name: "Quizzes");
        }
    }
}
