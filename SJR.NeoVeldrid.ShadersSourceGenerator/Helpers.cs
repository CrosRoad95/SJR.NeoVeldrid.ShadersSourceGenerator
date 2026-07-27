using Scriban;
using Scriban.Runtime;
using System;
using System.Diagnostics;

namespace SJR.NeoVeldrid.ShadersSourceGenerator;

public static class Helpers
{
    [DebuggerStepThrough]
    public static void Debug()
    {
        if (!Debugger.IsAttached)
        {
            Debugger.Launch();
        }
    }

    public static string Parse(string templateText, object model)
    {
        var template = Template.Parse(templateText);

        var scriptObject = new ScriptObject();
        scriptObject.Import("quoted", new Func<string, string>(a =>
        {
            a ??= "";
            return $"\"{a.Replace("\"", "\\\"")}\"";
        }));
        scriptObject.Import("readonly_field", new Func<string, string, string>((type, name) => $"private readonly {type} {name};"));
        scriptObject.Import(model);

        var contextTemplate = new TemplateContext();
        contextTemplate.PushGlobal(scriptObject);

        var result = template.Render(contextTemplate);
        return result;
    }
}