using Microsoft.Data.Sqlite;

namespace InfoTrack.SolicitorScraper.API.Data;

public interface IDbConnectionFactory
{
    SqliteConnection Create();
}
