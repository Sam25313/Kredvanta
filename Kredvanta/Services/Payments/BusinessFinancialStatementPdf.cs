using System.Globalization;
using Kredvanta.Models.Applications;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Pdf;

namespace Kredvanta.Services.Payments;

public static class BusinessFinancialStatementPdf
{
    static BusinessFinancialStatementPdf()
    {
        GlobalFontSettings.UseWindowsFontsUnderWindows = true;
    }

    public static byte[] Create(BusinessFundingReport report)
    {
        var assets = BusinessFundingService.ReadLines(report.StatementAssetsJson);
        var liabilities = BusinessFundingService.ReadLines(report.StatementLiabilitiesJson);
        var income = BusinessFundingService.ReadLines(report.StatementIncomeJson);
        var expenses = BusinessFundingService.ReadLines(report.StatementExpensesJson);
        var totalAssets = assets.Sum(item => item.Amount);
        var totalLiabilities = liabilities.Sum(item => item.Amount);
        var totalIncome = income.Sum(item => item.Amount);
        var totalExpenses = expenses.Sum(item => item.Amount);

        using var document = new PdfDocument();
        document.Info.Title = $"Financial statements - {report.BusinessName}";
        document.Info.Subject = "User-prepared Profit and Loss Statement and Balance Sheet";
        var titleFont = new XFont("Arial", 18, XFontStyleEx.Bold);
        var sectionFont = new XFont("Arial", 12, XFontStyleEx.Bold);
        var bodyFont = new XFont("Arial", 10, XFontStyleEx.Regular);
        var boldFont = new XFont("Arial", 10, XFontStyleEx.Bold);
        var page = document.AddPage();
        var graphics = XGraphics.FromPdfPage(page);
        var y = 48d;

        void NewPage()
        {
            graphics.Dispose();
            page = document.AddPage();
            graphics = XGraphics.FromPdfPage(page);
            y = 48;
            graphics.DrawString(report.BusinessName, sectionFont, XBrushes.DarkGreen, new XPoint(40, y));
            y += 28;
        }

        void EnsureSpace(double height = 22)
        {
            if (y + height > page.Height.Point - 42) NewPage();
        }

        void Section(string title)
        {
            EnsureSpace(32);
            graphics.DrawRectangle(XBrushes.LightGreen, 40, y - 14, page.Width.Point - 80, 23);
            graphics.DrawString(title, sectionFont, XBrushes.DarkGreen, new XPoint(46, y + 2));
            y += 30;
        }

        void Line(string description, decimal amount, bool bold = false)
        {
            EnsureSpace();
            var font = bold ? boldFont : bodyFont;
            graphics.DrawString(description, font, XBrushes.Black,
                new XRect(46, y - 14, page.Width.Point - 180, 22), XStringFormats.TopLeft);
            graphics.DrawString(amount.ToString("N2", CultureInfo.InvariantCulture), font, XBrushes.Black,
                new XRect(page.Width.Point - 150, y - 14, 105, 22), XStringFormats.TopRight);
            if (bold) graphics.DrawLine(XPens.DarkGray, 46, y + 5, page.Width.Point - 45, y + 5);
            y += 23;
        }

        graphics.DrawString("Financial Statements", titleFont, XBrushes.DarkGreen, new XPoint(40, y));
        y += 30;
        graphics.DrawString(report.BusinessName, sectionFont, XBrushes.Black, new XPoint(40, y));
        y += 20;
        graphics.DrawString($"Prepared {report.CreatedAt.ToUniversalTime():dd MMM yyyy} | Currency: KSh", bodyFont,
            XBrushes.Gray, new XPoint(40, y));
        y += 32;
        graphics.DrawString("Prepared from information supplied by the business owner. This is not an audited statement or professional accounting advice.",
            bodyFont, XBrushes.Gray, new XRect(40, y, page.Width.Point - 80, 32), XStringFormats.TopLeft);
        y += 44;

        Section("Profit and Loss Statement");
        foreach (var item in income) Line(item.Description, item.Amount);
        Line("Total income", totalIncome, true);
        y += 8;
        foreach (var item in expenses) Line(item.Description, item.Amount);
        Line("Total expenditure", totalExpenses, true);
        Line("Net profit / (loss)", totalIncome - totalExpenses, true);

        y += 16;
        Section("Balance Sheet");
        foreach (var item in assets) Line(item.Description, item.Amount);
        Line("Total assets", totalAssets, true);
        y += 8;
        foreach (var item in liabilities) Line(item.Description, item.Amount);
        Line("Total liabilities", totalLiabilities, true);
        var equity = totalAssets - totalLiabilities;
        Line("Equity (balancing figure)", equity);
        Line("Total liabilities and equity", totalLiabilities + equity, true);
        Line("Reconciliation difference (must be zero)", totalAssets - (totalLiabilities + equity), true);

        graphics.Dispose();
        using var output = new MemoryStream();
        document.Save(output);
        return output.ToArray();
    }
}
