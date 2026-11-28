using System.Diagnostics;
using System.Text;

namespace Pushilisk.Core;

public sealed record GitResult(int ExitCode, string StandardOutput, string StandardError);

public sealed class GitException(int exitCode, string error)
    : Exception($"Git exited with code {exitCode}: {error.Trim()}")
{
    public int ExitCode { get; } = exitCode;
}

/// <summary>Shell-free Git process boundary. Callers supply separate arguments, never shell text.</summary>
public sealed class GitProcess(string executable = "git")
{
    public async Task<GitResult> RunAsync(string workingDirectory, IEnumerable<string> arguments,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var info = new ProcessStartInfo(executable)
        {
            WorkingDirectory = workingDirectory,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };
        info.ArgumentList.Add("--no-pager");
        foreach (var argument in arguments) info.ArgumentList.Add(argument);
        info.Environment["LC_ALL"] = "C";
        info.Environment["GIT_TERMINAL_PROMPT"] = "0";
        using var process = new Process { StartInfo = info };
        process.Start();
        // Drain both pipes concurrently so large stderr cannot deadlock stdout.
        var stdout = process.StandardOutput.ReadToEndAsync();
        var stderr = process.StandardError.ReadToEndAsync();
        try
        {
            await process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            try { process.Kill(entireProcessTree: true); }
            catch (InvalidOperationException) { } // Process may have exited between wait and kill.
            await process.WaitForExitAsync(CancellationToken.None).ConfigureAwait(false);
            await Task.WhenAll(stdout, stderr).ConfigureAwait(false);
            throw;
        }
        return new GitResult(process.ExitCode, await stdout.ConfigureAwait(false), await stderr.ConfigureAwait(false));
    }
}
