using Microsoft.Data.Sqlite;
using InfoTrack.SolicitorScraper.API.Models;

namespace InfoTrack.SolicitorScraper.API.Data;

public class SolicitorRepository(IDbConnectionFactory connectionFactory) : ISolicitorRepository
{
    public async Task<HashSet<string>> GetAllSolicitorNamesAsync(CancellationToken ct = default)
    {
        await using var conn = connectionFactory.Create();
        await conn.OpenAsync(ct);

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Name FROM Solicitors";

        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
            names.Add(reader.GetString(0));

        return names;
    }

    public async Task<int> SaveSearchAsync(
        DateTime searchDate, string locationsJson, int totalResults,
        IEnumerable<Solicitor> solicitors, CancellationToken ct = default)
    {
        await using var conn = connectionFactory.Create();
        await conn.OpenAsync(ct);
        using var tx = conn.BeginTransaction();

        try
        {
            int historyId;

            await using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"
                    INSERT INTO SearchHistories (SearchDate, LocationsJson, TotalResults)
                    VALUES (@SearchDate, @LocationsJson, @TotalResults);
                    SELECT last_insert_rowid();";
                cmd.Parameters.AddWithValue("@SearchDate", searchDate.ToString("O"));
                cmd.Parameters.AddWithValue("@LocationsJson", locationsJson);
                cmd.Parameters.AddWithValue("@TotalResults", totalResults);
                historyId = Convert.ToInt32(await cmd.ExecuteScalarAsync(ct));
            }

            foreach (var s in solicitors)
            {
                await using var cmd = conn.CreateCommand();
                cmd.Transaction = tx;
                cmd.CommandText = @"
                    INSERT INTO Solicitors
                        (SearchHistoryId, Name, Location, Address, Phone, Website,
                         EmailLink, Description, Rating, ProfileUrl, ScrapedAt)
                    VALUES
                        (@HistoryId, @Name, @Location, @Address, @Phone, @Website,
                         @EmailLink, @Description, @Rating, @ProfileUrl, @ScrapedAt);
                    SELECT last_insert_rowid();";
                cmd.Parameters.AddWithValue("@HistoryId", historyId);
                cmd.Parameters.AddWithValue("@Name", s.Name);
                cmd.Parameters.AddWithValue("@Location", s.Location);
                cmd.Parameters.AddWithValue("@Address", (object?)s.Address ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Phone", (object?)s.Phone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Website", (object?)s.Website ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@EmailLink", (object?)s.EmailLink ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Description", (object?)s.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Rating", (object?)s.Rating ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ProfileUrl", (object?)s.ProfileUrl ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ScrapedAt", s.ScrapedAt.ToString("O"));
                // Write the generated keys back so the caller can return them in the search response.
                s.Id = Convert.ToInt32(await cmd.ExecuteScalarAsync(ct));
                s.SearchHistoryId = historyId;
            }

            tx.Commit();
            return historyId;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public async Task<List<SearchHistory>> GetAllHistoriesAsync(CancellationToken ct = default)
    {
        await using var conn = connectionFactory.Create();
        await conn.OpenAsync(ct);

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, SearchDate, LocationsJson, TotalResults FROM SearchHistories ORDER BY SearchDate DESC";

        var histories = new List<SearchHistory>();
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            histories.Add(new SearchHistory
            {
                Id = reader.GetInt32(0),
                SearchDate = DateTime.Parse(reader.GetString(1)),
                LocationsJson = reader.GetString(2),
                TotalResults = reader.GetInt32(3)
            });
        }

        return histories;
    }

    public async Task<SearchHistory?> GetHistoryByIdAsync(int id, CancellationToken ct = default)
    {
        await using var conn = connectionFactory.Create();
        await conn.OpenAsync(ct);

        SearchHistory? history = null;

        await using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = "SELECT Id, SearchDate, LocationsJson, TotalResults FROM SearchHistories WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", id);

            await using var reader = await cmd.ExecuteReaderAsync(ct);
            if (await reader.ReadAsync(ct))
            {
                history = new SearchHistory
                {
                    Id = reader.GetInt32(0),
                    SearchDate = DateTime.Parse(reader.GetString(1)),
                    LocationsJson = reader.GetString(2),
                    TotalResults = reader.GetInt32(3)
                };
            }
        }

        if (history is null) return null;

        await using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = @"
                SELECT Id, SearchHistoryId, Name, Location, Address, Phone, Website,
                       EmailLink, Description, Rating, ProfileUrl, ScrapedAt
                FROM Solicitors WHERE SearchHistoryId = @HistoryId";
            cmd.Parameters.AddWithValue("@HistoryId", id);

            await using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
                history.Solicitors.Add(MapSolicitor(reader));
        }

        return history;
    }

    private static Solicitor MapSolicitor(SqliteDataReader r) => new()
    {
        Id = r.GetInt32(0),
        SearchHistoryId = r.GetInt32(1),
        Name = r.GetString(2),
        Location = r.GetString(3),
        Address = r.IsDBNull(4) ? null : r.GetString(4),
        Phone = r.IsDBNull(5) ? null : r.GetString(5),
        Website = r.IsDBNull(6) ? null : r.GetString(6),
        EmailLink = r.IsDBNull(7) ? null : r.GetString(7),
        Description = r.IsDBNull(8) ? null : r.GetString(8),
        Rating = r.IsDBNull(9) ? null : r.GetInt32(9),
        ProfileUrl = r.IsDBNull(10) ? null : r.GetString(10),
        ScrapedAt = DateTime.Parse(r.GetString(11))
    };
}
