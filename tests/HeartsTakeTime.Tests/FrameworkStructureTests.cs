using Xunit;

namespace HeartsTakeTime.Tests;

public sealed class FrameworkStructureTests
{
    [Theory]
    [InlineData("AGENTS.md")]
    [InlineData("docs/ARCHITECTURE.md")]
    [InlineData("docs/LOCALIZATION.md")]
    [InlineData("docs/RELEASE.md")]
    [InlineData("docs/NEXT.md")]
    [InlineData("docs/MODULES.md")]
    [InlineData("docs/WORKFLOW.md")]
    public void Required_framework_documents_exist(string relativePath)
    {
        var path = Path.Combine(TestPaths.ProjectRoot, relativePath.Replace('/', Path.DirectorySeparatorChar));

        Assert.True(File.Exists(path), $"Required framework document is missing: {relativePath}");
    }

    [Fact]
    public void Next_document_stays_short()
    {
        var path = Path.Combine(TestPaths.ProjectRoot, "docs", "NEXT.md");
        var lineCount = File.ReadAllLines(path).Length;

        Assert.InRange(lineCount, 1, 20);
    }
}