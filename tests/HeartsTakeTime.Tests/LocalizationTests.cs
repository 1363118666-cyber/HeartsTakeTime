using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using Xunit;

namespace HeartsTakeTime.Tests;

public sealed class LocalizationTests
{
    private static readonly string[] ExpectedTranslationFiles =
    {
        "default.json",
        "de.json",
        "es.json",
        "fr.json",
        "it.json",
        "pt-BR.json",
        "vi.json",
        "zh.json"
    };

    [Fact]
    public void All_supported_translation_files_have_matching_keys_and_placeholders()
    {
        var i18n = Path.Combine(TestPaths.ProjectRoot, "src", "HeartsTakeTime", "i18n");
        var actualFiles = Directory.GetFiles(i18n, "*.json")
            .Select(path => Path.GetFileName(path))
            .OrderBy(name => name)
            .ToArray();

        Assert.Equal(ExpectedTranslationFiles.OrderBy(name => name), actualFiles);

        var english = ReadKeys(Path.Combine(i18n, "default.json"));
        foreach (var fileName in ExpectedTranslationFiles)
        {
            var translations = ReadKeys(Path.Combine(i18n, fileName));

            Assert.Equal(english.Keys.OrderBy(key => key), translations.Keys.OrderBy(key => key));
            Assert.All(translations.Values, value => Assert.False(string.IsNullOrWhiteSpace(value)));
            foreach (var key in english.Keys)
            {
                Assert.Equal(
                    GetPlaceholders(english[key]),
                    GetPlaceholders(translations[key]));
            }
        }
    }

    private static Dictionary<string, string> ReadKeys(string path)
    {
        using var document = JsonDocument.Parse(File.ReadAllText(path));
        return document.RootElement.EnumerateObject()
            .ToDictionary(property => property.Name, property => property.Value.GetString() ?? "");
    }

    private static string[] GetPlaceholders(string value)
    {
        return Regex.Matches(value, @"\{\{[A-Za-z0-9_]+\}\}")
            .Select(match => match.Value)
            .OrderBy(placeholder => placeholder)
            .ToArray();
    }
}