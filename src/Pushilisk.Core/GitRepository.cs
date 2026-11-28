namespace Pushilisk.Core;

public sealed record StatusEntry(char IndexStatus, char WorkTreeStatus, string Path, string? OriginalPath = null);

public sealed class GitRepository(string path, GitProcess? git = null)
{
    private readonly GitProcess _git = git ?? new();

    public async Task<IReadOnlyList<StatusEntry>> GetStatusAsync(CancellationToken cancellationToken = default)
    {
        var result = await _git.RunAsync(path,
            ["--no-optional-locks", "status", "--porcelain=v1", "-z", "--untracked-files=all"], cancellationToken);
        if (result.ExitCode != 0) throw new GitException(result.ExitCode, result.StandardError);
        return PorcelainStatus.Parse(result.StandardOutput);
    }
}

public static class PorcelainStatus
{
    /// <summary>In -z mode paths are literal; rename destination precedes its original path.</summary>
    public static IReadOnlyList<StatusEntry> Parse(string output)
    {
        var entries = new List<StatusEntry>();
        var cursor = 0;
        string ReadField()
        {
            var end = output.IndexOf('\0', cursor);
            if (end < 0) throw new FormatException("Unterminated porcelain field.");
            var field = output[cursor..end];
            cursor = end + 1;
            return field;
        }
        while (cursor < output.Length)
        {
            var record = ReadField();
            if (record.Length < 4 || record[2] != ' ')
                throw new FormatException("Invalid porcelain status record.");
            var renamed = record[0] is 'R' or 'C' || record[1] is 'R' or 'C';
            var original = renamed ? ReadField() : null;
            if (original is { Length: 0 }) throw new FormatException("Empty rename source.");
            entries.Add(new(record[0], record[1], record[3..], original));
        }
        return entries;
    }
}
