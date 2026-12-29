namespace Ravex.Nexus.Core;

public sealed record Bookmark(Guid Id, string Title, string Url, DateTimeOffset CreatedUtc);

public sealed record HistoryEntry(Guid Id, string Title, string Url, DateTimeOffset VisitedUtc);

public sealed record BrowserSetting(string Key, string Value);
