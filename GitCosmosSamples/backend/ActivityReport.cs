using System;
using System.Collections.Generic;
using System.Linq;

namespace GitCosmosSamples.Reports;

public sealed record ActivityEntry(string User, string Action, DateTimeOffset CreatedAt);

public sealed class ActivityReport
{
    public IReadOnlyList<ActivityEntry> FilterByUser(
        IEnumerable<ActivityEntry> entries, string user)
    {
        return entries
            .Where(entry => entry.User.Equals(user, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(entry => entry.CreatedAt)
            .ToArray();
    }

    public IReadOnlyDictionary<string, int> CountByAction(IEnumerable<ActivityEntry> entries)
    {
        return entries
            .GroupBy(entry => entry.Action)
            .ToDictionary(group => group.Key, group => group.Count());
    }

    public string Describe(ActivityEntry entry)
    {
        return $"{entry.CreatedAt:yyyy-MM-dd HH:mm} | {entry.User} | {entry.Action}";
    }

    public string Export(IEnumerable<ActivityEntry> entries)
    {
        var rows = entries
            .OrderBy(entry => entry.CreatedAt)
            .Select(Describe);

        return string.Join(Environment.NewLine, rows);
    }

    public bool HasRecentActivity(IEnumerable<ActivityEntry> entries, DateTimeOffset now)
    {
        var threshold = now.AddHours(-24);
        return entries.Any(entry => entry.CreatedAt >= threshold && entry.CreatedAt <= now);
    }
}
