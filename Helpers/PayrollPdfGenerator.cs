using System;
using System.Globalization;
using System.IO;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace Бухгалтерия.Helpers
{
    public static class PayrollPdfGenerator
    {
        private const string CompanyName = "ООО «Бухгалтерия»";
        private const string AccountantTitle = "главный бухгалтер Иванова М. П.";

        public static string GeneratePayrollStatement(SalaryReportSummary report)
        {
            if (report == null || report.Rows == null || report.Rows.Count == 0)
                throw new InvalidOperationException("Нет данных для формирования ведомости.");

            string documentsFolder = ActPdfGenerator.GetDocumentsFolder();
            string fileName = $"Ведомость_{report.Year}-{report.Month:D2}.pdf";
            string filePath = Path.Combine(documentsFolder, fileName);

            var document = new PdfDocument();
            document.Info.Title = "Расчётная ведомость";
            document.Info.Author = CompanyName;

            var page = document.AddPage();
            page.Size = PdfSharp.PageSize.A4;

            var culture = CultureInfo.GetCultureInfo("ru-RU");
            string periodName = culture.DateTimeFormat.GetMonthName(report.Month);
            if (!string.IsNullOrEmpty(periodName))
                periodName = char.ToUpper(periodName[0], culture) + periodName.Substring(1);

            using (var gfx = XGraphics.FromPdfPage(page))
            {
                var fontTitle = new XFont("Times New Roman", 16, XFontStyle.Bold);
                var fontSubtitle = new XFont("Times New Roman", 12, XFontStyle.Regular);
                var fontNormal = new XFont("Times New Roman", 10, XFontStyle.Regular);
                var fontBold = new XFont("Times New Roman", 10, XFontStyle.Bold);
                var fontSmall = new XFont("Times New Roman", 9, XFontStyle.Regular);

                double margin = 40;
                double y = margin;
                double pageWidth = page.Width.Point;
                double contentWidth = pageWidth - margin * 2;

                gfx.DrawString(CompanyName, fontNormal, XBrushes.Black,
                    new XRect(margin, y, contentWidth, 16), XStringFormats.TopLeft);
                y += 24;

                gfx.DrawString("РАСЧЁТНАЯ ВЕДОМОСТЬ", fontTitle, XBrushes.Black,
                    new XRect(0, y, pageWidth, 22), XStringFormats.TopCenter);
                y += 24;

                gfx.DrawString("(форма № Т-51)", fontSubtitle, XBrushes.Black,
                    new XRect(0, y, pageWidth, 18), XStringFormats.TopCenter);
                y += 22;

                gfx.DrawString($"за {periodName} {report.Year} г.", fontNormal, XBrushes.Black,
                    new XRect(0, y, pageWidth, 16), XStringFormats.TopCenter);
                y += 28;

                double colNo = 24;
                double colSalary = 58;
                double colBonus = 58;
                double colAccrued = 62;
                double colTax = 58;
                double colNet = 62;
                double colName = contentWidth - colNo - colSalary - colBonus - colAccrued - colTax - colNet;
                double rowHeight = 22;

                DrawTableCell(gfx, "№", fontBold, margin, y, colNo, rowHeight, true);
                DrawTableCell(gfx, "ФИО", fontBold, margin + colNo, y, colName, rowHeight, true);
                DrawTableCell(gfx, "Оклад", fontBold, margin + colNo + colName, y, colSalary, rowHeight, true);
                DrawTableCell(gfx, "Премия", fontBold, margin + colNo + colName + colSalary, y, colBonus, rowHeight, true);
                DrawTableCell(gfx, "Начисл.", fontBold, margin + colNo + colName + colSalary + colBonus, y, colAccrued, rowHeight, true);
                DrawTableCell(gfx, "НДФЛ", fontBold, margin + colNo + colName + colSalary + colBonus + colAccrued, y, colTax, rowHeight, true);
                DrawTableCell(gfx, "К выплате", fontBold, margin + colNo + colName + colSalary + colBonus + colAccrued + colTax, y, colNet, rowHeight, true);
                y += rowHeight;

                int index = 1;
                foreach (var row in report.Rows)
                {
                    DrawTableCell(gfx, index.ToString(), fontNormal, margin, y, colNo, rowHeight, true);
                    DrawTableCell(gfx, row.FullName, fontNormal, margin + colNo, y, colName, rowHeight, true);
                    DrawTableCell(gfx, FormatMoney(row.Salary), fontNormal, margin + colNo + colName, y, colSalary, rowHeight, true);
                    DrawTableCell(gfx, FormatMoney(row.Bonus), fontNormal, margin + colNo + colName + colSalary, y, colBonus, rowHeight, true);
                    DrawTableCell(gfx, FormatMoney(row.Accrued), fontNormal, margin + colNo + colName + colSalary + colBonus, y, colAccrued, rowHeight, true);
                    DrawTableCell(gfx, FormatMoney(row.Tax), fontNormal, margin + colNo + colName + colSalary + colBonus + colAccrued, y, colTax, rowHeight, true);
                    DrawTableCell(gfx, FormatMoney(row.NetPay), fontNormal, margin + colNo + colName + colSalary + colBonus + colAccrued + colTax, y, colNet, rowHeight, true);
                    y += rowHeight;
                    index++;
                }

                DrawTableCell(gfx, "Итого:", fontBold, margin, y, colNo + colName, rowHeight, true);
                DrawTableCell(gfx, "", fontBold, margin + colNo + colName, y, colSalary, rowHeight, true);
                DrawTableCell(gfx, "", fontBold, margin + colNo + colName + colSalary, y, colBonus, rowHeight, true);
                DrawTableCell(gfx, FormatMoney(report.TotalAccrued), fontBold, margin + colNo + colName + colSalary + colBonus, y, colAccrued, rowHeight, true);
                DrawTableCell(gfx, FormatMoney(report.TotalTax), fontBold, margin + colNo + colName + colSalary + colBonus + colAccrued, y, colTax, rowHeight, true);
                DrawTableCell(gfx, FormatMoney(report.TotalNetPay), fontBold, margin + colNo + colName + colSalary + colBonus + colAccrued + colTax, y, colNet, rowHeight, true);
                y += rowHeight + 20;

                gfx.DrawString(
                    $"Всего начислено: {FormatMoney(report.TotalAccrued)} руб.    " +
                    $"НДФЛ: {FormatMoney(report.TotalTax)} руб.    " +
                    $"К выплате: {FormatMoney(report.TotalNetPay)} руб.",
                    fontNormal, XBrushes.Black,
                    new XRect(margin, y, contentWidth, 16), XStringFormats.TopLeft);
                y += 36;

                double signLineWidth = 180;
                gfx.DrawLine(XPens.Black, margin, y, margin + signLineWidth, y);
                y += 8;
                gfx.DrawString(AccountantTitle, fontSmall, XBrushes.Black,
                    new XRect(margin, y, signLineWidth, 14), XStringFormats.TopCenter);

                gfx.DrawString(DateTime.Now.ToString("dd.MM.yyyy", culture),
                    fontSmall, XBrushes.Black,
                    new XRect(margin, y, contentWidth, 14), XStringFormats.TopRight);
            }

            document.Save(filePath);
            return filePath;
        }

        private static string FormatMoney(decimal value)
        {
            return value.ToString("N2", CultureInfo.GetCultureInfo("ru-RU"));
        }

        private static void DrawTableCell(
            XGraphics gfx, string text, XFont font,
            double x, double y, double width, double height, bool border)
        {
            var rect = new XRect(x, y, width, height);
            if (border)
                gfx.DrawRectangle(XPens.Black, rect);

            var format = new XStringFormat
            {
                Alignment = XStringAlignment.Near,
                LineAlignment = XLineAlignment.Center
            };

            gfx.DrawString(text ?? string.Empty, font, XBrushes.Black, rect, format);
        }
    }
}
