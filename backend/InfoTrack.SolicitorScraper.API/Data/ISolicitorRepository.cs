using InfoTrack.SolicitorScraper.API.Models;

namespace InfoTrack.SolicitorScraper.API.Data;

public interface ISolicitorRepository
{
    Task<HashSet<string>> GetAllSolicitorNamesAsync(CancellationToken ct = default);
    Task<int> SaveSearchAsync(DateTime searchDate, string locationsJson, int totalResults, IEnumerable<Solicitor> solicitors, CancellationToken ct = default);
    Task<List<SearchHistory>> GetAllHistoriesAsync(CancellationToken ct = default);
    Task<SearchHistory?> GetHistoryByIdAsync(int id, CancellationToken ct = default);
}
