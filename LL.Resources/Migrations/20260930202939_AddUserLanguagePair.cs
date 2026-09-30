using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LL.Resources.Migrations
{
    /// <inheritdoc />
    public partial class AddUserLanguagePair : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.InsertData(
                table: "Languages",
                columns: new[] { "Id", "Value" },
                values: new object[] { 3, "Albanian" });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.DeleteData(
                table: "Languages",
                keyColumn: "Id",
                keyValue: 3);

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
        }
    }
}
