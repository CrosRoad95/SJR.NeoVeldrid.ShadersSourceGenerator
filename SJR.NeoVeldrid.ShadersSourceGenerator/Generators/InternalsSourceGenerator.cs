using Microsoft.CodeAnalysis;

namespace SJR.NeoVeldrid.ShadersSourceGenerator.Generators;

[Generator]
public class InternalsSourceGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var shaders = context.AdditionalTextsProvider.Collect();

        context.RegisterSourceOutput(shaders, (spc, files) =>
        {
            spc.AddSource("Internals.g.cs", Templates.Internals);
        });
    }
}