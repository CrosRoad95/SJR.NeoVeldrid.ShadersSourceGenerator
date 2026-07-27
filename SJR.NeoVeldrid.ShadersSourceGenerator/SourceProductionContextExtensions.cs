using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using System;
using System.Diagnostics;
using System.Linq;

namespace SJR.NeoVeldrid.ShadersSourceGenerator;

internal static class SourceProductionContextExtensions
{
    public static void ReportException(this SourceProductionContext spc, Exception ex)
    {
        var location = Location.None;

        var frame = new StackTrace(ex, true)
            .GetFrames()?
            .FirstOrDefault(f =>
                !string.IsNullOrEmpty(f.GetFileName()) &&
                f.GetFileLineNumber() > 0);

        if (frame is not null)
        {
            var filePath = frame.GetFileName()!;
            var line = frame.GetFileLineNumber() - 1; // Roslyn is 0-based
            var column = Math.Max(frame.GetFileColumnNumber() - 1, 0);

            location = Location.Create(
                filePath,
                new TextSpan(0, 0),
                new LinePositionSpan(
                    new LinePosition(line, column),
                    new LinePosition(line, column)));
        }

        string message = $"{ex.ToString()}\r\n{ex.StackTrace}";

        if (ex is ArgumentOutOfRangeException aoore)
        {
            message =
                $"Argument '{aoore.ParamName}' is out of range." +
                (aoore.ActualValue is not null
                    ? $" Actual value: {aoore.ActualValue}."
                    : "") +
                $" {aoore.Message}";
        }

        var diagnostic = Diagnostic.Create(
            Diagnostics.UnhandledExceptionRule,
            location,
            message);

        spc.ReportDiagnostic(diagnostic);
    }
}