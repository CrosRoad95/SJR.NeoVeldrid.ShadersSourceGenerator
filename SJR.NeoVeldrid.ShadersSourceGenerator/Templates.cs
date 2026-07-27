using System.IO;

namespace SJR.NeoVeldrid.ShadersSourceGenerator;

public static class Templates
{
    public static string VertexStreamInput => GetTemplate("VertexStreamInput");
    public static string Structs => GetTemplate("Structs");
    public static string Internals => GetTemplate("Internals");

    private static string GetTemplate(string name)
    {
        var assembly = typeof(Templates).Assembly;
        using var stream = assembly.GetManifestResourceStream($"SJR.NeoVeldrid.ShadersSourceGenerator.Templates.{name}.scriban-cs");
        using var reader = new StreamReader(stream!);
        var template = reader.ReadToEnd();
        return template;
    }
}
