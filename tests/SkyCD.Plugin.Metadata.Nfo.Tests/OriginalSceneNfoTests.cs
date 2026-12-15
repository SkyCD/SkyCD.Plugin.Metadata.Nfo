using SkyCD.SDK.Capabilities.Media;
using SkyCD.SDK.Properties;
using Xunit;

namespace SkyCD.Plugin.Metadata.Nfo.Tests;

public sealed class OriginalSceneNfoTests
{
    private const string CorpusVariable = "SKYCD_SCENE_NFO_CORPUS";

    [OriginalSceneNfoTheory]
    [InlineData("905", "ANTHEM.NFO", true)]
    [InlineData("RAZOR", "SOLAR.NFO", true)]
    [InlineData("905", "TITAN.NFO", false)]
    public async Task GatherReadsOriginalSceneRelease(string folder, string name, bool expectDescription)
    {
        var path = Path.Combine(Environment.GetEnvironmentVariable(CorpusVariable)!, folder, name);
        using var input = new MetadataGatheringInput(path);
        var properties = new Dictionary<string, object>();
        var plugin = new NfoMetadataPlugin();

        Assert.True(plugin.IsSupported(input));
        var result = await plugin.GatherAsync(MetadataTarget.FilePath(path), properties, input, CancellationToken.None);

        Assert.Equal(!expectDescription, result.Skipped);
        Assert.Equal(expectDescription, properties.TryGetValue(KnownPropertyKeys.Description, out var value));
        if (expectDescription)
        {
            Assert.NotEmpty(Assert.IsType<string>(value));
        }
    }

    private sealed class OriginalSceneNfoTheoryAttribute : TheoryAttribute
    {
        public OriginalSceneNfoTheoryAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(CorpusVariable)))
            {
                Skip = $"Set {CorpusVariable} to the extracted Defacto2 corpus to run this test.";
            }
        }
    }
}
