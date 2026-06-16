using InfoTrack.SolicitorScraper.API.Models;

namespace InfoTrack.SolicitorScraper.API.Services;

public interface ISolicitorScraperService
{
    Task<SearchResultDto> ScrapeAndSaveAsync(SearchRequest request, CancellationToken ct = default);
    Task<List<SearchHistorySummaryDto>> GetHistoryAsync(CancellationToken ct = default);
    Task<SearchResultDto?> GetHistoryByIdAsync(int id, CancellationToken ct = default);
    IReadOnlyList<string> GetDefaultLocations();
}
