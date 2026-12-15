using SkyCD.SDK.Capabilities.Media;
using Xunit;

namespace SkyCD.Plugin.Metadata.Nfo.Tests;

public sealed class NfoMetadataPluginTests
{
    [Theory]
    [InlineData("movie.nfo")]
    [InlineData("movie.mkv.nfo")]
    public async Task GatherReadsAdjacentIdsForLookup(string sidecarName)
    {
        var directory = Directory.CreateTempSubdirectory("skycd-nfo-");
        try
        {
            var path = Path.Combine(directory.FullName, "movie.mkv");
            await File.WriteAllTextAsync(path, "");
            await File.WriteAllTextAsync(Path.Combine(directory.FullName, sidecarName), """
                <movie>
                  <uniqueid type="imdb">tt0665202</uniqueid>
                  <uniqueid type="anidb">42</uniqueid>
                  <uniqueid type="ann">73</uniqueid>
                </movie>
                """);
            using var input = new MetadataGatheringInput(path) { MimeType = "video/x-matroska" };
            var plugin = new NfoMetadataPlugin();
            var properties = new Dictionary<string, object>();

            var result = await plugin.GatherAsync(MetadataTarget.FilePath(path), properties, input, CancellationToken.None);

            Assert.False(result.Skipped);
            Assert.Equal("665202", properties["ImdbId"]);
            Assert.Equal("42", properties["AniDbId"]);
            Assert.Equal("73", properties["AnimeNewsNetworkId"]);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

}
