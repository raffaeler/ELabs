using System.Threading;

using BenchmarkDotNet.Attributes;

namespace BenchmarksLab;

public class ManualResetEventBenchmarks
{
    public ManualResetEventSlim Slim = null!;
    public ManualResetEvent Normal = null!;

    [GlobalSetup]
    public void Setup()
    {
        Slim = new ManualResetEventSlim(false);
        Normal = new ManualResetEvent(false);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        Slim.Dispose();
        Normal.Dispose();
    }

    [Benchmark(Baseline = true)]
    public void ManualResetEventSlim()
    {
        Slim.Set();
        Slim.Wait();
        Slim.Reset();
    }

    [Benchmark]
    public void ManualResetEvent()
    {
        Normal.Set();
        Normal.WaitOne();
        Normal.Reset();
    }
}
