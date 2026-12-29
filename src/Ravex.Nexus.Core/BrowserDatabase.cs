using Microsoft.Data.Sqlite;

namespace Ravex.Nexus.Core;

public sealed class BrowserDatabase : IAsyncDisposable
{
    private readonly SqliteConnection _connection;

    public BrowserDatabase(string databasePath)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(databasePath)!);
        _connection = new SqliteConnection($"Data Source={databasePath}");
    }

    public async Task InitializeAsync()
    {
        await _connection.OpenAsync();
        await ExecuteAsync("""
            CREATE TABLE IF NOT EXISTS bookmarks (
                id TEXT PRIMARY KEY,
                title TEXT NOT NULL,
                url TEXT NOT NULL,
                created_utc TEXT NOT NULL
            );
            CREATE UNIQUE INDEX IF NOT EXISTS ux_bookmarks_url ON bookmarks(url);

            CREATE TABLE IF NOT EXISTS history (
                id TEXT PRIMARY KEY,
                title TEXT NOT NULL,
                url TEXT NOT NULL,
                visited_utc TEXT NOT NULL
            );
            CREATE INDEX IF NOT EXISTS ix_history_visited ON history(visited_utc DESC);

            CREATE TABLE IF NOT EXISTS settings (
                key TEXT PRIMARY KEY,
                value TEXT NOT NULL
            );
            """);
    }

    public async Task AddBookmarkAsync(string title, string url)
    {
        await using var command = _connection.CreateCommand();
        command.CommandText = """
            INSERT OR REPLACE INTO bookmarks(id, title, url, created_utc)
            VALUES($id, $title, $url, $created);
            """;
        command.Parameters.AddWithValue("$id", Guid.NewGuid().ToString("N"));
        command.Parameters.AddWithValue("$title", title);
        command.Parameters.AddWithValue("$url", url);
        command.Parameters.AddWithValue("$created", DateTimeOffset.UtcNow.ToString("O"));
        await command.ExecuteNonQueryAsync();
    }

    public async Task RemoveBookmarkAsync(string url)
    {
        await using var command = _connection.CreateCommand();
        command.CommandText = "DELETE FROM bookmarks WHERE url=$url;";
        command.Parameters.AddWithValue("$url", url);
        await command.ExecuteNonQueryAsync();
    }

    public async Task<IReadOnlyList<Bookmark>> GetBookmarksAsync()
    {
        var result = new List<Bookmark>();
        await using var command = _connection.CreateCommand();
        command.CommandText = "SELECT id,title,url,created_utc FROM bookmarks ORDER BY created_utc DESC;";
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            result.Add(new Bookmark(
                Guid.Parse(reader.GetString(0)),
                reader.GetString(1),
                reader.GetString(2),
                DateTimeOffset.Parse(reader.GetString(3))));
        }
        return result;
    }

    public async Task<bool> IsBookmarkedAsync(string url)
    {
        await using var command = _connection.CreateCommand();
        command.CommandText = "SELECT 1 FROM bookmarks WHERE url=$url LIMIT 1;";
        command.Parameters.AddWithValue("$url", url);
        return await command.ExecuteScalarAsync() is not null;
    }

    public async Task AddHistoryAsync(string title, string url)
    {
        await using var command = _connection.CreateCommand();
        command.CommandText = """
            INSERT INTO history(id,title,url,visited_utc)
            VALUES($id,$title,$url,$visited);
            """;
        command.Parameters.AddWithValue("$id", Guid.NewGuid().ToString("N"));
        command.Parameters.AddWithValue("$title", title);
        command.Parameters.AddWithValue("$url", url);
        command.Parameters.AddWithValue("$visited", DateTimeOffset.UtcNow.ToString("O"));
        await command.ExecuteNonQueryAsync();
    }

    public async Task<IReadOnlyList<HistoryEntry>> GetHistoryAsync(int limit = 500)
    {
        var result = new List<HistoryEntry>();
        await using var command = _connection.CreateCommand();
        command.CommandText = "SELECT id,title,url,visited_utc FROM history ORDER BY visited_utc DESC LIMIT $limit;";
        command.Parameters.AddWithValue("$limit", Math.Clamp(limit, 1, 5000));
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            result.Add(new HistoryEntry(
                Guid.Parse(reader.GetString(0)),
                reader.GetString(1),
                reader.GetString(2),
                DateTimeOffset.Parse(reader.GetString(3))));
        }
        return result;
    }

    public async Task ClearHistoryAsync()
    {
        await ExecuteAsync("DELETE FROM history;");
    }

    public async Task SetSettingAsync(string key, string value)
    {
        await using var command = _connection.CreateCommand();
        command.CommandText = "INSERT OR REPLACE INTO settings(key,value) VALUES($key,$value);";
        command.Parameters.AddWithValue("$key", key);
        command.Parameters.AddWithValue("$value", value);
        await command.ExecuteNonQueryAsync();
    }

    public async Task<string?> GetSettingAsync(string key)
    {
        await using var command = _connection.CreateCommand();
        command.CommandText = "SELECT value FROM settings WHERE key=$key;";
        command.Parameters.AddWithValue("$key", key);
        return (await command.ExecuteScalarAsync()) as string;
    }

    private async Task ExecuteAsync(string sql)
    {
        await using var command = _connection.CreateCommand();
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync();
    }

    public async ValueTask DisposeAsync()
    {
        await _connection.DisposeAsync();
    }
}
