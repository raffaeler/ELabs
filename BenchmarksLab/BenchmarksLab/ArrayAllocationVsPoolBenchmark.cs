using System;
using System.Collections.Generic;
using System.Text;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

using System.Buffers;

namespace BenchmarksLab;


[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net10_0)]
public class ArrayAllocationVsPoolBenchmark
{
    [Params(100, 1_000, 10_000, 100_000)]
    public int ArraySize;

    private ArrayPool<int> _pool = null!;

    [GlobalSetup]
    public void Setup()
    {
        _pool = ArrayPool<int>.Shared;
    }

    [Benchmark(Baseline = true)]
    public int NewArray()
    {
        var array = new int[ArraySize];

        int sum = 0;
        for (int i = 0; i < ArraySize; i++)
        {
            array[i] = i;
            sum += array[i];
        }

        // il risultato viene restituito per evitare che il JIT elimini il lavoro
        return sum;
    }

    [Benchmark]
    public int ArrayPool_RentReturn()
    {
        var array = _pool.Rent(ArraySize);

        int sum = 0;

        // attenzione: ArrayPool può restituire un array più grande di ArraySize
        for (int i = 0; i < ArraySize; i++)
        {
            array[i] = i;
            sum += array[i];
        }

        _pool.Return(array, clearArray: false);
        return sum;
    }
}