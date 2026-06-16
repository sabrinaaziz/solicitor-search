using System.Text.RegularExpressions;

namespace InfoTrack.SolicitorScraper.API.Services;

public static class HtmlParser
{
    private static readonly Regex ScriptStylePattern = new(
        @"<(script|style)[^>]*>.*?</(script|style)>",
        RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);

    private static readonly Regex HtmlTagPattern = new(
        @"<[^>]+>", RegexOptions.Compiled);

    private static readonly Regex HeadingPattern = new(
        @"<h[23][^>]*>\s*(?:<a[^>]*>)?\s*([^<\r\n]{2,150}?)\s*(?:</a>)?\s*</h[23]>",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex StrongPattern = new(
        @"<strong[^>]*>\s*([^<]{2,150}?)\s*</strong>",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex PhoneHrefPattern = new(
        @"href=[""']tel:([^""']+)[""'][^>]*>([^<]*)</a>",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex ProfileUrlPattern = new(
        @"href=[""'](https://www\.solicitors\.com/(?!conveyancing|counties|specialists|enquiry|advertise|contact|privacy|cookie|appointing|work-experience)[a-z0-9\-'_]+\.html)[""'][^>]*>([^<]{3,300})</a>",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex AnyProfileLinkPattern = new(
        @"href=[""'](https://www\.solicitors\.com/[^""'#?]{3,80}\.html)[""'][^>]*>([^<]{5,300})</a>",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex WebsiteLinkPattern = new(
        @"href=[""'](https?://(?!www\.solicitors\.com|www\.national-accident-helpline)[^""']{5,500})[""']>(?:Website|website)</a>",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex EmailLinkPattern = new(
        @"href=[""']((?:https?://www\.solicitors\.com)?/enquiry-form\.asp[^""']*)[""']>Email</a>",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex RatingPattern = new(
        @"\((\d{1,5})\)", RegexOptions.Compiled);

    private static readonly Regex UkPostcodePattern = new(
        @"[A-Z]{1,2}\d{1,2}[A-Z]?\s*\d[A-Z]{2}",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex ParagraphPattern = new(
        @"<p[^>]*>\s*([^<]{20,}?)\s*</p>",
        RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);

    public static IEnumerable<ScrapedSolicitor> ParseSolicitors(string html, string location)
    {
        html = ScriptStylePattern.Replace(html, string.Empty);
        html = ExtractResultsSection(html);

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (Match phoneMatch in PhoneHrefPattern.Matches(html))
        {
            var rawPhone = phoneMatch.Groups[1].Value.Trim().Replace(" ", "").Replace("-", "");
            var pos = phoneMatch.Index;

            var backStart = Math.Max(0, pos - 1200);
            var backHtml = html[backStart..pos];
            var fwdEnd = Math.Min(html.Length, pos + phoneMatch.Length + 1600);
            var fwdHtml = html[(pos + phoneMatch.Length)..fwdEnd];

            var name = ExtractLastHeading(backHtml) ?? ExtractLastStrong(backHtml);
            if (string.IsNullOrWhiteSpace(name)) continue;

            name = CleanText(name);
            if (!seen.Add($"{name}|{rawPhone}")) continue;

            var (profileUrl, address) = ExtractProfileInfo(backHtml + fwdHtml);

            yield return new ScrapedSolicitor
            {
                Name = name,
                Location = location,
                Phone = phoneMatch.Groups[2].Value.Trim() is { Length: > 0 } d ? d : rawPhone,
                Address = CleanText(address),
                Description = CleanText(ExtractFirstParagraph(fwdHtml)),
                Website = ExtractWebsite(fwdHtml),
                EmailLink = ExtractEmailLink(fwdHtml),
                Rating = ExtractLastRating(backHtml),
                ProfileUrl = profileUrl
            };
        }
    }

    private static string ExtractResultsSection(string html)
    {
        var startMarkers = new[] { "Search Results", "<h5>Search", "<h4>Search", "id=\"results\"" };
        foreach (var marker in startMarkers)
        {
            var idx = html.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
            if (idx >= 0) { html = html[idx..]; break; }
        }

        var endMarkers = new[] { "Areas of law in", "id=\"footer\"", "<footer" };
        foreach (var marker in endMarkers)
        {
            var idx = html.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
            if (idx > 0) { html = html[..idx]; break; }
        }

        return html;
    }

    private static string? ExtractLastHeading(string html)
    {
        string? last = null;
        foreach (Match m in HeadingPattern.Matches(html)) last = m.Groups[1].Value;
        return last;
    }

    private static string? ExtractLastStrong(string html)
    {
        string? last = null;
        foreach (Match m in StrongPattern.Matches(html)) last = m.Groups[1].Value;
        return last;
    }

    private static int? ExtractLastRating(string html)
    {
        int? last = null;
        foreach (Match m in RatingPattern.Matches(html))
            if (int.TryParse(m.Groups[1].Value, out var r)) last = r;
        return last;
    }

    private static (string? profileUrl, string? address) ExtractProfileInfo(string html)
    {
        string? profileUrl = null;
        string? address = null;
        string? commaFallback = null;

        foreach (Match m in ProfileUrlPattern.Matches(html))
        {
            var url = m.Groups[1].Value.Trim();
            var text = m.Groups[2].Value.Trim();
            profileUrl ??= url;
            if (UkPostcodePattern.IsMatch(text))
            {
                address = text;
                profileUrl = url;
                break;
            }
            if (commaFallback == null && text.Contains(','))
                commaFallback = text;
        }

        if (address == null)
        {
            foreach (Match m in AnyProfileLinkPattern.Matches(html))
            {
                var url = m.Groups[1].Value.Trim();
                var text = m.Groups[2].Value.Trim();
                profileUrl ??= url;
                if (UkPostcodePattern.IsMatch(text))
                {
                    address = text;
                    profileUrl = url;
                    break;
                }
                if (commaFallback == null && text.Contains(','))
                    commaFallback = text;
            }
        }

        return (profileUrl, address ?? commaFallback);
    }

    private static string? ExtractFirstParagraph(string html)
    {
        var m = ParagraphPattern.Match(html);
        return m.Success ? m.Groups[1].Value : null;
    }

    private static string? ExtractWebsite(string html)
    {
        var m = WebsiteLinkPattern.Match(html);
        return m.Success ? m.Groups[1].Value.Trim() : null;
    }

    private static string? ExtractEmailLink(string html)
    {
        var m = EmailLinkPattern.Match(html);
        return m.Success ? m.Groups[1].Value.Trim() : null;
    }

    private static string CleanText(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;
        text = HtmlTagPattern.Replace(text, " ");
        return Regex.Replace(text, @"\s+", " ").Trim();
    }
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
