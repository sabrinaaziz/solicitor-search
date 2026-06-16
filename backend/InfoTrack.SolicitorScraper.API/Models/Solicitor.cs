namespace InfoTrack.SolicitorScraper.API.Models;

public class Solicitor
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Location { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Website { get; set; }
    public string? EmailLink { get; set; }
    public string? Description { get; set; }
    public int? Rating { get; set; }
    public string? ProfileUrl { get; set; }
    public DateTime ScrapedAt { get; set; } = DateTime.UtcNow;

    public int SearchHistoryId { get; set; }
}
