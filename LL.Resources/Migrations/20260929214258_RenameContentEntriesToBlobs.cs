using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LL.Resources.Migrations
{
    /// <inheritdoc />
    public partial class RenameContentEntriesToBlobs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Words_ContentEntries_DocumentId",
                table: "Words");

            migrationBuilder.RenameTable(
                name: "ContentEntries",
                newName: "Blobs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ContentEntries",
                table: "Blobs");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Blobs",
                table: "Blobs",
                column: "Id");

            migrationBuilder.Sql("""ALTER SEQUENCE "ContentEntries_Id_seq" RENAME TO "Blobs_Id_seq";""");

            migrationBuilder.RenameColumn(
                name: "DocumentId",
                table: "Words",
                newName: "BlobId");

            migrationBuilder.RenameIndex(
                name: "IX_Words_DocumentId",
                table: "Words",
                newName: "IX_Words_BlobId");

            migrationBuilder.AddForeignKey(
                name: "FK_Words_Blobs_BlobId",
                table: "Words",
                column: "BlobId",
                principalTable: "Blobs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Words_Blobs_BlobId",
                table: "Words");

            migrationBuilder.RenameColumn(
                name: "BlobId",
                table: "Words",
                newName: "DocumentId");

            migrationBuilder.RenameIndex(
                name: "IX_Words_BlobId",
                table: "Words",
                newName: "IX_Words_DocumentId");

            migrationBuilder.Sql("""ALTER SEQUENCE "Blobs_Id_seq" RENAME TO "ContentEntries_Id_seq";""");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Blobs",
                table: "Blobs");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ContentEntries",
                table: "Blobs",
                column: "Id");

            migrationBuilder.RenameTable(
                name: "Blobs",
                newName: "ContentEntries");

            migrationBuilder.AddForeignKey(
                name: "FK_Words_ContentEntries_DocumentId",
                table: "Words",
                column: "DocumentId",
                principalTable: "ContentEntries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
