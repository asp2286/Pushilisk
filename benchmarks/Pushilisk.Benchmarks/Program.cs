using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using Pushilisk.Core;
using Pushilisk.Graph;

BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);

[MemoryDiagnoser]
public class GraphBenchmarks
{
    [Params(1_000, 20_000)] public int Count { get; set; }
    private GraphCommit[] _history = [];
    [GlobalSetup] public void Setup() => _history = Enumerable.Range(0, Count)
        .Select(i => new GraphCommit(i.ToString(), i == Count - 1 ? [] : [(i + 1).ToString()])).ToArray();
    [Benchmark] public int LinearHistory()
    {
        var layout = new LaneLayout();
        foreach (var commit in _history) layout.Append(commit);
        return layout.PendingLaneCount;
    }
}

[MemoryDiagnoser]
public class StatusBenchmarks
{
    private readonly string _status = string.Concat(Enumerable.Range(0, 1_000).Select(i => $"?? file {i} 雪.txt\0"));
    [Benchmark] public int ParseStatus() => PorcelainStatus.Parse(_status).Count;
}
