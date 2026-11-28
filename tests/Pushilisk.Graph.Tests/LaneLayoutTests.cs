using Pushilisk.Graph;

namespace Pushilisk.Graph.Tests;

public sealed class LaneLayoutTests
{
    private static readonly GraphCommit[] History = [new("merge", ["left", "right"]), new("left", ["root"]), new("right", ["root"]), new("root", [])];

    [Fact]
    public void MergeAndConvergenceHaveExpectedLanes()
    {
        var layout = new LaneLayout();
        var rows = History.Select(layout.Append).ToArray();
        Assert.Equal(new[] { 0, 0, 1, 0 }, rows.Select(x => x.Lane));
        Assert.Equal(new[] { new GraphEdge(0, 0, true), new GraphEdge(0, 1, true) }, rows[0].Edges);
        Assert.Contains(new GraphEdge(1, 0, true), rows[2].Edges);
        Assert.Equal(0, layout.PendingLaneCount);
    }

    [Fact]
    public void ChunkBoundariesDoNotChangeLayout()
    {
        var whole = new LaneLayout();
        var expected = History.Select(whole.Append).ToArray();
        for (var split = 0; split <= History.Length; split++)
        {
            var paged = new LaneLayout();
            var actual = History.Take(split).Select(paged.Append).Concat(History.Skip(split).Select(paged.Append)).ToArray();
            Assert.Equal(expected.Select(Serialize), actual.Select(Serialize));
        }
    }

    [Fact]
    public void HandlesOctopusMergeDisconnectedRootAndReset()
    {
        var layout = new LaneLayout();
        Assert.Equal(3, layout.Append(new("m", ["a", "b", "c"])).Edges.Count);
        layout.Append(new("island", []));
        foreach (var id in new[] { "a", "b", "c" }) layout.Append(new(id, []));
        Assert.Equal(0, layout.PendingLaneCount);
        layout.Reset();
        Assert.Equal(0, layout.Append(new("m", [])).Lane);
    }

    [Fact]
    public void RejectsInvalidOrderWithoutChangingState()
    {
        var layout = new LaneLayout();
        layout.Append(new("a", ["b"]));
        Assert.Throws<ArgumentException>(() => layout.Append(new("a", [])));
        Assert.Throws<ArgumentException>(() => layout.Append(new("b", ["a"])));
        Assert.Equal(0, layout.Append(new("b", [])).Lane);
    }

    private static string Serialize(GraphRow row) => $"{row.Id}:{row.Lane}:{row.Width}:{string.Join(';', row.Edges)}";
}
