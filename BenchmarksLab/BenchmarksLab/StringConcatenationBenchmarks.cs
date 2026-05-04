using System.Text;

using BenchmarkDotNet.Attributes;

namespace BenchmarksLab;

[MemoryDiagnoser]
public class StringConcatenationBenchmarks
{
    [Params(1, 10, 100, 1_000)]
    public int Iterations;

    [Benchmark(Baseline = true)]
    public string StringBuilder()
    {
        var builder = new StringBuilder();

        for (var i = 0; i < Iterations; i++)
        {
            builder.Append(i);
        }

        return builder.ToString();
    }

    [Benchmark]
    public string StringPlusEquals()
    {
        var result = string.Empty;

        for (var i = 0; i < Iterations; i++)
        {
            result += i;
        }

        return result;
    }
}
