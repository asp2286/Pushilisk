using Pushilisk.Core;

namespace Pushilisk.Core.Tests;

public sealed class StatusTests
{
    [Fact]
    public void LiteralPathsAndRenameOrderArePreserved()
    {
        var entries = PorcelainStatus.Parse("?? snow 雪\t\n\"\\ -> file\0R  new -> name\0old name\0UU conflict\0");
        Assert.Equal("snow 雪\t\n\"\\ -> file", entries[0].Path);
        Assert.Equal(new StatusEntry('R', ' ', "new -> name", "old name"), entries[1]);
        Assert.Equal('U', entries[2].WorkTreeStatus);
    }

    [Theory]
    [InlineData("?? missing terminator")]
    [InlineData("R  new\0")]
    [InlineData("bad\0")]
    public void RejectsTruncatedOutput(string output) => Assert.Throws<FormatException>(() => PorcelainStatus.Parse(output));

    [Fact]
    public async Task ReadsRealRepositoryWithSpacesUnicodeAndRename()
    {
        using var repo = new TemporaryRepository();
        await repo.Run("init");
        await File.WriteAllTextAsync(Path.Combine(repo.Path, "old 雪.txt"), "hello");
        await repo.Run("add", "--", "old 雪.txt");
        await repo.Run("-c", "user.name=Test", "-c", "user.email=test@example.invalid", "commit", "-m", "initial");
        await repo.Run("mv", "--", "old 雪.txt", "new name 雪.txt");
        await File.WriteAllTextAsync(Path.Combine(repo.Path, "--untracked 雪.txt"), "untracked");
        var status = await new GitRepository(repo.Path).GetStatusAsync();
        Assert.Contains(status, x => x.Path == "new name 雪.txt" && x.OriginalPath == "old 雪.txt" && x.IndexStatus == 'R');
        Assert.Contains(status, x => x.Path == "--untracked 雪.txt" && x.IndexStatus == '?');
    }

    [Fact]
    public async Task NonRepositoryReturnsTypedError()
    {
        using var repo = new TemporaryRepository();
        var error = await Assert.ThrowsAsync<GitException>(() => new GitRepository(repo.Path).GetStatusAsync());
        Assert.NotEqual(0, error.ExitCode);
    }

    [Fact]
    public async Task PreCancelledOperationDoesNotStartGit()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => new GitProcess("does-not-exist")
            .RunAsync(System.IO.Path.GetTempPath(), ["--version"], cancellation.Token));
    }

    private sealed class TemporaryRepository : IDisposable
    {
        public string Path { get; } = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "pushilisk tests " + Guid.NewGuid());
        public TemporaryRepository() => Directory.CreateDirectory(Path);
        public async Task Run(params string[] args)
        {
            var result = await new GitProcess().RunAsync(Path, args);
            Assert.True(result.ExitCode == 0, result.StandardError);
        }
        public void Dispose()
        {
            foreach (var file in Directory.EnumerateFiles(Path, "*", SearchOption.AllDirectories)) File.SetAttributes(file, FileAttributes.Normal);
            Directory.Delete(Path, true);
        }
    }
}
