using System.ComponentModel;
using System.Runtime.CompilerServices;
using Pushilisk.Graph;

namespace Pushilisk.Desktop;

public sealed record CommitItem(string Id, string Subject, string Author, string Time, string Reference, GraphRow Graph)
{
    public string ShortId => Id[..7];
}

public sealed class MainWindowViewModel : INotifyPropertyChanged
{
    private CommitItem? _selectedCommit;
    public IReadOnlyList<CommitItem> Commits { get; }
    public CommitItem? SelectedCommit
    {
        get => _selectedCommit;
        set { _selectedCommit = value; Changed(); Changed(nameof(SelectedTitle)); Changed(nameof(SelectedMetadata)); Changed(nameof(SelectedFile)); Changed(nameof(DiffText)); }
    }
    public string SelectedTitle => SelectedCommit?.Subject ?? "Select a commit";
    public string SelectedMetadata => SelectedCommit is { } item ? $"{item.ShortId}  ·  {item.Author}  ·  {item.Time}" : "";
    public string SelectedFile => SelectedCommit?.Id.StartsWith("a", StringComparison.Ordinal) == true ? "src / LaneLayout.cs" : "README.md";
    public string DiffText => SelectedCommit?.Id.StartsWith("a", StringComparison.Ordinal) == true
        ? "@@ -1,4 +1,7 @@\n  public sealed class LaneLayout\n  {\n+     // Keep lane state between history chunks.\n+     public int PendingLaneCount =>\n+         _lanes.Count(x => x is not null);\n  }"
        : "@@ -1,3 +1,5 @@\n  # Pushilisk\n+ Fear no merge.\n+ An independent, local-first Git desktop client.\n\n  Prototype data — no repository was changed.";

    public MainWindowViewModel()
    {
        var layout = new LaneLayout();
        CommitItem Row(string id, string[] parents, string title, string author, string time, string reference = "") =>
            new(id, title, author, time, reference, layout.Append(new(id, parents)));
        Commits = [
            Row("a31e7c2", ["b7d203e", "c8f019a"], "Merge graph engine prototype", "Alex", "12 min ago", "main"),
            Row("b7d203e", ["d42f986"], "Keep lane state across history chunks", "Alex", "24 min ago"),
            Row("c8f019a", ["e51a703"], "Explore the workspace shell", "Maya", "38 min ago", "feature/workspace"),
            Row("e51a703", ["d42f986"], "Add commit details and diff preview", "Maya", "1 hour ago"),
            Row("d42f986", ["f693b01"], "Read Git status with literal paths", "Alex", "2 hours ago"),
            Row("f693b01", ["093bc72"], "Test merge and convergence lanes", "Alex", "3 hours ago"),
            Row("093bc72", ["167fac0"], "Build on Windows, macOS and Linux", "Alex", "Yesterday"),
            Row("167fac0", ["278ab16"], "Separate Core, Graph and Desktop", "Alex", "Yesterday"),
            Row("278ab16", [], "Let the basilisk hatch", "Alex", "Yesterday", "v0.1.0-dev")
        ];
        SelectedCommit = Commits[0];
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void Changed([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new(name));
}
