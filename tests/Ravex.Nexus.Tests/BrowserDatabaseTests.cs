using Ravex.Nexus.Core;
using Xunit;

namespace Ravex.Nexus.Tests;

public class BrowserDatabaseTests
{
    [Fact]
    public async Task BookmarksAndHistory_PersistAndClear()
    {
        var path = Path.Combine(Path.GetTempPath(), "ravex-tests-" + Guid.NewGuid().ToString("N"), "browser.sqlite");
        await using (var database = new BrowserDatabase(path))
        {
            await database.InitializeAsync();

            await database.AddBookmarkAsync("GitHub", "https://github.com");
            await database.AddHistoryAsync("GitHub", "https://github.com");

            Assert.True(await database.IsBookmarkedAsync("https://github.com"));
            Assert.Single(await database.GetBookmarksAsync());
            Assert.Single(await database.GetHistoryAsync());

            await database.ClearHistoryAsync();
            Assert.Empty(await database.GetHistoryAsync());

            await database.RemoveBookmarkAsync("https://github.com");
            Assert.False(await database.IsBookmarkedAsync("https://github.com"));
        }

        Directory.Delete(Path.GetDirectoryName(path)!, recursive: true);
    }
}
