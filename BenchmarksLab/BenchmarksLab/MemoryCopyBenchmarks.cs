using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

using BenchmarkDotNet.Attributes;

namespace BenchmarksLab;

[MemoryDiagnoser]
public class MemoryCopyBenchmarks
{
    public int Length = 10_000;

    public byte[] Source = null!;
    public byte[] Destination = null!;

    [GlobalSetup]
    public void Setup()
    {
        Source = GC.AllocateUninitializedArray<byte>(Length);
        Destination = GC.AllocateUninitializedArray<byte>(Length);

        Random.Shared.NextBytes(Source);
    }

    [Benchmark(Baseline = true)]
    public byte ArrayCopy()
    {
        Array.Copy(Source, Destination, Source.Length);
        return Destination[^1];
    }

    [Benchmark]
    public byte ArrayCopyWithOffsets()
    {
        Array.Copy(Source, 0, Destination, 0, Source.Length);
        return Destination[^1];
    }

    [Benchmark]
    public byte ArrayConstrainedCopy()
    {
        Array.ConstrainedCopy(Source, 0, Destination, 0, Source.Length);
        return Destination[^1];
    }

    [Benchmark]
    public byte ArrayInstanceCopyTo()
    {
        Source.CopyTo(Destination, 0);
        return Destination[^1];
    }

    [Benchmark]
    public byte BufferBlockCopy()
    {
        Buffer.BlockCopy(Source, 0, Destination, 0, Source.Length);
        return Destination[^1];
    }

    [Benchmark]
    public byte SpanCopyTo()
    {
        Source.AsSpan().CopyTo(Destination);
        return Destination[^1];
    }

    [Benchmark]
    public byte SpanTryCopyTo()
    {
        Source.AsSpan().TryCopyTo(Destination);
        return Destination[^1];
    }

    [Benchmark]
    public byte ReadOnlySpanCopyTo()
    {
        ReadOnlySpan<byte> source = Source;
        source.CopyTo(Destination);
        return Destination[^1];
    }

    [Benchmark]
    public byte UnsafeCopyBlockUnaligned()
    {
        Unsafe.CopyBlockUnaligned(
            ref MemoryMarshal.GetArrayDataReference(Destination),
            ref MemoryMarshal.GetArrayDataReference(Source),
            (uint)Source.Length);

        return Destination[^1];
    }

    [Benchmark]
    public byte ForLoop()
    {
        for (var i = 0; i < Source.Length; i++)
        {
            Destination[i] = Source[i];
        }

        return Destination[^1];
    }
}
