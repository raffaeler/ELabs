using System.Threading.Tasks;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace BenchmarksLab;

[SimpleJob(RuntimeMoniker.Net10_0)]
public class SyncVsAsyncBenchmark
{
    [Params(100, 1_000, 10_000)]
    public int N;

    [Benchmark(Baseline = true)]
    public int SyncWork()
    {
        int result = 0;
        for (int i = 0; i < N; i++)
            result ^= (i * 397) ^ (i >> 3);
        return result;
    }

    [Benchmark]
    public async Task<int> AsyncWork()
    {
        int result = 0;
        for (int i = 0; i < N; i++)
            result ^= (i * 397) ^ (i >> 3);

        // Forziamo la presenza della state machine async
        await Task.Yield();
        return result;
    }
}