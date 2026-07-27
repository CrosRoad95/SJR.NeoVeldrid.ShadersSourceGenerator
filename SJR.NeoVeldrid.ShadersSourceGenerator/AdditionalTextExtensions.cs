using Microsoft.CodeAnalysis;
using System.IO;
using System.Text.Json;

namespace SJR.NeoVeldrid.ShadersSourceGenerator;

public static class AdditionalTextExtensions
{
    private static JsonSerializerOptions _jsonSerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static string GetName(this AdditionalText additionalText)
    {
        var name = Path.GetFileNameWithoutExtension(additionalText.Path).Split('.')[0].CapitalizeFirstLetter();
        return name;
    }
    public static T GetObject<T>(this AdditionalText additionalText)
    {
        var obj = JsonSerializer.Deserialize<T>(additionalText.GetText()!.ToString(), _jsonSerializerOptions)!;
        return obj;
    }


}