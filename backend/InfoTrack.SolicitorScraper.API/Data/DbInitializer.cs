namespace InfoTrack.SolicitorScraper.API.Data;

public class DbInitializer(IDbConnectionFactory connectionFactory)
{
    public async Task InitialiseAsync()
    {
        await using var conn = connectionFactory.Create();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS SearchHistories (
                Id            INTEGER PRIMARY KEY AUTOINCREMENT,
                SearchDate    TEXT    NOT NULL,
                LocationsJson TEXT    NOT NULL,
                TotalResults  INTEGER NOT NULL DEFAULT 0
            );

            CREATE TABLE IF NOT EXISTS Solicitors (
                Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                SearchHistoryId INTEGER NOT NULL REFERENCES SearchHistories(Id) ON DELETE CASCADE,
                Name            TEXT    NOT NULL,
                Location        TEXT    NOT NULL,
                Address         TEXT,
                Phone           TEXT,
                Website         TEXT,
                EmailLink       TEXT,
                Description     TEXT,
                Rating          INTEGER,
                ProfileUrl      TEXT,
                ScrapedAt       TEXT    NOT NULL
            );

            CREATE INDEX IF NOT EXISTS IX_Solicitors_HistoryId ON Solicitors(SearchHistoryId);
            CREATE INDEX IF NOT EXISTS IX_Solicitors_Name      ON Solicitors(Name);
            """;

        await cmd.ExecuteNonQueryAsync();
    }
}
