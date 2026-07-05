using FileDirectoryApp;

string salesDirectory =
    Path.Combine(Directory.GetCurrentDirectory(), "salesTotalDir");

string outputFile =
    Path.Combine(
        Directory.GetCurrentDirectory(),
        "SalesSummaryReport.txt");

SalesSummary.GenerateSalesSummaryReport(
    salesDirectory,
    outputFile);

Console.WriteLine();

Console.WriteLine("Done.");