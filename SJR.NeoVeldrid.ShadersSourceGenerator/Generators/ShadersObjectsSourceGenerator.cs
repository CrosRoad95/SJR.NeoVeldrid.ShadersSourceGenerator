using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SJR.NeoVeldrid.ShadersSourceGenerator.Generators;

[Generator]
public class ShadersObjectsSourceGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        //Helpers.Debug();

        var shaderLocations = context.SyntaxProvider
            .CreateSyntaxProvider(
                static (node, _) => node is ClassDeclarationSyntax,
                static (ctx, _) =>
                {
                    var classDecl = (ClassDeclarationSyntax)ctx.Node;

                    if (ctx.SemanticModel.GetDeclaredSymbol(classDecl) is not INamedTypeSymbol symbol)
                        return null;

                    var shaderGenerationConfig = new ShaderGenerationConfig
                    {
                        Namespace = symbol.ContainingNamespace.IsGlobalNamespace ? string.Empty : symbol.ContainingNamespace.ToDisplayString(),
                        ClassName = symbol.Name,
                    };

                    bool isValidShaderGenerationClass = false;

                    foreach (var attribute in symbol.GetAttributes())
                    {
                        var displayString = attribute.AttributeClass?.ToDisplayString();
                        if (displayString == "SJR.NeoVeldrid.ShadersSourceGenerator.SJRNeoVeldridShadersSourceGenerator.LocationAttribute")
                        {
                            var location = attribute.ConstructorArguments[0].Value?.ToString();

                            if (location == null)
                                return null;

                            shaderGenerationConfig.Location = location;
                            isValidShaderGenerationClass = true;
                        }

                        if (displayString == "SJR.NeoVeldrid.ShadersSourceGenerator.SJRNeoVeldridShadersSourceGenerator.ShaderInputNamePatternAttribute")
                        {
                            var shaderInputNamePattern = attribute.ConstructorArguments[0].Value?.ToString();

                            if (shaderInputNamePattern != null)
                            {
                                shaderGenerationConfig.ShaderInputNamePattern = shaderInputNamePattern;
                            }
                        }

                        if (displayString == "SJR.NeoVeldrid.ShadersSourceGenerator.SJRNeoVeldridShadersSourceGenerator.StructNamePatternAttribute")
                        {
                            var arg1 = attribute.ConstructorArguments[0].Value?.ToString();

                            if (arg1 != null)
                            {
                                shaderGenerationConfig.StructNamePattern = arg1;
                            }
                        }
                    }

                    if (isValidShaderGenerationClass)
                        return shaderGenerationConfig;

                    return null;

                })
            .Where(static x => x is not null)
            .Select(static (x, _) => x!);

        var projectDirProperty = context.AnalyzerConfigOptionsProvider
            .Select(static (ctx, _) =>
            {
                ctx.GlobalOptions.TryGetValue(
                    "build_property.ProjectDirProperty",
                    out var projectDir);

                return projectDir;
            });

        var shaderFiles = context.AdditionalTextsProvider
            .Combine(projectDirProperty)
            .Collect();

        var pipeline = shaderFiles.Combine(shaderLocations.Collect());

        context.RegisterSourceOutput(pipeline, (spc, data) =>
        {
            var files = data.Left;

            if (!files.Any())
                return;

            var shaderGenerationConfigs = data.Right.First();

            string projectDir = files[0].Right!;

            List<SingleVertexShaderInputsModel> shadersInputs = [];
            List<Struct> shadersStructs = [];

            try
            {
                foreach (var (additionalText, _) in files.Where(x => x.Left.Path.EndsWith(".vert.json")))
                {
                    var relativeFileName = GetRelativePath(projectDir, additionalText.Path).Replace("\\", "/");

                    if (!relativeFileName.StartsWith(shaderGenerationConfigs.Location))
                        continue;

                    var baseShaderName = additionalText.GetName();
                    var shaderName = Helpers.Parse(shaderGenerationConfigs.ShaderInputNamePattern, new
                    {
                        fileName = baseShaderName
                    });

                    var single = new SingleVertexShaderInputsModel
                    {
                        Name = shaderName,
                        FileName = relativeFileName
                    };

                    var reflection = additionalText.GetObject<VertexShaderReflection>();

                    // Inputs
                    {
                        uint sizeInBytes = 0;
                        foreach (var item in reflection.Inputs)
                        {
                            single.Fields.Add(new(MapNativeType(item.Type), item.Name));
                            sizeInBytes += GetTypeSize(item.Type);
                        }
                        single.SizeInBytes = sizeInBytes;
                        shadersInputs.Add(single);
                    }

                    // Structs
                    {
                        Dictionary<string, uint> typeSelfSize = [];
                        foreach (var type in reflection.Types)
                        {
                            uint size = 0;
                            foreach (var member in type.Value.Members)
                            {
                                if (IsNativeType(member.Type))
                                {
                                    size += GetTypeSize(member.Type);
                                }
                            }
                            typeSelfSize[type.Key] = size;
                        }

                        foreach (var item in reflection.Types)
                        {
                            Dictionary<string, string> mappingCustomTypes = [];
                            List<Field> structFields = [];
                            var structName = Helpers.Parse(shaderGenerationConfigs.StructNamePattern, new
                            {
                                fileName = baseShaderName,
                                typeName = item.Value.Name
                            });

                            foreach (var member in item.Value.Members)
                            {
                                if (!IsNativeType(member.Type))
                                {
                                    var typeName = reflection.Types.First(x => x.Key == member.Type).Value.Name;
                                    var memberStructName = Helpers.Parse(shaderGenerationConfigs.StructNamePattern, new
                                    {
                                        fileName = baseShaderName,
                                        typeName = typeName,
                                    });
                                    mappingCustomTypes[member.Type] = memberStructName;
                                }
                            }

                            uint sizeInBytes = 0;
                            uint selfSizeInBytes = 0;

                            foreach (var member in item.Value.Members)
                            {
                                if (IsNativeType(member.Type))
                                {
                                    var memberSize = GetTypeSize(member.Type);
                                    if(member.Array != null && member.Array.Length > 0)
                                        memberSize = (uint)(memberSize * member.Array[0]);

                                    structFields.Add(new(MapNativeType(member.Type), member.Name, member.Array));
                                    selfSizeInBytes += memberSize;
                                    sizeInBytes += memberSize;
                                }
                                else
                                {
                                    var selfSize = typeSelfSize[member.Type];
                                    if (member.Array != null && member.Array.Length > 0)
                                        selfSize = (uint)(selfSize * member.Array[0]);

                                    structFields.Add(new(mappingCustomTypes[member.Type], member.Name, member.Array));
                                    sizeInBytes += selfSize;
                                }
                            }

                            var @struct = new Struct
                            {
                                OriginalType = item.Key,
                                OriginalTypeReflection = item.Value.Name,
                                Name = structName,
                                SizeInBytes = sizeInBytes,
                                SelfSizeInBytes = selfSizeInBytes,
                                FileName = baseShaderName,
                                FileExtension = "vert",
                                Fields = structFields,
                                //Size = item.Value.Members.Select(x => x.Type)
                            };
                            shadersStructs.Add(@struct);
                        }
                    }
                }

                foreach (var (additionalText, _) in files.Where(x => x.Left.Path.EndsWith(".frag.json")))
                {
                    var reflection = additionalText.GetObject<FragmentShaderReflection>();

                    // TODO
                }

                {
                    var code = Helpers.Parse(Templates.VertexStreamInput,
                    new VertexShaderInputsModel
                    {
                        ShaderGenerationConfig = shaderGenerationConfigs,
                        Shaders = shadersInputs,
                    });
                    spc.AddSource("VertexStreamInputs.g.cs", code);
                }

                {
                    var inlineArrays = shadersStructs
                        .SelectMany(s => s.Fields)
                        .Where(f => f.ArraySize > 0)
                        .Select(f => new InlineArrayDefinition($"{f.Type}Array{f.ArraySize}", f.Type, f.ArraySize))
                        .GroupBy(x => x.Name)
                        .Select(x => x.First())
                        .ToList();

                    var code = Helpers.Parse(Templates.Structs,
                    new StructsModel
                    {
                        ShaderGenerationConfig = shaderGenerationConfigs,
                        Structs = shadersStructs,
                        InlineArrays = inlineArrays
                    });
                    spc.AddSource("Structs.g.cs", code);
                }

            }
            catch (Exception ex)
            {
                spc.ReportException(ex);
            }
        });
    }

    internal sealed class ShaderInputPatternInfo
    {
        public INamedTypeSymbol NamedTypeSymbol { get; }
        public string Pattern { get; }

        public ShaderInputPatternInfo(INamedTypeSymbol namedTypeSymbol, string pattern)
        {
            NamedTypeSymbol = namedTypeSymbol;
            Pattern = pattern;
        }
    }

    private Dictionary<string, string> typeMap = new()
    {
        // matrices
        ["mat2"] = "Matrix4x4",   // fallback
        ["mat3"] = "Matrix4x4",   // fallback
        ["mat4"] = "Matrix4x4",

        ["mat2x3"] = "Matrix4x4",
        ["mat2x4"] = "Matrix4x4",
        ["mat3x2"] = "Matrix4x4",
        ["mat3x4"] = "Matrix4x4",
        ["mat4x2"] = "Matrix4x4",
        ["mat4x3"] = "Matrix4x4",

        // float vectors
        ["vec2"] = "Vector2",
        ["vec3"] = "Vector3",
        ["vec4"] = "Vector4",

        // signed integer vectors
        ["ivec2"] = "Vector2Int",
        ["ivec3"] = "Vector3Int",
        ["ivec4"] = "Vector4Int",

        // unsigned integer vectors
        ["uvec2"] = "Vector2UInt",
        ["uvec3"] = "Vector3UInt",
        ["uvec4"] = "Vector4UInt",

        // boolean vectors
        ["bvec2"] = "Vector2Bool",
        ["bvec3"] = "Vector3Bool",
        ["bvec4"] = "Vector4Bool",

        // scalars
        ["float"] = "float",
        ["double"] = "double",
        ["int"] = "int",
        ["uint"] = "uint",
        ["bool"] = "bool",

        // 64-bit integers (GL_EXT_shader_explicit_arithmetic_types_int64)
        ["int64_t"] = "long",
        ["uint64_t"] = "ulong",

        // double vectors
        ["dvec2"] = "Vector2Double",
        ["dvec3"] = "Vector3Double",
        ["dvec4"] = "Vector4Double",

        // double matrices
        ["dmat2"] = "Matrix4x4",
        ["dmat3"] = "Matrix4x4",
        ["dmat4"] = "Matrix4x4",
    };

    private Dictionary<string, uint> typeSize = new()
    {
        // float matrices (std140)
        ["mat2"] = 32,     // 2 columns * vec4
        ["mat3"] = 48,     // 3 columns * vec4
        ["mat4"] = 64,     // 4 columns * vec4

        ["mat2x3"] = 32,   // 2 columns, each padded to vec4
        ["mat2x4"] = 32,
        ["mat3x2"] = 48,
        ["mat3x4"] = 48,
        ["mat4x2"] = 64,
        ["mat4x3"] = 64,

        // float vectors
        ["vec2"] = 8,
        ["vec3"] = 16,     // std140 padding
        ["vec4"] = 16,

        // signed integer vectors
        ["ivec2"] = 8,
        ["ivec3"] = 16,
        ["ivec4"] = 16,

        // unsigned integer vectors
        ["uvec2"] = 8,
        ["uvec3"] = 16,
        ["uvec4"] = 16,

        // bool vectors (std140 treats bool as 4 bytes)
        ["bvec2"] = 8,
        ["bvec3"] = 16,
        ["bvec4"] = 16,

        // scalars
        ["float"] = 4,
        ["int"] = 4,
        ["uint"] = 4,
        ["bool"] = 4,

        // doubles
        ["double"] = 8,

        ["dvec2"] = 16,
        ["dvec3"] = 32,    // std140 alignment is 32
        ["dvec4"] = 32,

        // 64-bit integers
        ["int64_t"] = 8,
        ["uint64_t"] = 8,

        // double matrices
        ["dmat2"] = 64,
        ["dmat3"] = 96,
        ["dmat4"] = 128,
    };

    public uint GetTypeSize(string type)
    {
        return typeSize[type];
    }

    public bool IsNativeType(string t)
    {
        return typeMap.ContainsKey(t);
    }

    public string MapNativeType(string t)
    {
        return typeMap[t];
    }

    public static string GetRelativePath(string relativeTo, string path)
    {
        if (relativeTo == null) throw new ArgumentNullException(nameof(relativeTo));
        if (path == null) throw new ArgumentNullException(nameof(path));

        relativeTo = Path.GetFullPath(relativeTo);
        path = Path.GetFullPath(path);

        if (!relativeTo.EndsWith(Path.DirectorySeparatorChar.ToString()))
            relativeTo += Path.DirectorySeparatorChar;

        var relativeUri = new Uri(relativeTo);
        var pathUri = new Uri(path);

        var relative = relativeUri.MakeRelativeUri(pathUri).ToString();

        // Uri uses forward slashes already
        return Uri.UnescapeDataString(relative).Replace('/', Path.DirectorySeparatorChar);
    }

}

