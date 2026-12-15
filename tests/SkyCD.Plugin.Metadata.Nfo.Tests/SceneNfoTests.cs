using System.Text;
using SkyCD.SDK.Capabilities.Media;
using SkyCD.SDK.Properties;
using Xunit;

namespace SkyCD.Plugin.Metadata.Nfo.Tests;

public sealed class SceneNfoTests
{
    [Fact]
    public async Task GatherReadsCp437SceneFileAndStopsAtInstallNotes()
    {
        using var stream = File.OpenRead(Fixture("BOXED-RELEASE.NFO"));
        using var input = new MetadataGatheringInput(stream) { FileName = "BOXED-RELEASE.NFO" };
        var plugin = new NfoMetadataPlugin();
        var properties = new Dictionary<string, object>();

        Assert.True(plugin.IsSupported(input));
        var result = await plugin.GatherAsync(MetadataTarget.Text("GAME.NFO"), properties, input, CancellationToken.None);

        Assert.False(result.Skipped);
        Assert.Equal("Explore the café and town.\n\nSolve a mystery.", properties[KnownPropertyKeys.Description]);
    }

    [Fact]
    public async Task GatherPrefersDescriptionAndReadsUppercaseSoftwareSidecar()
    {
        var directory = Directory.CreateTempSubdirectory("skycd-nfo-");
        try
        {
            var path = Path.Combine(directory.FullName, "game.zip");
            File.Copy(Fixture("decorated-description.nfo"), Path.Combine(directory.FullName, "game.NFO"));
            using var input = new MetadataGatheringInput(path) { MimeType = "application/zip" };
            var plugin = new NfoMetadataPlugin();
            var properties = new Dictionary<string, object>();

            Assert.True(plugin.IsSupported(input));
            var result = await plugin.GatherAsync(MetadataTarget.FilePath(path), properties, input, CancellationToken.None);

            Assert.False(result.Skipped);
            Assert.Equal("A puzzle game in the city.", properties[KnownPropertyKeys.Description]);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    [Fact]
    public async Task GatherSkipsInstallOnlyFixture()
    {
        using var stream = File.OpenRead(Fixture("install-only.nfo"));
        using var input = new MetadataGatheringInput(stream) { FileName = "install-only.nfo" };
        var plugin = new NfoMetadataPlugin();
        var properties = new Dictionary<string, object>();

        var result = await plugin.GatherAsync(MetadataTarget.Text("install-only.nfo"), properties, input, CancellationToken.None);

        Assert.True(result.Skipped);
        Assert.Empty(properties);
    }

    [Theory]
    [InlineData("Some ASCII art\nGreetz:\nGreetings to everyone.")]
    [InlineData("Release Notes:\n\0\u0001\u0002This is not a text document.")]
    [InlineData("<movie><plot>Broken XML</plot>\nDescription: This should not fall through.")]
    public async Task GatherSkipsUnsupportedContent(string content)
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));
        using var input = new MetadataGatheringInput(stream) { FileName = "READTHIS.NFO" };
        var plugin = new NfoMetadataPlugin();
        var properties = new Dictionary<string, object>();

        var result = await plugin.GatherAsync(MetadataTarget.Text("READTHIS.NFO"), properties, input, CancellationToken.None);

        Assert.True(result.Skipped);
        Assert.Empty(properties);
    }
    private static string Fixture(string name) => Path.Combine(AppContext.BaseDirectory, "Fixtures", name);
}
