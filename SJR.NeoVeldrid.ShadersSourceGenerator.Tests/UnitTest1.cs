using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.CodeAnalysis.Text;
using SJR.NeoVeldrid.ShadersSourceGenerator.Generators;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace SJR.NeoVeldrid.ShadersSourceGenerator.Tests;

public class UnitTest1
{
    [Fact]
    public async Task Test1()
    {
        var code = """
            namespace Test;

            [SJR.NeoVeldrid.ShadersSourceGenerator.SJRNeoVeldridShadersSourceGenerator.LocationAttribute("Assets/Shaders/Compiled/")]
            [SJR.NeoVeldrid.ShadersSourceGenerator.SJRNeoVeldridShadersSourceGenerator.ShaderInputNamePattern("{{file_name}}Vertex")]
            [SJR.NeoVeldrid.ShadersSourceGenerator.SJRNeoVeldridShadersSourceGenerator.StructNamePattern("{{file_name}}{{type_name}}")]
            public partial class MyShaders;
            """;

        var expectedVertexStreams = "expected generated code";
        var expectedStructs = "expected generated code";

        var test = new CSharpSourceGeneratorVerifier<ShadersObjectsSourceGenerator>.Test
        {
            TestState =
            {
                Sources =
                {
                    code
                },

                ReferenceAssemblies = ReferenceAssemblies.Net.Net100,

                AnalyzerConfigFiles =
                {
                    (
                        "/.globalconfig",
                        """
                        is_global = true

                        build_property.ProjectDirProperty = C:\Project\
                        """
                    )
                },

                AdditionalReferences =
                {
                    MetadataReference.CreateFromFile(typeof(SJRNeoVeldridShadersSourceGenerator.LocationAttribute).Assembly.Location),
                    MetadataReference.CreateFromFile(typeof(SJRNeoVeldridShadersSourceGenerator.ShaderInputNamePatternAttribute).Assembly.Location),
                    MetadataReference.CreateFromFile(typeof(SJRNeoVeldridShadersSourceGenerator.StructNamePatternAttribute).Assembly.Location)
                },

                AdditionalFiles =
                {
                    (
                        @"C:\Project\Assets\Shaders\Compiled\sample.frag.json",
                        """
                        {
                          "name": "sample",
                          "stage": "fragment"
                        }
                        """
                    ),
                },

                GeneratedSources =
                {
                    (
                        typeof(ShadersObjectsSourceGenerator), "VertexStreamInputs.g.cs", SourceText.From(expectedVertexStreams, Encoding.UTF8, SourceHashAlgorithm.Sha256)
                    ),
                    (
                        typeof(ShadersObjectsSourceGenerator), "Structs.g.cs", SourceText.From(expectedStructs, Encoding.UTF8, SourceHashAlgorithm.Sha256)
                    ),
                },
            },
        };

        await test.RunAsync();
    }
}

public static class CSharpSourceGeneratorVerifier<TSourceGenerator>
    where TSourceGenerator : IIncrementalGenerator, new()
{
    public class Test : CSharpSourceGeneratorTest<TSourceGenerator, DefaultVerifier>
    {
        public Test()
        {
        }

        protected override CompilationOptions CreateCompilationOptions()
        {
            var compilationOptions = base.CreateCompilationOptions();
            return compilationOptions.WithSpecificDiagnosticOptions(
                 compilationOptions.SpecificDiagnosticOptions.SetItems(GetNullableWarningsFromCompiler()));
        }

        public LanguageVersion LanguageVersion { get; set; } = LanguageVersion.Default;

        private static ImmutableDictionary<string, ReportDiagnostic> GetNullableWarningsFromCompiler()
        {
            string[] args = { "/warnaserror:nullable" };
            var commandLineArguments = CSharpCommandLineParser.Default.Parse(args, baseDirectory: Environment.CurrentDirectory, sdkDirectory: Environment.CurrentDirectory);
            var nullableWarnings = commandLineArguments.CompilationOptions.SpecificDiagnosticOptions;

            return nullableWarnings;
        }

        protected override ParseOptions CreateParseOptions()
        {
            return ((CSharpParseOptions)base.CreateParseOptions()).WithLanguageVersion(LanguageVersion);
        }
    }
}