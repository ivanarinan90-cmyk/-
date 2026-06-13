using System;
using System.Globalization;
using System.IO;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace Бухгалтерия.Helpers
{
    public static class ActPdfGenerator
    {
        private const string CompanyName = "ООО «Бухгалтерия»";
        private const string ExecutorTitle = "генеральный директор ООО «Бухгалтерия» Иванова М. П.";

        private static readonly Random Rng = new Random();
        private static readonly string[] Surnames =
        {
            "Петров", "Сидоров", "Козлов", "Новиков", "Морозов", "Волков", "Соколов",
            "Лебедев", "Кузнецов", "Попов", "Смирнов", "Васильев", "Михайлов", "Фёдоров",
            "Петрова", "Сидорова", "Козлова", "Новикова", "Морозова", "Волкова", "Соколова",
            "Лебедева", "Кузнецова", "Попова", "Смирнова", "Васильева", "Михайлова", "Фёдорова"
        };
        private static readonly string Initials = "АБВГДЕИКМНОПСТЮ";

        public static string GenerateServiceAct(
            int actNumber,
            DateTime actDate,
            string serviceName,
            decimal servicePrice,
            string comment)
        {
            string customerName = GenerateRandomRepresentativeName();
            string customerSignature = FormatSignatureName(customerName);
            string documentsFolder = GetDocumentsFolder();
            string fileName = $"Акт_{actNumber}_{actDate:yyyyMMdd}.pdf";
            string filePath = Path.Combine(documentsFolder, fileName);

            var document = new PdfDocument();
            document.Info.Title = "Акт оказания услуг";
            document.Info.Author = CompanyName;

            var page = document.AddPage();
            page.Size = PdfSharp.PageSize.A4;

            using (var gfx = XGraphics.FromPdfPage(page))
            {
                var fontTitle = new XFont("Times New Roman", 16, XFontStyle.Bold);
                var fontSubtitle = new XFont("Times New Roman", 12, XFontStyle.Regular);
                var fontNormal = new XFont("Times New Roman", 11, XFontStyle.Regular);
                var fontBold = new XFont("Times New Roman", 11, XFontStyle.Bold);
                var fontSmall = new XFont("Times New Roman", 10, XFontStyle.Regular);

                double margin = 60;
                double y = margin;
                double pageWidth = page.Width.Point;
                double contentWidth = pageWidth - margin * 2;

                gfx.DrawString("АКТ", fontTitle, XBrushes.Black,
                    new XRect(0, y, pageWidth, 24), XStringFormats.TopCenter);
                y += 28;

                gfx.DrawString("оказания услуг", fontSubtitle, XBrushes.Black,
                    new XRect(0, y, pageWidth, 20), XStringFormats.TopCenter);
                y += 24;

                gfx.DrawString(
                    $"по договору № {actNumber} от {actDate:dd.MM.yyyy}",
                    fontNormal, XBrushes.Black,
                    new XRect(0, y, pageWidth, 18), XStringFormats.TopCenter);
                y += 30;

                gfx.DrawString($"№ {actNumber}", fontNormal, XBrushes.Black,
                    new XRect(margin, y, 120, 18), XStringFormats.TopLeft);
                gfx.DrawString(actDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
                    fontNormal, XBrushes.Black,
                    new XRect(margin, y, contentWidth, 18), XStringFormats.TopRight);
                y += 28;

                string customerTitle = $"представитель «Заказчика» {customerName}";

                string intro =
                    "Мы, нижеподписавшиеся, «Исполнитель» " + ExecutorTitle +
                    " и " + customerTitle +
                    ", составили настоящий акт о том, что Исполнителем оказаны следующие услуги:";

                DrawWrappedText(gfx, intro, fontNormal, margin, ref y, contentWidth, 16);
                y += 12;

                double tableTop = y;
                double colNoWidth = 40;
                double colSumWidth = 90;
                double colNameWidth = contentWidth - colNoWidth - colSumWidth;
                double rowHeight = 24;

                DrawTableCell(gfx, "№", fontBold, margin, y, colNoWidth, rowHeight, true);
                DrawTableCell(gfx, "Наименование услуг", fontBold, margin + colNoWidth, y, colNameWidth, rowHeight, true);
                DrawTableCell(gfx, "Сумма, руб.", fontBold, margin + colNoWidth + colNameWidth, y, colSumWidth, rowHeight, true);
                y += rowHeight;

                string serviceDescription = serviceName;
                if (!string.IsNullOrWhiteSpace(comment))
                    serviceDescription += " (" + comment.Trim() + ")";

                DrawTableCell(gfx, "1", fontNormal, margin, y, colNoWidth, rowHeight, true);
                DrawTableCell(gfx, serviceDescription, fontNormal, margin + colNoWidth, y, colNameWidth, rowHeight, true);
                DrawTableCell(gfx, servicePrice.ToString("N2", CultureInfo.GetCultureInfo("ru-RU")),
                    fontNormal, margin + colNoWidth + colNameWidth, y, colSumWidth, rowHeight, true);
                y += rowHeight;

                DrawTableCell(gfx, "Итого:", fontBold, margin, y, colNoWidth + colNameWidth, rowHeight, true);
                DrawTableCell(gfx, servicePrice.ToString("N2", CultureInfo.GetCultureInfo("ru-RU")),
                    fontBold, margin + colNoWidth + colNameWidth, y, colSumWidth, rowHeight, true);
                y += rowHeight + 16;

                string conclusion =
                    "Услуги оказаны надлежащим образом, в установленный срок и в соответствии " +
                    "с иными требованиями и заданиями Заказчика.";
                DrawWrappedText(gfx, conclusion, fontNormal, margin, ref y, contentWidth, 16);
                y += 40;

                double signLineWidth = 180;
                gfx.DrawLine(XPens.Black, margin, y, margin + signLineWidth, y);
                gfx.DrawLine(XPens.Black, margin + contentWidth - signLineWidth, y,
                    margin + contentWidth, y);
                y += 8;
                gfx.DrawString("Иванова М.П.", fontSmall, XBrushes.Black,
                    new XRect(margin, y, signLineWidth, 16), XStringFormats.TopCenter);
                gfx.DrawString(customerSignature, fontSmall, XBrushes.Black,
                    new XRect(margin + contentWidth - signLineWidth, y, signLineWidth, 16),
                    XStringFormats.TopCenter);
            }

            document.Save(filePath);
            return filePath;
        }

        private static string GenerateRandomRepresentativeName()
        {
            string surname = Surnames[Rng.Next(Surnames.Length)];
            char firstInitial = Initials[Rng.Next(Initials.Length)];
            char middleInitial = Initials[Rng.Next(Initials.Length)];
            return $"{surname} {firstInitial}. {middleInitial}.";
        }

        private static string FormatSignatureName(string representativeName)
        {
            return representativeName.Replace(". ", ".");
        }

        public static string GetDocumentsFolder()
        {
            string projectFolder = Path.GetFullPath(
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Documents"));
            string runtimeFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Documents");

            Directory.CreateDirectory(projectFolder);
            Directory.CreateDirectory(runtimeFolder);

            return projectFolder;
        }

        private static void DrawTableCell(
            XGraphics gfx, string text, XFont font,
            double x, double y, double width, double height, bool border)
        {
            var rect = new XRect(x, y, width, height);
            if (border)
                gfx.DrawRectangle(XPens.Black, rect);

            gfx.DrawString(text, font, XBrushes.Black, rect, XStringFormats.CenterLeft);
        }

        private static void DrawWrappedText(
            XGraphics gfx, string text, XFont font,
            double x, ref double y, double maxWidth, double lineHeight)
        {
            var words = text.Split(' ');
            string line = string.Empty;

            foreach (string word in words)
            {
                string testLine = string.IsNullOrEmpty(line) ? word : line + " " + word;
                if (gfx.MeasureString(testLine, font).Width > maxWidth && !string.IsNullOrEmpty(line))
                {
                    gfx.DrawString(line, font, XBrushes.Black, new XPoint(x, y));
                    y += lineHeight;
                    line = word;
                }
                else
                {
                    line = testLine;
                }
            }

            if (!string.IsNullOrEmpty(line))
            {
                gfx.DrawString(line, font, XBrushes.Black, new XPoint(x, y));
                y += lineHeight;
            }
        }
    }
}
