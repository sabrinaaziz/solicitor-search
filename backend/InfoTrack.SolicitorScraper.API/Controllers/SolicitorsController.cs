using InfoTrack.SolicitorScraper.API.Models;
using InfoTrack.SolicitorScraper.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace InfoTrack.SolicitorScraper.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class SolicitorsController(ISolicitorScraperService scraperService) : ControllerBase
{
    [HttpPost("search")]
    public async Task<IActionResult> Search([FromBody] SearchRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var result = await scraperService.ScrapeAndSaveAsync(request, ct);
        return Ok(result);
    }

    [HttpGet("locations")]
    public IActionResult GetDefaultLocations() => Ok(scraperService.GetDefaultLocations());

    [HttpGet("history")]
    public async Task<IActionResult> GetHistory(CancellationToken ct) =>
        Ok(await scraperService.GetHistoryAsync(ct));

    [HttpGet("history/{id:int}")]
    public async Task<IActionResult> GetHistoryById(int id, CancellationToken ct)
    {
        var result = await scraperService.GetHistoryByIdAsync(id, ct);
        return result is null ? NotFound() : Ok(result);
    }
}
