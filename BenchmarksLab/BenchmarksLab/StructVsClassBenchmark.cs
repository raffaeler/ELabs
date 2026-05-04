using System;
using System.Collections.Generic;
using System.Text;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;


namespace BenchmarksLab;

[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net10_0)]
public class StructVsClassBenchmark
{
    [Params(1_000, 100_000)]
    public int N;

    private MyClass[] _classes =[];
    private MyStruct[] _structs = [];

    [GlobalSetup]
    public void Setup()
    {
        _classes = new MyClass[N];
        _structs = new MyStruct[N];

        for (int i = 0; i < N; i++)
        {
            _classes[i] = new MyClass { X = i, Y = i + 1 };
            _structs[i] = new MyStruct { X = i, Y = i + 1 };
        }
    }

    [Benchmark(Baseline = true)]
    public long SumClasses()
    {
        long sum = 0;
        for (int i = 0; i < _classes.Length; i++)
        {
            sum += _classes[i].X;
            sum += _classes[i].Y;
        }
        return sum;
    }

    [Benchmark]
    public long SumStructs()
    {
        long sum = 0;
        for (int i = 0; i < _structs.Length; i++)
        {
            sum += _structs[i].X;
            sum += _structs[i].Y;
        }
        return sum;
    }

    public class MyClass
    {
        public int X;
        public int Y;
    }

    public struct MyStruct
    {
        public int X;
        public int Y;
    }
}