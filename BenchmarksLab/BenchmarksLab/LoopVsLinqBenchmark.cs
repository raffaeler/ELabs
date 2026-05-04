using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

using System.Linq;


namespace BenchmarksLab;


[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net10_0)]
public class LoopVsLinqBenchmark
{
    private int[] _data = [];

    [Params(10, 1_000, 100_000)] // dimensione input: mostra come scalano i metodi
    public int N;

    [GlobalSetup]
    public void Setup()
    {
        _data = Enumerable.Range(0, N).ToArray();
    }

    [Benchmark(Baseline = true)]
    public int ForLoopSum()
    {
        var sum = 0;
        for (int i = 0; i < _data.Length; i++)
            sum += _data[i];
        return sum;
    }

    [Benchmark]
    public int ForeachLoopSum()
    {
        var sum = 0;
        foreach (var x in _data)
            sum += x;
        return sum;
    }

    [Benchmark]
    public int LinqSum() => _data.Sum();
}