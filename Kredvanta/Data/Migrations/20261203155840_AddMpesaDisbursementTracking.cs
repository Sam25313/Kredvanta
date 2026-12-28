using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kredvanta.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMpesaDisbursementTracking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MpesaConversationId",
                table: "LoanDisbursements",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MpesaOriginatorConversationId",
                table: "LoanDisbursements",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MpesaResultCode",
                table: "LoanDisbursements",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LoanDisbursements_MpesaOriginatorConversationId",
                table: "LoanDisbursements",
                column: "MpesaOriginatorConversationId",
                unique: true,
                filter: "[MpesaOriginatorConversationId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_LoanDisbursements_MpesaOriginatorConversationId",
                table: "LoanDisbursements");

            migrationBuilder.DropColumn(
                name: "MpesaConversationId",
                table: "LoanDisbursements");

            migrationBuilder.DropColumn(
                name: "MpesaOriginatorConversationId",
                table: "LoanDisbursements");

            migrationBuilder.DropColumn(
                name: "MpesaResultCode",
                table: "LoanDisbursements");
        }
    }
}
