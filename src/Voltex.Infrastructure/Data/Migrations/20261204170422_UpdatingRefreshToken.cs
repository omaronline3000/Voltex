using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Voltex.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdatingRefreshToken : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExpiresByIp",
                table: "refreshTokens");

            migrationBuilder.RenameColumn(
                name: "TokenHash",
                table: "refreshTokens",
                newName: "Token");

            migrationBuilder.RenameColumn(
                name: "RevokedByIp",
                table: "refreshTokens",
                newName: "ReplacedByToken");

            migrationBuilder.RenameIndex(
                name: "IX_refreshTokens_TokenHash",
                table: "refreshTokens",
                newName: "IX_refreshTokens_Token");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Token",
                table: "refreshTokens",
                newName: "TokenHash");

            migrationBuilder.RenameColumn(
                name: "ReplacedByToken",
                table: "refreshTokens",
                newName: "RevokedByIp");

            migrationBuilder.RenameIndex(
                name: "IX_refreshTokens_Token",
                table: "refreshTokens",
                newName: "IX_refreshTokens_TokenHash");

            migrationBuilder.AddColumn<string>(
                name: "ExpiresByIp",
                table: "refreshTokens",
                type: "text",
                nullable: true);
        }
    }
}
