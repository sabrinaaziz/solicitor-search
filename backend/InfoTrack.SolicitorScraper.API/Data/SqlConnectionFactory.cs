using Microsoft.Data.Sqlite;

namespace InfoTrack.SolicitorScraper.API.Data;

public class SqliteConnectionFactory(string connectionString) : IDbConnectionFactory
{
    public SqliteConnection Create() => new(connectionString);
}
