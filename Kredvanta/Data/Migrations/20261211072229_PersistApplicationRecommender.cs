using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kredvanta.Data.Migrations
{
    /// <inheritdoc />
    public partial class PersistApplicationRecommender : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RecommendedByUserId",
                table: "LoanApplications",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.Sql(@"
EXEC(N'
UPDATE application
SET [RecommendedByUserId] = recommendation.[ChangedByUserId]
FROM [LoanApplications] AS application
CROSS APPLY (
    SELECT TOP (1) [ChangedByUserId]
    FROM [LoanApplicationStatusHistories]
    WHERE [LoanApplicationId] = application.[Id]
      AND [NewStatus] = 4
    ORDER BY [ChangedAt] DESC, [Id] DESC
) recommendation
WHERE recommendation.[ChangedByUserId] IS NOT NULL;
')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RecommendedByUserId",
                table: "LoanApplications");
        }
    }
}
