// See https://aka.ms/new-console-template for more information

using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;
using Accord.Math;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

var summary = BenchmarkRunner.Run<AvxBenchmark.AvxDotProduct>();
var summary2 = BenchmarkRunner.Run<AvxBenchmark.AvxAdding>();

namespace AvxBenchmark
{
public class AvxDotProduct
{
    public float[] A;
    public float[] B;
    private const int N = 1024;

    [GlobalSetup]
    public void Setup()
    {
        A = new float[N];
        B = new float[N];

        for (var i = 0; i < N; i++)
        {
            A[i] = i;
            B[i] = i / 5f;
        }
    }

    [Benchmark]
    public float NaiveDot()
    {
        var r = 0f;
        for (var i = 0; i < N; i++)
        {
            r+= A[i]*B[i];
        }

        return r;
    }

    [Benchmark]
    public unsafe float AvxDot()
    {
        var vResult = Vector256<float>.Zero;
        var size = Vector256<float>.Count;
        
        fixed(float *aa = A) fixed(float *bb = B)
            for (var i = 0; i < N; i += size)
            {
                var xx = Avx.LoadVector256(aa + i);
                var yy = Avx.LoadVector256(bb + i);
                var mult = Avx.Multiply(xx, yy);
                vResult = Avx.Add(vResult, mult);
            }

        var r = 0f;
        for (var i = 0; i < size; i++)
        {
            r+=vResult.GetElement(i);
        }
        return r;
    }

    [Benchmark]
    public float AccordDot()
    {
        return A.Dot(B);
    }
}

public class AvxAdding
{
    public short[] A;
    private const int N = 2048;

    [GlobalSetup]
    public void Setup()
    {
        A = new short[N];
        for (var i = 0; i < N; i++)
        {
            A[i] =  (short)(i%32);
        }
    }

    [Benchmark]
    public float NaiveAdd()
    {
        var r = 0;
        for (var i = 0; i < N; i++)
        {
            r += A[i];
        }
        return r;
    }

    [Benchmark]
    public unsafe int AvxAdd()
    {
        var vResult = Vector256<short>.Zero;
        var size = Vector256<short>.Count;
        
        fixed(short *aa = A)
            for (var i = 0; i < N; i += size)
            {
                var xx = Avx.LoadVector256(aa + i);
                vResult = Avx2.Add(vResult, xx);
            }

        var r = 0;
        for (var i = 0; i < size; i++)
        {
            r+=vResult.GetElement(i);
        }
        return r;
    }

    [Benchmark]
    public int AccordAdd()
    {
        return A.Sum();
    }
}
}
