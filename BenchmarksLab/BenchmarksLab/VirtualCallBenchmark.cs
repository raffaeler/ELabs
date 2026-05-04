using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace BenchmarksLab;

[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net10_0)]
public class VirtualCallBenchmark
{
    private ICalculator _interfaceCalc = new DirectCalculator();
    private DirectCalculator _directCalc = new();
    private CalculatorBase _virtualCalc = new DerivedCalculator();

    [Params(1_000, 100_000)]
    public int N;

    [Benchmark(Baseline = true)]
    public int DirectCall()
    {
        var calc = _directCalc;
        int result = 0;
        for (int i = 0; i < N; i++)
            result = calc.Add(result, i);
        return result;
    }

    [Benchmark]
    public int InterfaceCall()
    {
        ICalculator calc = _interfaceCalc;
        int result = 0;
        for (int i = 0; i < N; i++)
            result = calc.Add(result, i);
        return result;
    }

    [Benchmark]
    public int VirtualCall()
    {
        CalculatorBase calc = _virtualCalc;
        int result = 0;
        for (int i = 0; i < N; i++)
            result = calc.Add(result, i);
        return result;
    }
}


public interface ICalculator
{
    int Add(int x, int y);
}

public class DirectCalculator : ICalculator
{
    public int Add(int x, int y) => x + y;
}

public abstract class CalculatorBase
{
    public abstract int Add(int x, int y);
}

public class DerivedCalculator : CalculatorBase
{
    public override int Add(int x, int y) => x + y;
}
