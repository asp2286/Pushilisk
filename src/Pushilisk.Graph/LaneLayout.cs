namespace Pushilisk.Graph;

public sealed record GraphCommit(string Id, IReadOnlyList<string> Parents);
public sealed record GraphEdge(int FromLane, int ToLane, bool FromNode);
public sealed record GraphRow(string Id, int Lane, IReadOnlyList<GraphEdge> Edges, int Width, bool HasIncoming);

/// <summary>
/// Incremental lanes for child-before-parent input. Edges span this row to the next.
/// Retain one instance across pages; Reset starts a different history snapshot.
/// This first implementation favors correctness over lane compaction.
/// </summary>
public sealed class LaneLayout
{
    private readonly List<string?> _lanes = [];
    private readonly HashSet<string> _seen = new(StringComparer.Ordinal);
    public int PendingLaneCount => _lanes.Count(x => x is not null);

    public void Reset() { _lanes.Clear(); _seen.Clear(); }

    public GraphRow Append(GraphCommit commit)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(commit.Id);
        if (_seen.Contains(commit.Id)) throw new ArgumentException("Duplicate commit.", nameof(commit));
        if (commit.Parents.Any(p => string.IsNullOrWhiteSpace(p) || p == commit.Id || _seen.Contains(p)))
            throw new ArgumentException("Expected child-before-parent history with valid parent IDs.", nameof(commit));

        var lane = _lanes.IndexOf(commit.Id);
        var hasIncoming = lane >= 0;
        if (lane < 0) lane = Allocate(commit.Id);
        var edges = new List<GraphEdge>();
        for (var i = 0; i < _lanes.Count; i++)
            if (i != lane && _lanes[i] is not null) edges.Add(new(i, i, false));
        _lanes[lane] = null;
        foreach (var parent in commit.Parents.Distinct(StringComparer.Ordinal))
        {
            var target = _lanes.IndexOf(parent);
            if (target < 0) target = Allocate(parent);
            edges.Add(new(lane, target, true));
        }
        var width = Math.Max(lane + 1, _lanes.Count);
        while (_lanes.Count > 0 && _lanes[^1] is null) _lanes.RemoveAt(_lanes.Count - 1);
        _seen.Add(commit.Id);
        return new(commit.Id, lane, edges.ToArray(), width, hasIncoming);
    }

    private int Allocate(string id)
    {
        var free = _lanes.IndexOf(null);
        if (free < 0) { _lanes.Add(id); return _lanes.Count - 1; }
        _lanes[free] = id;
        return free;
    }
}
