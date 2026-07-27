using System;

namespace SJR.NeoVeldrid.ShadersSourceGenerator;

internal class ReflectionHelpers
{
    public static string MapType(string t) => t switch
    {
        "vec2" => "NeoVeldrid.VertexElementFormat.Float2",
        "vec3" => "NeoVeldrid.VertexElementFormat.Float3",
        "vec4" => "NeoVeldrid.VertexElementFormat.Float4",
        _ => throw new NotSupportedException()
    };

}
