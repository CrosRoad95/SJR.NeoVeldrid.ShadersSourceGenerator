using SJR.NeoVeldrid.ShadersSourceGenerator.Generators;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SJR.NeoVeldrid.ShadersSourceGenerator;

internal class Struct
{
    public string OriginalType { get; set; } = "";
    public string OriginalTypeReflection { get; set; } = "";
    public string FileName { get; set; } = "";
    public string FileExtension { get; set; } = "";
    public string Name { get; set; } = "";
    public uint SizeInBytes { get; set; }
    public uint SelfSizeInBytes { get; set; }
    public List<Field> Fields { get; set; } = [];
}

public abstract class ShaderReflection
{
    public Dictionary<string, ShaderType> Types { get; set; } = [];
    public List<Ssbo> Ssbos { get; set; } = [];
    public List<UBO> Ubos { get; set; } = new();
    public List<SeparateSamplers> Separate_Samplers { get; set; } = new();
    public List<SeparateImages> Separate_Images { get; set; } = new();

    public virtual int CountSets()
    {
        var maxUboSet = Ubos.Any() ? Ubos.Max(x => x.Set) : -1;
        var maxSsboSet = Ssbos.Any() ? Ssbos.Max(x => x.Set) : -1;

        var setsCount = Math.Max(maxUboSet, maxSsboSet) + 1;
        return setsCount;
    }
}

public sealed class ComputeShaderReflection : ShaderReflection
{
    public List<ComputeEntryPoint> EntryPoints { get; set; } = [];
}

public sealed class VertexShaderReflection : ShaderReflection
{
    public List<EntryPoint> EntryPoints { get; set; } = new();
    public List<Input> Inputs { get; set; } = new();
    public List<Output> Outputs { get; set; } = new();
}

public sealed class FragmentShaderReflection : ShaderReflection
{
    public List<EntryPoint> EntryPoints { get; set; } = new();
    public List<Input> Inputs { get; set; } = new();
    public override int CountSets()
    {
        var maxUboSet = Ubos.Any() ? Ubos.Max(x => x.Set) : -1;
        var maxSsboSet = Ssbos.Any() ? Ssbos.Max(x => x.Set) : -1;
        var maxSamplerSet = Separate_Samplers.Any() ? Separate_Samplers.Max(x => x.Set) : -1;
        var maxImageSet = Separate_Images.Any() ? Separate_Images.Max(x => x.Set) : -1;

        // TODO: Improve, don't use array on heap
        var setsCount = new int[] { maxUboSet, maxSsboSet, maxSamplerSet, maxImageSet }.Max() + 1;
        return setsCount;
    }
}

public sealed class ComputeEntryPoint
{
    public string Name { get; set; } = string.Empty;
    public string Mode { get; set; } = string.Empty;
    public int[] Workgroup_Size { get; set; } = [];
    public bool Readonly { get; set; } = false;
    public bool[] Workgroup_Size_Is_Spec_Constant_Id { get; set; } = [];
}

public sealed class ComputeTypeMember
{
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public int[]? Array { get; set; }
    public bool[]? ArraySizeIsLiteral { get; set; }
    public int Offset { get; set; }
    public int? ArrayStride { get; set; }
}

public sealed class Ssbo // Shader storage buffer object
{
    public string Type { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool Readonly { get; set; }
    public int Block_size { get; set; }
    public int[]? Array { get; set; }
    public int Set { get; set; }
    public int Binding { get; set; }
}

public class EntryPoint {
    public string Name { get; set; } = "";
}

public class Input {
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public int Location { get; set; }

    public override string ToString()
    {
        return $"Name: {Name}, Type: {Type}, Location: {Location}";
    }
}

public class Output
{
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public int Location { get; set; }

    public override string ToString()
    {
        return $"Name: {Name}, Type: {Type}, Location: {Location}";
    }
}

public class UBO
{
    public string Name { get; set; } = "";
    public int Set { get; set; }
    public int Binding { get; set; }
    public string Type { get; set; } = "";
    public int Block_size { get; set; }
}

public class ShaderType
{
    public string Name { get; set; }
    public List<ShaderMember> Members { get; set; } = new();
}

public class ShaderMember
{
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public int[]? Array { get; set; }
    public bool[]? ArraySizeIsLiteral { get; set; }
    public int Offset { get; set; }
    public int? ArrayStride { get; set; }
}

public class SeparateSamplers
{
    public string Type { get; set; } = "";
    public string Name { get; set; } = "";
    public int Set { get; set; }
    public int Binding { get; set; }
}

public class SeparateImages
{
    public string Type { get; set; } = "";
    public string Name { get; set; } = "";
    public int Set { get; set; }
    public int Binding { get; set; }
}