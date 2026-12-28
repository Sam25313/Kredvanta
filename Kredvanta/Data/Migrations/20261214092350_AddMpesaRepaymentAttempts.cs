using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kredvanta.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMpesaRepaymentAttempts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MpesaRepaymentAttempts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LoanId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BorrowerUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    CheckoutRequestId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MerchantRequestId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MpesaReceiptNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    ResultCode = table.Column<int>(type: "int", nullable: true),
                    ResultDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MpesaRepaymentAttempts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MpesaRepaymentAttempts_AspNetUsers_BorrowerUserId",
                        column: x => x.BorrowerUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MpesaRepaymentAttempts_Loans_LoanId",
                        column: x => x.LoanId,
                        principalTable: "Loans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MpesaRepaymentAttempts_BorrowerUserId",
                table: "MpesaRepaymentAttempts",
                column: "BorrowerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_MpesaRepaymentAttempts_CheckoutRequestId",
                table: "MpesaRepaymentAttempts",
                column: "CheckoutRequestId",
                unique: true,
                filter: "[CheckoutRequestId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_MpesaRepaymentAttempts_LoanId_StartedAt",
                table: "MpesaRepaymentAttempts",
                columns: new[] { "LoanId", "StartedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MpesaRepaymentAttempts");
        }
    }
}
