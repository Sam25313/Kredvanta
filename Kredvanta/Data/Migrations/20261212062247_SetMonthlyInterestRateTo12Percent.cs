using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kredvanta.Data.Migrations
{
    // Local products changed (all rows in LoanProducts are updated): Business Loan (BUSINESS),
    // Development Loan (DEVELOPMENT), Emergency Loan (EMERGENCY), Emergency loan (1233),
    // Personal (PERSONAL-001), Personal Loan (PERSONAL), Salaried Employee Personal Loan
    // (SALARIED_PERSONAL), and Salaried Employee Personal Loan (SAL-PL).
    public partial class SetMonthlyInterestRateTo12Percent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "AnnualInterestRate",
                table: "Loans",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(9,4)",
                oldPrecision: 9,
                oldScale: 4);

            migrationBuilder.AddColumn<int>(
                name: "InterestRateBasis",
                table: "Loans",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<decimal>(
                name: "AnnualInterestRate",
                table: "LoanProducts",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(9,4)",
                oldPrecision: 9,
                oldScale: 4);

            migrationBuilder.AddColumn<int>(
                name: "InterestRateBasis",
                table: "LoanProducts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<decimal>(
                name: "AnnualInterestRate",
                table: "LoanOffers",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(9,4)",
                oldPrecision: 9,
                oldScale: 4);

            migrationBuilder.AddColumn<int>(
                name: "InterestRateBasis",
                table: "LoanOffers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "InterestMethodSnapshot",
                table: "LoanApplications",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "InterestRateBasisSnapshot",
                table: "LoanApplications",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "InterestRateSnapshot",
                table: "LoanApplications",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.Sql(@"EXEC(N'
UPDATE application
SET [InterestRateSnapshot] = product.[AnnualInterestRate],
    [InterestRateBasisSnapshot] = product.[InterestRateBasis],
    [InterestMethodSnapshot] = product.[InterestMethod]
FROM [dbo].[LoanApplications] AS application
INNER JOIN [dbo].[LoanProducts] AS product ON product.[Id] = application.[LoanProductId];

INSERT INTO [dbo].[AuditLogs]
    ([Id], [UserId], [Action], [EntityName], [EntityId], [Description], [ChangesJson], [ActionDate], [CreatedAt])
SELECT NEWID(), NULL, N''LoanProductRateChangedTo12Percent'', N''LoanProduct'', CONVERT(nvarchar(36), product.[Id]),
       CONCAT(N''System migration changed rate for '', product.[ProductName], N'' ('', product.[ProductCode], N'').''),
       CONCAT(N''{""oldRate"":'', CONVERT(nvarchar(50), product.[AnnualInterestRate]),
              N'',""oldBasis"":'', CONVERT(nvarchar(11), product.[InterestRateBasis]),
              N'',""newRate"":12,""newBasis"":1,""updatedBy"":""system""}''),
       SYSUTCDATETIME(), SYSUTCDATETIME()
FROM [dbo].[LoanProducts] AS product;

UPDATE [dbo].[LoanProducts]
SET [AnnualInterestRate] = 12,
    [InterestRateBasis] = 1;
');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"EXEC(N'
UPDATE product
SET [AnnualInterestRate] = TRY_CONVERT(decimal(18,4), JSON_VALUE(previous.[ChangesJson], N''$.oldRate'')),
    [InterestRateBasis] = TRY_CONVERT(int, JSON_VALUE(previous.[ChangesJson], N''$.oldBasis''))
FROM [dbo].[LoanProducts] AS product
CROSS APPLY
(
    SELECT TOP (1) audit.[ChangesJson]
    FROM [dbo].[AuditLogs] AS audit
    WHERE audit.[Action] = N''LoanProductRateChangedTo12Percent''
      AND audit.[EntityName] = N''LoanProduct''
      AND audit.[EntityId] = CONVERT(nvarchar(36), product.[Id])
    ORDER BY audit.[ActionDate] DESC
) AS previous
WHERE product.[AnnualInterestRate] = 12 AND product.[InterestRateBasis] = 1;
');");

            migrationBuilder.DropColumn(
                name: "InterestRateBasis",
                table: "Loans");

            migrationBuilder.DropColumn(
                name: "InterestRateBasis",
                table: "LoanProducts");

            migrationBuilder.DropColumn(
                name: "InterestRateBasis",
                table: "LoanOffers");

            migrationBuilder.DropColumn(
                name: "InterestMethodSnapshot",
                table: "LoanApplications");

            migrationBuilder.DropColumn(
                name: "InterestRateBasisSnapshot",
                table: "LoanApplications");

            migrationBuilder.DropColumn(
                name: "InterestRateSnapshot",
                table: "LoanApplications");

            migrationBuilder.AlterColumn<decimal>(
                name: "AnnualInterestRate",
                table: "Loans",
                type: "decimal(9,4)",
                precision: 9,
                scale: 4,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,4)",
                oldPrecision: 18,
                oldScale: 4);

            migrationBuilder.AlterColumn<decimal>(
                name: "AnnualInterestRate",
                table: "LoanProducts",
                type: "decimal(9,4)",
                precision: 9,
                scale: 4,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,4)",
                oldPrecision: 18,
                oldScale: 4);

            migrationBuilder.AlterColumn<decimal>(
                name: "AnnualInterestRate",
                table: "LoanOffers",
                type: "decimal(9,4)",
                precision: 9,
                scale: 4,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,4)",
                oldPrecision: 18,
                oldScale: 4);
        }
    }
}
