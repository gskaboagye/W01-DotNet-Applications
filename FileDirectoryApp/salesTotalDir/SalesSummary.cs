using System.Text;

namespace FileDirectoryApp
{
    public static class SalesSummary
    {
        public static void GenerateSalesSummaryReport(
            string salesDirectory,
            string outputFile)
        {
            var files = Directory.GetFiles(salesDirectory, "*.txt");

            decimal grandTotal = 0;

            StringBuilder report = new StringBuilder();

            report.AppendLine("Sales Summary");
            report.AppendLine("----------------------------");

            List<(string FileName, decimal Total)> details = new();

            foreach (var file in files)
            {
                decimal fileTotal = 0;

                foreach (var line in File.ReadAllLines(file))
                {
                    if (decimal.TryParse(line, out decimal amount))
                    {
                        fileTotal += amount;
                    }
                }

                grandTotal += fileTotal;

                details.Add((Path.GetFileName(file), fileTotal));
            }

            report.AppendLine($"Total Sales: {grandTotal:C}");

            report.AppendLine();

            report.AppendLine("Details:");

            foreach (var detail in details)
            {
                report.AppendLine(
                    $"{detail.FileName}: {detail.Total:C}");
            }

            File.WriteAllText(outputFile, report.ToString());

            Console.WriteLine(report.ToString());

            Console.WriteLine();
            Console.WriteLine($"Report saved to:");

            Console.WriteLine(outputFile);
        }
    }
}