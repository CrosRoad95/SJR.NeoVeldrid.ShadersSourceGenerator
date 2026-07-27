using Microsoft.CodeAnalysis;

namespace SJR.NeoVeldrid.ShadersSourceGenerator;

internal static class Diagnostics
{
    public static readonly DiagnosticDescriptor UnhandledExceptionRule =
    new(id: "VGSG001",
        title: "Unhandled exception in source generator",
        messageFormat: "{0}",
        category: "VoxelGame.Generator",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description:
            "An unhandled exception occurred while executing the VoxelGame source generator. " +
            "See the diagnostic message and stack trace for details.");
}
