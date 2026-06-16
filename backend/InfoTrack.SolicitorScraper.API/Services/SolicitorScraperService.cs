using System.Text.Json;
using InfoTrack.SolicitorScraper.API.Data;
using InfoTrack.SolicitorScraper.API.Models;

namespace InfoTrack.SolicitorScraper.API.Services;

public class SolicitorScraperService(
    IHttpClientFactory httpClientFactory,
    ISolicitorRepository repository,
    ILogger<SolicitorScraperService> logger) : ISolicitorScraperService
{
    private static readonly IReadOnlyList<string> DefaultLocations =
    [
        "London", "Birmingham", "Leeds", "Manchester",
        "Sheffield", "Bradford", "Liverpool", "Bristol"
    ];

    private const string UrlTemplate = "https://www.solicitors.com/conveyancing+{0}.html";

    public async Task<SearchResultDto> ScrapeAndSaveAsync(SearchRequest request, CancellationToken ct = default)
    {
        var locations = request.Locations
            .Select(l => l.Trim())
            .Where(l => !string.IsNullOrEmpty(l))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        logger.LogInformation("Scraping {Count} location(s): {Locations}", locations.Count, string.Join(", ", locations));

        var throttle = new SemaphoreSlim(3, 3);
        var tasks = locations.Select(loc => ScrapeLocationAsync(loc, throttle, ct));
        var allScraped = (await Task.WhenAll(tasks)).SelectMany(x => x).ToList();

        logger.LogInformation("Done. {Count} solicitors found.", allScraped.Count);

        var previousNames = await repository.GetAllSolicitorNamesAsync(ct);
        var newNames = allScraped
            .Select(s => s.Name)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Where(n => !previousNames.Contains(n))
            .ToList();

        var now = DateTime.UtcNow;
        var solicitorEntities = allScraped.Select(s => ToEntity(s, now)).ToList();
        var locationsJson = JsonSerializer.Serialize(locations);

        var historyId = await repository.SaveSearchAsync(now, locationsJson, allScraped.Count, solicitorEntities, ct);

        return new SearchResultDto
        {
            HistoryId = historyId,
            SearchDate = now,
            Locations = locations,
            TotalResults = allScraped.Count,
            NewSolicitors = newNames,
            Solicitors = solicitorEntities.Select(SolicitorDto.FromEntity).ToList()
        };
    }

    public async Task<List<SearchHistorySummaryDto>> GetHistoryAsync(CancellationToken ct = default)
    {
        var histories = await repository.GetAllHistoriesAsync(ct);

        return histories.Select(h => new SearchHistorySummaryDto
        {
            Id = h.Id,
            SearchDate = h.SearchDate,
            Locations = DeserializeLocations(h.LocationsJson),
            TotalResults = h.TotalResults
        }).ToList();
    }

    public async Task<SearchResultDto?> GetHistoryByIdAsync(int id, CancellationToken ct = default)
    {
        var history = await repository.GetHistoryByIdAsync(id, ct);
        if (history is null) return null;

        return new SearchResultDto
        {
            HistoryId = history.Id,
            SearchDate = history.SearchDate,
            Locations = DeserializeLocations(history.LocationsJson),
            TotalResults = history.TotalResults,
            NewSolicitors = [],
            Solicitors = history.Solicitors.Select(SolicitorDto.FromEntity).ToList()
        };
    }

    public IReadOnlyList<string> GetDefaultLocations() => DefaultLocations;

    private async Task<List<ScrapedSolicitor>> ScrapeLocationAsync(
        string location, SemaphoreSlim throttle, CancellationToken ct)
    {
        await throttle.WaitAsync(ct);
        try
        {
            var url = string.Format(UrlTemplate, Uri.EscapeDataString(location.ToLower()));
            var client = httpClientFactory.CreateClient("SolicitorsScraper");
            var html = await client.GetStringAsync(url, ct);
            var results = HtmlParser.ParseSolicitors(html, location).ToList();
            logger.LogDebug("{Location}: {Count} solicitors", location, results.Count);
            return results;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to scrape {Location}", location);
            return [];
        }
        finally
        {
            throttle.Release();
        }
    }

    private static Solicitor ToEntity(ScrapedSolicitor s, DateTime scrapedAt) => new()
    {
        Name = s.Name,
        Location = s.Location,
        Address = s.Address,
        Phone = s.Phone,
        Website = s.Website,
        EmailLink = s.EmailLink,
        Description = s.Description,
        Rating = s.Rating,
        ProfileUrl = s.ProfileUrl,
        ScrapedAt = scrapedAt
    };

    private static List<string> DeserializeLocations(string json)
    {
        try { return JsonSerializer.Deserialize<List<string>>(json) ?? []; }
        catch { return []; }
    }
}
