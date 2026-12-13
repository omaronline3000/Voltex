using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Voltex.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPaymentCountToOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PaymentAttemptCount",
                table: "orders",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PaymentAttemptCount",
                table: "orders");
        }
    }
}
