using SkyCD.SDK.Capabilities.Media;
using SkyCD.SDK.Properties;
using Xunit;

namespace SkyCD.Plugin.Metadata.Nfo.Tests;

public sealed class ReleaseLayoutNfoTests
{
    [Theory]
    [InlineData("moon-harbor.nfo", "Graphics: EGA/VGA", "Guide a small ferry")]
    [InlineData("glass-citadel.nfo", "Graphics: CGA/EGA/VGA", "Map the towers")]
    public async Task GatherReadsGameNotesFromHistoricalReleaseLayout(string name, string graphics, string synopsis)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Fixtures", name);
        using var stream = File.OpenRead(path);
        using var input = new MetadataGatheringInput(stream) { FileName = name };
        var properties = new Dictionary<string, object>();
        var plugin = new NfoMetadataPlugin();

        Assert.True(plugin.IsSupported(input));
        var result = await plugin.GatherAsync(MetadataTarget.Text(name), properties, input, CancellationToken.None);

        Assert.False(result.Skipped);
        var description = Assert.IsType<string>(properties[KnownPropertyKeys.Description]);
        Assert.StartsWith(graphics, description);
        Assert.Contains(synopsis, description);
        Assert.DoesNotContain("Installation notes:", description, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("quick start guide", description);
    }

    [Theory]
    [InlineData("ember-forge.NFO", "Light the furnaces beneath the old observatory.\nRoute steam through three banks of copper pipes.\n\nThe demo includes the first shift.")]
    [InlineData("signal-spire.NFO", "Carry the message past the silent relay.\nKeep the polar beacon in view.\nThe practice course closes at midnight.")]
    [InlineData("static-cartel.NFO", null)]
    public async Task GatherReadsOnlyDescriptionsFromCp437BoxLayouts(string name, string? expected)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Fixtures", name);
        using var stream = File.OpenRead(path);
        using var input = new MetadataGatheringInput(stream) { FileName = name };
        var properties = new Dictionary<string, object>();
        var plugin = new NfoMetadataPlugin();

        var result = await plugin.GatherAsync(MetadataTarget.Text(name), properties, input, CancellationToken.None);

        Assert.Equal(expected is null, result.Skipped);
        Assert.Equal(expected, properties.GetValueOrDefault(KnownPropertyKeys.Description));
    }
}
