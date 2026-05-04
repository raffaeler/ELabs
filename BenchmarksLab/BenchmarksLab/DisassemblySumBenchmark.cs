using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Diagnosers;

namespace BenchmarksLab;


[DisassemblyDiagnoser(
    maxDepth: 1,
    printSource: true,
    exportCombinedDisassemblyReport: true)]
[SimpleJob(RuntimeMoniker.Net10_0)]
public class DisassemblySumBenchmark
{
    private int[] _field = null!;

    [GlobalSetup]
    public void Setup()
    {
        _field = Enumerable.Range(0, 100).ToArray();
    }

    // Variante che usa una variabile locale
    [Benchmark(Baseline = true)]
    public int SumLocal()
    {
        var local = _field;
        int sum = 0;
        for (int i = 0; i < local.Length; i++)
            sum += local[i];
        return sum;
    }

    // Variante che accede sempre al campo
    [Benchmark]
    public int SumField()
    {
        int sum = 0;
        for (int i = 0; i < _field.Length; i++)
            sum += _field[i];
        return sum;
    }
}