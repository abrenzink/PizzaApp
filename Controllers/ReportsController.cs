using Microsoft.AspNetCore.Mvc;
using ContosoPizza.Services;

namespace ContosoPizza.Controllers; // 👈 ISSO É CRÍTICO

[ApiController]
[Route("reports")]
public class ReportsController : ControllerBase
{
    [HttpPost("sales-summary")]
    public IActionResult GenerateSalesSummary()
    {
        string salesDir = Path.Combine(
            Directory.GetCurrentDirectory(),
            "SalesData"
        );

        string reportPath = Path.Combine(
            salesDir,
            "sales-summary.txt"
        );

        SalesReportGenerator.GenerateSalesSummaryReport(
            salesDir,
            reportPath
        );

        return Ok("Sales summary generated");
    }
}
