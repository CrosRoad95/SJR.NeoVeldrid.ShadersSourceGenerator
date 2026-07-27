using SJR.NeoVeldrid.ShadersSourceGenerator.Example;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

Console.WriteLine("Hello, World!");


[InlineArray(8)]
public struct FloatArray8
{
    private float element0;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct SampleArrayContainerStruct : IStruct
{
    public readonly FloatArray8 values;

    public static uint SizeInBytes { get; } = 4;
    public static uint SelfSizeInBytes { get; } = 4;

    public SampleArrayContainerStruct(ReadOnlySpan<float> values)
    {
        if (values.Length != 8)
            throw new ArgumentException("Expected 8 elements", nameof(values));

        this.values = new FloatArray8();

        for (int i = 0; i < 8; i++)
        {
            this.values[i] = values[i];
        }
    }
}