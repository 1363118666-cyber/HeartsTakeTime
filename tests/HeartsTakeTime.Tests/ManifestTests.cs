using System.Text.Json;
using Xunit;

namespace HeartsTakeTime.Tests;

public sealed class ManifestTests
{
    [Fact]
    public void Manifest_has_expected_identity_and_entry_assembly()
    {
        using var document = JsonDocument.Parse(ReadManifest());
        var root = document.RootElement;

        Assert.Equal("Hearts Take Time", root.GetProperty("Name").GetString());
        Assert.Equal("ModHoarderHamster", root.GetProperty("Author").GetString());
        Assert.Equal("ModHoarderHamster.HeartsTakeTime", root.GetProperty("UniqueID").GetString());
        Assert.Equal("HeartsTakeTime.dll", root.GetProperty("EntryDll").GetString());
    }

[Fact]
    public void Manifest_declares_gmcm_as_an_optional_dependency()
    {
        using var document = JsonDocument.Parse(ReadManifest());
        var root = document.RootElement;

        Assert.True(root.TryGetProperty("Dependencies", out var dependencies));
        var gmcm = dependencies.EnumerateArray()
            .SingleOrDefault(dependency =>
                dependency.TryGetProperty("UniqueID", out var id) &&
                id.GetString() == "spacechase0.GenericModConfigMenu");

        Assert.Equal(JsonValueKind.Object, gmcm.ValueKind);
        Assert.False(gmcm.GetProperty("IsRequired").GetBoolean());
        Assert.Equal("1.16.0", gmcm.GetProperty("MinimumVersion").GetString());
    }

    private static string ReadManifest()
    {
        var path = Path.Combine(TestPaths.ProjectRoot, "src", "HeartsTakeTime", "manifest.json");
        return File.ReadAllText(path);
    }
}