using ClosedXML.Excel;
using Kredvanta.Models.Applications;

namespace Kredvanta.Services.Payments;

public static class BusinessFundingWorkbook
{
    public static byte[] CreateFinancialStatements(BusinessFundingReport report)
    {
        var assets = BusinessFundingService.ReadLines(report.StatementAssetsJson);
        var liabilities = BusinessFundingService.ReadLines(report.StatementLiabilitiesJson);
        var income = BusinessFundingService.ReadLines(report.StatementIncomeJson);
        var expenses = BusinessFundingService.ReadLines(report.StatementExpensesJson);
        using var workbook = new XLWorkbook();

        var profitLoss = workbook.Worksheets.Add("Profit and Loss");
        profitLoss.Cell("A1").Value = "Profit and Loss Statement";
        profitLoss.Range("A1:B1").Merge();
        StyleTitle(profitLoss.Range("A1:B1"));
        profitLoss.Cell("A2").Value = report.BusinessName;
        profitLoss.Cell("A3").Value = "Income";
        StyleSection(profitLoss, "A3:B3");
        var row = 4;
        foreach (var item in income)
        {
            profitLoss.Cell(row, 1).Value = item.Description;
            profitLoss.Cell(row++, 2).Value = item.Amount;
        }
        var incomeTotalRow = row;
        profitLoss.Cell(row, 1).Value = "Total income";
        profitLoss.Cell(row++, 2).FormulaA1 = $"=SUM(B4:B{incomeTotalRow - 1})";
        profitLoss.Cell(row, 1).Value = "Expenses";
        StyleSection(profitLoss, $"A{row}:B{row}");
        var firstExpenseRow = ++row;
        foreach (var item in expenses)
        {
            profitLoss.Cell(row, 1).Value = item.Description;
            profitLoss.Cell(row++, 2).Value = item.Amount;
        }
        var expenseTotalRow = row;
        profitLoss.Cell(row, 1).Value = "Total expenditure";
        profitLoss.Cell(row++, 2).FormulaA1 = expenses.Count == 0 ? "=0" : $"=SUM(B{firstExpenseRow}:B{expenseTotalRow - 1})";
        profitLoss.Cell(row, 1).Value = "Net profit / (loss)";
        profitLoss.Cell(row, 2).FormulaA1 = $"=B{incomeTotalRow}-B{expenseTotalRow}";
        StyleTotal(profitLoss, $"A{incomeTotalRow}:B{incomeTotalRow}");
        StyleTotal(profitLoss, $"A{expenseTotalRow}:B{expenseTotalRow}");
        StyleTotal(profitLoss, $"A{row}:B{row}");
        FormatCurrency(profitLoss, $"B4:B{row}");

        var balance = workbook.Worksheets.Add("Balance Sheet");
        balance.Cell("A1").Value = "Balance Sheet";
        balance.Range("A1:B1").Merge();
        StyleTitle(balance.Range("A1:B1"));
        balance.Cell("A2").Value = report.BusinessName;
        balance.Cell("A3").Value = "Assets";
        StyleSection(balance, "A3:B3");
        row = 4;
        foreach (var item in assets)
        {
            balance.Cell(row, 1).Value = item.Description;
            balance.Cell(row++, 2).Value = item.Amount;
        }
        var totalAssetsRow = row;
        balance.Cell(row, 1).Value = "Total assets";
        balance.Cell(row++, 2).FormulaA1 = assets.Count == 0 ? "=0" : $"=SUM(B4:B{totalAssetsRow - 1})";
        balance.Cell(row, 1).Value = "Liabilities";
        StyleSection(balance, $"A{row}:B{row}");
        var firstLiabilityRow = ++row;
        foreach (var item in liabilities)
        {
            balance.Cell(row, 1).Value = item.Description;
            balance.Cell(row++, 2).Value = item.Amount;
        }
        var totalLiabilitiesRow = row;
        balance.Cell(row, 1).Value = "Total liabilities";
        balance.Cell(row++, 2).FormulaA1 = liabilities.Count == 0 ? "=0" : $"=SUM(B{firstLiabilityRow}:B{totalLiabilitiesRow - 1})";
        balance.Cell(row, 1).Value = "Equity (balancing figure)";
        balance.Cell(row++, 2).FormulaA1 = $"=B{totalAssetsRow}-B{totalLiabilitiesRow}";
        balance.Cell(row, 1).Value = "Total liabilities and equity";
        balance.Cell(row, 2).FormulaA1 = $"=SUM(B{totalLiabilitiesRow},B{row - 1})";
        var totalLAndERow = row;
        balance.Cell(++row, 1).Value = "Reconciliation difference (must be zero)";
        balance.Cell(row, 2).FormulaA1 = $"=B{totalAssetsRow}-B{totalLAndERow}";
        StyleTotal(balance, $"A{totalAssetsRow}:B{totalAssetsRow}");
        StyleTotal(balance, $"A{totalLiabilitiesRow}:B{totalLiabilitiesRow}");
        StyleTotal(balance, $"A{totalLAndERow}:B{totalLAndERow}");
        FormatCurrency(balance, $"B4:B{row}");

        foreach (var sheet in workbook.Worksheets)
        {
            sheet.Column(1).Width = 54;
            sheet.Column(2).Width = 25;
            sheet.SheetView.FreezeRows(3);
            sheet.PageSetup.PagesWide = 1;
            sheet.PageSetup.PagesTall = 0;
        }

        using var output = new MemoryStream();
        workbook.SaveAs(output);
        return output.ToArray();
    }

    private static void StyleTitle(IXLRange range)
    {
        range.Style.Font.Bold = true;
        range.Style.Font.FontSize = 16;
        range.Style.Font.FontColor = XLColor.White;
        range.Style.Fill.BackgroundColor = XLColor.DarkGreen;
    }

    private static void StyleSection(IXLWorksheet sheet, string rangeAddress)
    {
        var range = sheet.Range(rangeAddress);
        range.Style.Font.Bold = true;
        range.Style.Fill.BackgroundColor = XLColor.LightGreen;
    }

    private static void StyleTotal(IXLWorksheet sheet, string rangeAddress)
    {
        var range = sheet.Range(rangeAddress);
        range.Style.Font.Bold = true;
        range.Style.Border.TopBorder = XLBorderStyleValues.Thin;
    }

    private static void FormatCurrency(IXLWorksheet sheet, string rangeAddress)
        => sheet.Range(rangeAddress).Style.NumberFormat.Format = "#,##0.00;[Red](#,##0.00)";
}
