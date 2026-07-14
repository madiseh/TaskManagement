using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TaskManagement.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tasks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Title = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    DueDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Priority = table.Column<int>(type: "INTEGER", nullable: false),
                    IsCompleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tasks", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "CreatedAt", "Description", "DueDate", "IsCompleted", "Priority", "Title" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000001"), new DateTime(2026, 7, 13, 0, 0, 0, 0, DateTimeKind.Utc), "Seeded task number 1", new DateTime(2026, 7, 15, 0, 0, 0, 0, DateTimeKind.Utc), true, 1, "Sample task 1" },
                    { new Guid("00000000-0000-0000-0000-000000000002"), new DateTime(2026, 7, 12, 0, 0, 0, 0, DateTimeKind.Utc), "Seeded task number 2", new DateTime(2026, 7, 16, 0, 0, 0, 0, DateTimeKind.Utc), true, 2, "Sample task 2" },
                    { new Guid("00000000-0000-0000-0000-000000000003"), new DateTime(2026, 7, 11, 0, 0, 0, 0, DateTimeKind.Utc), "Seeded task number 3", new DateTime(2026, 7, 17, 0, 0, 0, 0, DateTimeKind.Utc), true, 3, "Sample task 3" },
                    { new Guid("00000000-0000-0000-0000-000000000004"), new DateTime(2026, 7, 10, 0, 0, 0, 0, DateTimeKind.Utc), "Seeded task number 4", new DateTime(2026, 7, 18, 0, 0, 0, 0, DateTimeKind.Utc), false, 4, "Sample task 4" },
                    { new Guid("00000000-0000-0000-0000-000000000005"), new DateTime(2026, 7, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Seeded task number 5", new DateTime(2026, 7, 19, 0, 0, 0, 0, DateTimeKind.Utc), false, 1, "Sample task 5" },
                    { new Guid("00000000-0000-0000-0000-000000000006"), new DateTime(2026, 7, 8, 0, 0, 0, 0, DateTimeKind.Utc), "Seeded task number 6", new DateTime(2026, 7, 20, 0, 0, 0, 0, DateTimeKind.Utc), false, 2, "Sample task 6" },
                    { new Guid("00000000-0000-0000-0000-000000000007"), new DateTime(2026, 7, 7, 0, 0, 0, 0, DateTimeKind.Utc), "Seeded task number 7", new DateTime(2026, 7, 21, 0, 0, 0, 0, DateTimeKind.Utc), false, 3, "Sample task 7" },
                    { new Guid("00000000-0000-0000-0000-000000000008"), new DateTime(2026, 7, 6, 0, 0, 0, 0, DateTimeKind.Utc), "Seeded task number 8", new DateTime(2026, 7, 22, 0, 0, 0, 0, DateTimeKind.Utc), false, 4, "Sample task 8" },
                    { new Guid("00000000-0000-0000-0000-000000000009"), new DateTime(2026, 7, 5, 0, 0, 0, 0, DateTimeKind.Utc), "Seeded task number 9", new DateTime(2026, 7, 23, 0, 0, 0, 0, DateTimeKind.Utc), false, 1, "Sample task 9" },
                    { new Guid("00000000-0000-0000-0000-000000000010"), new DateTime(2026, 7, 4, 0, 0, 0, 0, DateTimeKind.Utc), "Seeded task number 10", new DateTime(2026, 7, 24, 0, 0, 0, 0, DateTimeKind.Utc), false, 2, "Sample task 10" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_IsCompleted_DueDate",
                table: "Tasks",
                columns: new[] { "IsCompleted", "DueDate" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tasks");
        }
    }
}
