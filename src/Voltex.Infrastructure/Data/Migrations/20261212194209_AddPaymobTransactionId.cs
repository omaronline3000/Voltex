using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Voltex.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPaymobTransactionId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "PaymobTransactionId",
                table: "orders",
                type: "bigint",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PaymobTransactionId",
                table: "orders");
        }
    }
}
