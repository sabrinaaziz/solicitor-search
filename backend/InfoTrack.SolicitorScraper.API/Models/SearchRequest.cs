using System.ComponentModel.DataAnnotations;

namespace InfoTrack.SolicitorScraper.API.Models;

public class SearchRequest
{
    [Required, MinLength(1)]
    public required List<string> Locations { get; set; }
}

public class SolicitorDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Location { get; set; } = "";
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Website { get; set; }
    public string? EmailLink { get; set; }
    public string? Description { get; set; }
    public int? Rating { get; set; }
    public string? ProfileUrl { get; set; }
    public DateTime ScrapedAt { get; set; }

    public static SolicitorDto FromEntity(Solicitor s) => new()
    {
        Id = s.Id,
        Name = s.Name,
        Location = s.Location,
        Address = s.Address,
        Phone = s.Phone,
        Website = s.Website,
        EmailLink = s.EmailLink,
        Description = s.Description,
        Rating = s.Rating,
        ProfileUrl = s.ProfileUrl,
        ScrapedAt = s.ScrapedAt
    };
}

public class SearchResultDto
{
    public int HistoryId { get; set; }
    public DateTime SearchDate { get; set; }
    public List<string> Locations { get; set; } = [];
    public int TotalResults { get; set; }
    public List<SolicitorDto> Solicitors { get; set; } = [];
    public List<string> NewSolicitors { get; set; } = [];
}

public class SearchHistorySummaryDto
{
    public int Id { get; set; }
    public DateTime SearchDate { get; set; }
    public List<string> Locations { get; set; } = [];
    public int TotalResults { get; set; }
}
