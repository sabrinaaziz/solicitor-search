using System.Net;
using System.Text.RegularExpressions;

namespace InfoTrack.SolicitorScraper.API.Services;

/// <summary>
/// Regex-only scraper for solicitors.com location pages (no third-party HTML parser by design).
///
/// Each firm on the page is a <c>&lt;div class="result-item"&gt;</c> (featured) or
/// <c>&lt;div class="result-item item-small"&gt;</c> (standard) block containing:
/// <list type="bullet">
///   <item><c>&lt;span class="h2"&gt;Firm name&lt;span class="rev-results"&gt;…(381)&lt;/span&gt;&lt;/span&gt;</c></item>
///   <item><c>&lt;a href="/firm.html" class="link-map"&gt;…&lt;address&gt;…&lt;/address&gt;&lt;/a&gt;</c></item>
///   <item><c>&lt;a href="tel:…"&gt;display number&lt;/a&gt;</c></item>
///   <item><c>&lt;p&gt;description&lt;/p&gt;</c></item>
///   <item>featured only: Email (enquiry-form.asp) and Website links</item>
/// </list>
/// </summary>
public static partial class HtmlParser
{
    private const string BaseUrl = "https://www.solicitors.com";

    private const RegexOptions Opts = RegexOptions.IgnoreCase | RegexOptions.Singleline;

    // One firm block: from its opening div up to the next firm, an ad banner, the footer note, or the sidebar.
    [GeneratedRegex(
        @"<div\s+class=""result-item[^""]*"">(?<body>.*?)(?=<div\s+class=""result-item|<div\s+class=""banner-block|<div\s+class=""pad-mob|</aside|<aside|\z)",
        Opts)]
    private static partial Regex ResultItemPattern();

    [GeneratedRegex(@"<span\s+class=""h2"">\s*(?<name>[^<]+)", Opts)]
    private static partial Regex NamePattern();

    [GeneratedRegex(@"class=""rev-results"">.*?\((?<count>\d{1,6})\)", Opts)]
    private static partial Regex RatingPattern();

    [GeneratedRegex(
        @"<a\s+[^>]*?href=""(?<url>[^""]+)""[^>]*class=""link-map""[^>]*>.*?<address>(?<address>.*?)</address>",
        Opts)]
    private static partial Regex AddressLinkPattern();

    [GeneratedRegex(@"<address>(?<address>.*?)</address>", Opts)]
    private static partial Regex AddressPattern();

    [GeneratedRegex(@"href=""tel:(?<raw>[^""]+)""[^>]*>(?<display>[^<]*)</a>", Opts)]
    private static partial Regex PhonePattern();

    [GeneratedRegex(@"<p>(?<text>.*?)</p>", Opts)]
    private static partial Regex DescriptionPattern();

    [GeneratedRegex(@"href=""(?<url>[^""]*enquiry-form\.asp[^""]*)""", Opts)]
    private static partial Regex EmailLinkPattern();

    [GeneratedRegex(@"<a\s+[^>]*?href=""(?<url>https?://[^""]+)""[^>]*>(?:\s*<i[^>]*></i>)?\s*Website\s*</a>", Opts)]
    private static partial Regex WebsitePattern();

    [GeneratedRegex(@"<[^>]+>")]
    private static partial Regex HtmlTagPattern();

    [GeneratedRegex(@"\s+")]
    private static partial Regex WhitespacePattern();

    [GeneratedRegex(@"[\s,]+$")]
    private static partial Regex TrailingSeparatorPattern();

    public static IEnumerable<ScrapedSolicitor> ParseSolicitors(string html, string location)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (Match item in ResultItemPattern().Matches(html))
        {
            var body = item.Groups["body"].Value;

            var name = CleanText(Capture(NamePattern(), body, "name"));
            if (string.IsNullOrEmpty(name)) continue;

            string? profileUrl = null;
            string? address;
            var addressLink = AddressLinkPattern().Match(body);
            if (addressLink.Success)
            {
                profileUrl = ToAbsoluteUrl(addressLink.Groups["url"].Value);
                address = addressLink.Groups["address"].Value;
            }
            else
            {
                address = Capture(AddressPattern(), body, "address");
            }
            address = TrailingSeparatorPattern().Replace(CleanText(address), string.Empty);

            string? phone = null;
            var phoneMatch = PhonePattern().Match(body);
            if (phoneMatch.Success)
            {
                var display = CleanText(phoneMatch.Groups["display"].Value);
                phone = display.Length > 0 ? display : WebUtility.HtmlDecode(phoneMatch.Groups["raw"].Value).Trim();
            }

            if (!seen.Add($"{name}|{address}|{phone}")) continue;

            int? rating = int.TryParse(Capture(RatingPattern(), body, "count"), out var r) ? r : null;
            var emailLink = Capture(EmailLinkPattern(), body, "url");
            var website = Capture(WebsitePattern(), body, "url");

            yield return new ScrapedSolicitor
            {
                Name = name,
                Location = location,
                Phone = phone,
                Address = NullIfEmpty(address),
                Description = NullIfEmpty(CleanText(Capture(DescriptionPattern(), body, "text"))),
                Website = website is null ? null : WebUtility.HtmlDecode(website),
                EmailLink = emailLink is null ? null : ToAbsoluteUrl(emailLink),
                Rating = rating,
                ProfileUrl = profileUrl
            };
        }
    }

    private static string? Capture(Regex pattern, string input, string group)
    {
        var m = pattern.Match(input);
        return m.Success ? m.Groups[group].Value : null;
    }

    private static string ToAbsoluteUrl(string url)
    {
        url = WebUtility.HtmlDecode(url).Trim();
        if (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            return url;
        return BaseUrl + (url.StartsWith('/') ? url : "/" + url);
    }

    private static string CleanText(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;
        text = HtmlTagPattern().Replace(text, " ");
        text = WebUtility.HtmlDecode(text);
        return WhitespacePattern().Replace(text, " ").Trim();
    }

    private static string? NullIfEmpty(string s) => s.Length == 0 ? null : s;
}

public class ScrapedSolicitor
{
    public required string Name { get; set; }
    public required string Location { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? Description { get; set; }
    public string? Website { get; set; }
    public string? EmailLink { get; set; }
    public int? Rating { get; set; }
    public string? ProfileUrl { get; set; }
}
