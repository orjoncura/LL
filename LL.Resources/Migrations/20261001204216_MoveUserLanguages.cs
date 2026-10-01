using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LL.Resources.Migrations
{
    /// <inheritdoc />
    public partial class MoveUserLanguages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Courses_Languages_LanguageFromId",
                table: "Courses");

            migrationBuilder.DropForeignKey(
                name: "FK_Courses_Languages_LanguageToId",
                table: "Courses");

            migrationBuilder.DropForeignKey(
                name: "FK_Words_Languages_LanguageId",
                table: "Words");

            migrationBuilder.DropForeignKey(
                name: "FK_UserLogs_Languages_LanguageFromId",
                table: "UserLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_UserLogs_Languages_LanguageToId",
                table: "UserLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Languages_LanguageFromId",
                table: "Users");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Languages_LanguageToId",
                table: "Users");

            migrationBuilder.Sql("""
                UPDATE "Languages" SET "Id" = "Id" + 1000 WHERE "Id" IN (1, 2, 3);
                UPDATE "Users" SET "LanguageFromId" = "LanguageFromId" + 1000 WHERE "LanguageFromId" IN (1, 2, 3);
                UPDATE "Users" SET "LanguageToId" = "LanguageToId" + 1000 WHERE "LanguageToId" IN (1, 2, 3);
                UPDATE "UserLogs" SET "LanguageFromId" = "LanguageFromId" + 1000 WHERE "LanguageFromId" IN (1, 2, 3);
                UPDATE "UserLogs" SET "LanguageToId" = "LanguageToId" + 1000 WHERE "LanguageToId" IN (1, 2, 3);
                UPDATE "Courses" SET "LanguageFromId" = "LanguageFromId" + 1000 WHERE "LanguageFromId" IN (1, 2, 3);
                UPDATE "Courses" SET "LanguageToId" = "LanguageToId" + 1000 WHERE "LanguageToId" IN (1, 2, 3);
                UPDATE "Words" SET "LanguageId" = "LanguageId" + 1000 WHERE "LanguageId" IN (1, 2, 3);
                UPDATE "WordLinks" SET "LanguageId" = "LanguageId" + 1000 WHERE "LanguageId" IN (1, 2, 3);

                UPDATE "Languages" SET "Id" = 6, "Value" = 'English' WHERE "Id" = 1001;
                UPDATE "Languages" SET "Id" = 22, "Value" = 'Spanish' WHERE "Id" = 1002;
                UPDATE "Languages" SET "Id" = 1, "Value" = 'Albanian' WHERE "Id" = 1003;

                UPDATE "Users" SET "LanguageFromId" = CASE "LanguageFromId" WHEN 1001 THEN 6 WHEN 1002 THEN 22 WHEN 1003 THEN 1 ELSE "LanguageFromId" END WHERE "LanguageFromId" IN (1001, 1002, 1003);
                UPDATE "Users" SET "LanguageToId" = CASE "LanguageToId" WHEN 1001 THEN 6 WHEN 1002 THEN 22 WHEN 1003 THEN 1 ELSE "LanguageToId" END WHERE "LanguageToId" IN (1001, 1002, 1003);
                UPDATE "UserLogs" SET "LanguageFromId" = CASE "LanguageFromId" WHEN 1001 THEN 6 WHEN 1002 THEN 22 WHEN 1003 THEN 1 ELSE "LanguageFromId" END WHERE "LanguageFromId" IN (1001, 1002, 1003);
                UPDATE "UserLogs" SET "LanguageToId" = CASE "LanguageToId" WHEN 1001 THEN 6 WHEN 1002 THEN 22 WHEN 1003 THEN 1 ELSE "LanguageToId" END WHERE "LanguageToId" IN (1001, 1002, 1003);
                UPDATE "Courses" SET "LanguageFromId" = CASE "LanguageFromId" WHEN 1001 THEN 6 WHEN 1002 THEN 22 WHEN 1003 THEN 1 ELSE "LanguageFromId" END WHERE "LanguageFromId" IN (1001, 1002, 1003);
                UPDATE "Courses" SET "LanguageToId" = CASE "LanguageToId" WHEN 1001 THEN 6 WHEN 1002 THEN 22 WHEN 1003 THEN 1 ELSE "LanguageToId" END WHERE "LanguageToId" IN (1001, 1002, 1003);
                UPDATE "Words" SET "LanguageId" = CASE "LanguageId" WHEN 1001 THEN 6 WHEN 1002 THEN 22 WHEN 1003 THEN 1 ELSE "LanguageId" END WHERE "LanguageId" IN (1001, 1002, 1003);
                UPDATE "WordLinks" SET "LanguageId" = CASE "LanguageId" WHEN 1001 THEN 6 WHEN 1002 THEN 22 WHEN 1003 THEN 1 ELSE "LanguageId" END WHERE "LanguageId" IN (1001, 1002, 1003);

                INSERT INTO "Languages" ("Id", "Value", "CreatedDate")
                VALUES
                    (2, 'Arabic', CURRENT_TIMESTAMP),
                    (3, 'Bengali', CURRENT_TIMESTAMP),
                    (4, 'Chinese', CURRENT_TIMESTAMP),
                    (5, 'Dutch', CURRENT_TIMESTAMP),
                    (7, 'French', CURRENT_TIMESTAMP),
                    (8, 'German', CURRENT_TIMESTAMP),
                    (9, 'Greek', CURRENT_TIMESTAMP),
                    (10, 'Hebrew', CURRENT_TIMESTAMP),
                    (11, 'Hindi', CURRENT_TIMESTAMP),
                    (12, 'Indonesian', CURRENT_TIMESTAMP),
                    (13, 'Italian', CURRENT_TIMESTAMP),
                    (14, 'Japanese', CURRENT_TIMESTAMP),
                    (15, 'Korean', CURRENT_TIMESTAMP),
                    (16, 'Malay', CURRENT_TIMESTAMP),
                    (17, 'Persian', CURRENT_TIMESTAMP),
                    (18, 'Polish', CURRENT_TIMESTAMP),
                    (19, 'Portuguese', CURRENT_TIMESTAMP),
                    (20, 'Romanian', CURRENT_TIMESTAMP),
                    (21, 'Russian', CURRENT_TIMESTAMP),
                    (23, 'Swahili', CURRENT_TIMESTAMP),
                    (24, 'Swedish', CURRENT_TIMESTAMP),
                    (25, 'Tamil', CURRENT_TIMESTAMP),
                    (26, 'Thai', CURRENT_TIMESTAMP),
                    (27, 'Turkish', CURRENT_TIMESTAMP),
                    (28, 'Ukrainian', CURRENT_TIMESTAMP),
                    (29, 'Urdu', CURRENT_TIMESTAMP),
                    (30, 'Vietnamese', CURRENT_TIMESTAMP);

                SELECT setval(pg_get_serial_sequence('"Languages"', 'Id'), (SELECT MAX("Id") FROM "Languages"));
                """);

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_Languages_LanguageFromId",
                table: "Courses",
                column: "LanguageFromId",
                principalTable: "Languages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_Languages_LanguageToId",
                table: "Courses",
                column: "LanguageToId",
                principalTable: "Languages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Words_Languages_LanguageId",
                table: "Words",
                column: "LanguageId",
                principalTable: "Languages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.DropIndex(
                name: "IX_Users_LanguageFromId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_LanguageToId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_UserLogs_LanguageFromId",
                table: "UserLogs");

            migrationBuilder.DropIndex(
                name: "IX_UserLogs_LanguageToId",
                table: "UserLogs");

            migrationBuilder.CreateTable(
                name: "UserLanguages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    LanguageFromId = table.Column<int>(type: "integer", nullable: false),
                    LanguageToId = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedById = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserLanguages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserLanguages_Languages_LanguageFromId",
                        column: x => x.LanguageFromId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserLanguages_Languages_LanguageToId",
                        column: x => x.LanguageToId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserLanguages_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserLanguages_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserLanguageLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserLanguageId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    LanguageFromId = table.Column<int>(type: "integer", nullable: false),
                    LanguageToId = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedById = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserLanguageLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserLanguageLogs_Languages_LanguageFromId",
                        column: x => x.LanguageFromId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserLanguageLogs_Languages_LanguageToId",
                        column: x => x.LanguageToId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserLanguageLogs_UserLanguages_UserLanguageId",
                        column: x => x.UserLanguageId,
                        principalTable: "UserLanguages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserLanguageLogs_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserLanguageLogs_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.Sql("""
                INSERT INTO "UserLanguages" ("UserId", "LanguageFromId", "LanguageToId", "IsActive", "CreatedById", "CreatedDate")
                SELECT "Id", "LanguageFromId", "LanguageToId", TRUE, "Id", CURRENT_TIMESTAMP
                FROM "Users"
                WHERE "LanguageFromId" > 0 AND "LanguageToId" > 0;

                INSERT INTO "UserLanguageLogs" ("UserLanguageId", "UserId", "LanguageFromId", "LanguageToId", "IsActive", "CreatedById", "CreatedDate")
                SELECT "Id", "UserId", "LanguageFromId", "LanguageToId", "IsActive", "CreatedById", "CreatedDate"
                FROM "UserLanguages";
                """);

            migrationBuilder.DropColumn(
                name: "LanguageFromId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "LanguageToId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "LanguageFromId",
                table: "UserLogs");

            migrationBuilder.DropColumn(
                name: "LanguageToId",
                table: "UserLogs");

            migrationBuilder.CreateIndex(
                name: "IX_UserLanguageLogs_CreatedById",
                table: "UserLanguageLogs",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_UserLanguageLogs_LanguageFromId",
                table: "UserLanguageLogs",
                column: "LanguageFromId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLanguageLogs_LanguageToId",
                table: "UserLanguageLogs",
                column: "LanguageToId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLanguageLogs_UserId",
                table: "UserLanguageLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLanguageLogs_UserLanguageId",
                table: "UserLanguageLogs",
                column: "UserLanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLanguages_CreatedById",
                table: "UserLanguages",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_UserLanguages_LanguageFromId",
                table: "UserLanguages",
                column: "LanguageFromId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLanguages_LanguageToId",
                table: "UserLanguages",
                column: "LanguageToId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLanguages_UserId",
                table: "UserLanguages",
                column: "UserId",
                unique: true,
                filter: "\"IsActive\" = TRUE");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LanguageFromId",
                table: "Users",
                type: "integer",
                nullable: false,
                defaultValue: 2);

            migrationBuilder.AddColumn<int>(
                name: "LanguageToId",
                table: "Users",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "LanguageFromId",
                table: "UserLogs",
                type: "integer",
                nullable: false,
                defaultValue: 2);

            migrationBuilder.AddColumn<int>(
                name: "LanguageToId",
                table: "UserLogs",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.Sql("""
                UPDATE "Users" AS users
                SET "LanguageFromId" = pairs."LanguageFromId",
                    "LanguageToId" = pairs."LanguageToId"
                FROM "UserLanguages" AS pairs
                WHERE pairs."UserId" = users."Id" AND pairs."IsActive" = TRUE;
                """);

            migrationBuilder.DropTable(
                name: "UserLanguageLogs");

            migrationBuilder.DropTable(
                name: "UserLanguages");

            migrationBuilder.DropForeignKey(
                name: "FK_Courses_Languages_LanguageFromId",
                table: "Courses");

            migrationBuilder.DropForeignKey(
                name: "FK_Courses_Languages_LanguageToId",
                table: "Courses");

            migrationBuilder.DropForeignKey(
                name: "FK_Words_Languages_LanguageId",
                table: "Words");

            migrationBuilder.Sql("""
                UPDATE "Languages" SET "Id" = "Id" + 2000 WHERE "Id" IN (1, 6, 22);
                UPDATE "Users" SET "LanguageFromId" = "LanguageFromId" + 2000 WHERE "LanguageFromId" IN (1, 6, 22);
                UPDATE "Users" SET "LanguageToId" = "LanguageToId" + 2000 WHERE "LanguageToId" IN (1, 6, 22);
                UPDATE "UserLogs" SET "LanguageFromId" = "LanguageFromId" + 2000 WHERE "LanguageFromId" IN (1, 6, 22);
                UPDATE "UserLogs" SET "LanguageToId" = "LanguageToId" + 2000 WHERE "LanguageToId" IN (1, 6, 22);
                UPDATE "Courses" SET "LanguageFromId" = "LanguageFromId" + 2000 WHERE "LanguageFromId" IN (1, 6, 22);
                UPDATE "Courses" SET "LanguageToId" = "LanguageToId" + 2000 WHERE "LanguageToId" IN (1, 6, 22);
                UPDATE "Words" SET "LanguageId" = "LanguageId" + 2000 WHERE "LanguageId" IN (1, 6, 22);
                UPDATE "WordLinks" SET "LanguageId" = "LanguageId" + 2000 WHERE "LanguageId" IN (1, 6, 22);

                UPDATE "Languages" SET "Id" = 1, "Value" = 'English' WHERE "Id" = 2006;
                UPDATE "Languages" SET "Id" = 2, "Value" = 'Spanish' WHERE "Id" = 2022;
                UPDATE "Languages" SET "Id" = 3, "Value" = 'Albanian' WHERE "Id" = 2001;

                UPDATE "Users" SET "LanguageFromId" = CASE "LanguageFromId" WHEN 2006 THEN 1 WHEN 2022 THEN 2 WHEN 2001 THEN 3 ELSE "LanguageFromId" END WHERE "LanguageFromId" IN (2001, 2006, 2022);
                UPDATE "Users" SET "LanguageToId" = CASE "LanguageToId" WHEN 2006 THEN 1 WHEN 2022 THEN 2 WHEN 2001 THEN 3 ELSE "LanguageToId" END WHERE "LanguageToId" IN (2001, 2006, 2022);
                UPDATE "UserLogs" SET "LanguageFromId" = CASE "LanguageFromId" WHEN 2006 THEN 1 WHEN 2022 THEN 2 WHEN 2001 THEN 3 ELSE "LanguageFromId" END WHERE "LanguageFromId" IN (2001, 2006, 2022);
                UPDATE "UserLogs" SET "LanguageToId" = CASE "LanguageToId" WHEN 2006 THEN 1 WHEN 2022 THEN 2 WHEN 2001 THEN 3 ELSE "LanguageToId" END WHERE "LanguageToId" IN (2001, 2006, 2022);
                UPDATE "Courses" SET "LanguageFromId" = CASE "LanguageFromId" WHEN 2006 THEN 1 WHEN 2022 THEN 2 WHEN 2001 THEN 3 ELSE "LanguageFromId" END WHERE "LanguageFromId" IN (2001, 2006, 2022);
                UPDATE "Courses" SET "LanguageToId" = CASE "LanguageToId" WHEN 2006 THEN 1 WHEN 2022 THEN 2 WHEN 2001 THEN 3 ELSE "LanguageToId" END WHERE "LanguageToId" IN (2001, 2006, 2022);
                UPDATE "Words" SET "LanguageId" = CASE "LanguageId" WHEN 2006 THEN 1 WHEN 2022 THEN 2 WHEN 2001 THEN 3 ELSE "LanguageId" END WHERE "LanguageId" IN (2001, 2006, 2022);
                UPDATE "WordLinks" SET "LanguageId" = CASE "LanguageId" WHEN 2006 THEN 1 WHEN 2022 THEN 2 WHEN 2001 THEN 3 ELSE "LanguageId" END WHERE "LanguageId" IN (2001, 2006, 2022);

                DELETE FROM "Languages" WHERE "Id" NOT IN (1, 2, 3);
                SELECT setval(pg_get_serial_sequence('"Languages"', 'Id'), (SELECT MAX("Id") FROM "Languages"));
                """);

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_Languages_LanguageFromId",
                table: "Courses",
                column: "LanguageFromId",
                principalTable: "Languages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_Languages_LanguageToId",
                table: "Courses",
                column: "LanguageToId",
                principalTable: "Languages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Words_Languages_LanguageId",
                table: "Words",
                column: "LanguageId",
                principalTable: "Languages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: -1,
                columns: new[] { "LanguageFromId", "LanguageToId" },
                values: new object[] { 2, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_Users_LanguageFromId",
                table: "Users",
                column: "LanguageFromId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_LanguageToId",
                table: "Users",
                column: "LanguageToId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLogs_LanguageFromId",
                table: "UserLogs",
                column: "LanguageFromId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLogs_LanguageToId",
                table: "UserLogs",
                column: "LanguageToId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserLogs_Languages_LanguageFromId",
                table: "UserLogs",
                column: "LanguageFromId",
                principalTable: "Languages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UserLogs_Languages_LanguageToId",
                table: "UserLogs",
                column: "LanguageToId",
                principalTable: "Languages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Languages_LanguageFromId",
                table: "Users",
                column: "LanguageFromId",
                principalTable: "Languages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Languages_LanguageToId",
                table: "Users",
                column: "LanguageToId",
                principalTable: "Languages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
