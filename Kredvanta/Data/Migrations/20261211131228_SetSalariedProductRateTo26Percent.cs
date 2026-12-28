using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kredvanta.Data.Migrations
{
    /// <inheritdoc />
    public partial class SetSalariedProductRateTo26Percent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE [LoanProducts] SET [AnnualInterestRate] = 26 WHERE [ProductCode] = N'SAL-PL';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE [LoanProducts] SET [AnnualInterestRate] = 12 WHERE [ProductCode] = N'SAL-PL' AND [AnnualInterestRate] = 26;");
        }
    }
}
