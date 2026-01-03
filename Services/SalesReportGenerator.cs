using System.Globalization;

namespace ContosoPizza.Services;

public static class SalesReportGenerator
{
    public static void GenerateSalesSummaryReport(
        string salesDirectoryPath,
        string outputReportPath)
    {
        // 🔹 Create directory if it does not exist
        if (!Directory.Exists(salesDirectoryPath))
        {
            Directory.CreateDirectory(salesDirectoryPath);
        }

        var files = Directory.GetFiles(salesDirectoryPath, "*.txt");

        decimal grandTotal = 0;
        var details = new Dictionary<string, decimal>();

        foreach (var file in files)
        {
            decimal total = File.ReadAllLines(file)
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .Sum(l => decimal.Parse(l, CultureInfo.InvariantCulture));

            details[Path.GetFileName(file)] = total;
            grandTotal += total;
        }

        using var writer = new StreamWriter(outputReportPath);

        writer.WriteLine("Sales Summary");
        writer.WriteLine("----------------------------");
        writer.WriteLine($" Total Sales: {grandTotal:C}");
        writer.WriteLine();
        writer.WriteLine(" Details:");

        foreach (var item in details)
        {
            writer.WriteLine($"  {item.Key}: {item.Value:C}");
        }
    }
}
