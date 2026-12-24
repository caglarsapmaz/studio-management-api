using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

// Tahsilat raporu isteğini servise iletir; tarih verilmezse bugün kullanılır.
[ApiController]
[Route("api/reports")]
public class ReportsController(ReportService service) : ControllerBase
{
    [HttpGet("getCollectionReport")]
    public ActionResult<CollectionReportDto> GetCollectionReport([FromQuery] DateOnly? date)
    {
        return Ok(service.GetCollectionReport(date));
    }
}
