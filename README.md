# About project

This project extends NeoVeldrid ( https://github.com/jhm-ciberman/neo-veldrid ) by adding compile time, type safety to shaders using source generators.

Project is in early stage of development and is in experimental phase.

# How to use it?

You can see full example here: [Example project](./SJR.NeoVeldrid.ShadersSourceGenerator.Example)

Project realies on having installed spirv-cross and glslc to generate .spv files and reflection, see Example project.
1. For now there is no dedicated compilations features provided by library either nuget so you have to manualy clone project and copy configuration from SJR.NeoVeldrid.ShadersSourceGenerator.Example.csproj file.
2. Upon adding create and use attributes to configure behaviour of generated types using attributes:
```cs
// Tells source generator that this class should be populated with types from shaders from this directory.
[SJRNeoVeldridShadersSourceGenerator.Location("Assets/Shaders/Compiled/")]
// Format of shaders inputs, vertex streams.
[SJRNeoVeldridShadersSourceGenerator.ShaderInputNamePattern("{{file_name}}Vertex")]
// Format of structs.
[SJRNeoVeldridShadersSourceGenerator.StructNamePattern("{{file_name}}{{type_name}}")]
public partial class MyShaders;
```
3. Prepare your shaders:
```glsl
layout(location = 0) in vec2 inPosition;
layout(location = 1) in vec4 inColor;

layout(set = 0, binding = 0) uniform ScalarUniformBlock
{
    float scalarValue;
} scalarUniform;
```
4. Compile your project.
5. You will see `MyShaders` class being populated with types:
for vertex streams:
```cs
public interface IVertextStream : IGpuData;

/// <summary>
/// Source: <c>Assets/Shaders/Compiled/sample.vert.json</c>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct SampleVertex : IVertextStream
{
    public readonly Vector2 inPosition;
    public readonly Vector4 inColor;

    public static uint SizeInBytes { get; } = 24;

    public SampleVertex(Vector2 inPosition,Vector4 inColor)
    {
        this.inPosition = inPosition;
        this.inColor = inColor;
    }
}
```
for structs:
```cs
public interface IStruct : IGpuData
{
    static abstract uint SelfSizeInBytes { get; }
}

/// <summary>
/// Original type: <c>ScalarUniformBlock(_32)</c><br/>
/// Source: <c>Sample.vert</c>
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct SampleScalarUniformBlock : IStruct
{
    public readonly float scalarValue;

    public static uint SizeInBytes { get; } = 4;
    public static uint SelfSizeInBytes { get; } = 4;

    public SampleScalarUniformBlock(float scalarValue)
    {
        this.scalarValue = scalarValue;
    }
}
```