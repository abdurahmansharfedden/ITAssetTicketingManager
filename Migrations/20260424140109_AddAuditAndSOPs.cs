using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ITAssetTicketingManager.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditAndSOPs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssetHistoryLogs_Assets_AssetId",
                table: "AssetHistoryLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetHistoryLogs_Staff_PerformedByStaffId",
                table: "AssetHistoryLogs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AssetHistoryLogs",
                table: "AssetHistoryLogs");

            migrationBuilder.RenameTable(
                name: "AssetHistoryLogs",
                newName: "AssetLogs");

            migrationBuilder.RenameIndex(
                name: "IX_AssetHistoryLogs_PerformedByStaffId",
                table: "AssetLogs",
                newName: "IX_AssetLogs_PerformedByStaffId");

            migrationBuilder.RenameIndex(
                name: "IX_AssetHistoryLogs_AssetId",
                table: "AssetLogs",
                newName: "IX_AssetLogs_AssetId");

            migrationBuilder.AddColumn<int>(
                name: "AuthorStaffId",
                table: "KnowledgeArticles",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_AssetLogs",
                table: "AssetLogs",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_KnowledgeArticles_AuthorStaffId",
                table: "KnowledgeArticles",
                column: "AuthorStaffId");

            migrationBuilder.AddForeignKey(
                name: "FK_AssetLogs_Assets_AssetId",
                table: "AssetLogs",
                column: "AssetId",
                principalTable: "Assets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetLogs_Staff_PerformedByStaffId",
                table: "AssetLogs",
                column: "PerformedByStaffId",
                principalTable: "Staff",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_KnowledgeArticles_Staff_AuthorStaffId",
                table: "KnowledgeArticles",
                column: "AuthorStaffId",
                principalTable: "Staff",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssetLogs_Assets_AssetId",
                table: "AssetLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetLogs_Staff_PerformedByStaffId",
                table: "AssetLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_KnowledgeArticles_Staff_AuthorStaffId",
                table: "KnowledgeArticles");

            migrationBuilder.DropIndex(
                name: "IX_KnowledgeArticles_AuthorStaffId",
                table: "KnowledgeArticles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AssetLogs",
                table: "AssetLogs");

            migrationBuilder.DropColumn(
                name: "AuthorStaffId",
                table: "KnowledgeArticles");

            migrationBuilder.RenameTable(
                name: "AssetLogs",
                newName: "AssetHistoryLogs");

            migrationBuilder.RenameIndex(
                name: "IX_AssetLogs_PerformedByStaffId",
                table: "AssetHistoryLogs",
                newName: "IX_AssetHistoryLogs_PerformedByStaffId");

            migrationBuilder.RenameIndex(
                name: "IX_AssetLogs_AssetId",
                table: "AssetHistoryLogs",
                newName: "IX_AssetHistoryLogs_AssetId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AssetHistoryLogs",
                table: "AssetHistoryLogs",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AssetHistoryLogs_Assets_AssetId",
                table: "AssetHistoryLogs",
                column: "AssetId",
                principalTable: "Assets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetHistoryLogs_Staff_PerformedByStaffId",
                table: "AssetHistoryLogs",
                column: "PerformedByStaffId",
                principalTable: "Staff",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