internal sealed class InlineArrayDefinition
{
    public string Name { get; set; }
    public string ElementType { get; set; }
    public int Size { get; set; }

    public InlineArrayDefinition(string name, string elementType, int size)
    {
        Name = name;
        ElementType = elementType;
        Size = size;
    }
}

internal sealed class Field
{
    public string Type { get; }
    public string Name { get; }
    public int[] Array { get; }
    public int ArraySize { get; }

    public Field(string type, string name, int[]? array = null)
    {
        Type = type;
        Name = name;
        Array = array ?? [];
        ArraySize = Array.Length;
    }
}

internal sealed class ShaderLocationInfo
{
    public INamedTypeSymbol NamedTypeSymbol { get; }
    public string Location { get; }

    public ShaderLocationInfo(INamedTypeSymbol namedTypeSymbol, string location)
    {
        NamedTypeSymbol = namedTypeSymbol;
        Location = location;
    }
}

internal class SingleVertexShaderInputsModel
{
    public string Name { get; set; }
    public string FileName { get; set; }
    public uint SizeInBytes { get; set; }
    public List<Field> Fields { get; set; } = [];
}

internal class VertexShaderInputsModel
{
    public ShaderGenerationConfig ShaderGenerationConfig { get; set; }
    public List<SingleVertexShaderInputsModel> Shaders { get; set; }
    public List<Struct> Structs { get; set; }
}

internal class StructsModel
{
    public ShaderGenerationConfig ShaderGenerationConfig { get; set; }
    public List<Struct> Structs { get; set; }
    public List<InlineArrayDefinition> InlineArrays { get; set; }
}

internal class StructModel
{
    public Struct[] Structs { get; set; }
}

internal sealed class ShaderGenerationConfig
{
    public string Namespace { get; set; }
    public string ClassName { get; set; }
    public string Location { get; set; }
    public string ShaderInputNamePattern { get; set; }
    public string StructNamePattern { get; set; }

    public override string ToString()
    {
        return $"Namespace='{Namespace}', ClassName='{ClassName}', Location='{Location}'";
    }
}
