namespace InfoTrack.SolicitorScraper.API.Models;

public class SearchHistory
{
    public int Id { get; set; }
    public DateTime SearchDate { get; set; } = DateTime.UtcNow;
    public required string LocationsJson { get; set; }
    public int TotalResults { get; set; }
    public List<Solicitor> Solicitors { get; set; } = [];
}
