using SkyCD.SDK.Capabilities.Media;
using SkyCD.SDK.Properties;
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

    [Theory]
    [InlineData("<movie><outline>Short summary</outline><plot>  Full &amp; detailed plot  </plot></movie>", "Full & detailed plot")]
    [InlineData("<episodedetails><plot><![CDATA[Episode description]]></plot></episodedetails>", "Episode description")]
    [InlineData("<movie><plot> </plot><outline>Short summary</outline></movie>", "Short summary")]
    [InlineData("<movie><plot> </plot></movie>", null)]
    [InlineData("<movie><plot>Incomplete sidecar</plot>", null)]
    public async Task GatherReadsDescriptionWithoutIds(string xml, string? expectedDescription)
    {
        var directory = Directory.CreateTempSubdirectory("skycd-nfo-");
        try
        {
            var path = Path.Combine(directory.FullName, "movie.mkv");
            await File.WriteAllBytesAsync(path, []);
            await File.WriteAllTextAsync(Path.ChangeExtension(path, ".nfo"), xml);
            using var input = new MetadataGatheringInput(path) { MimeType = "video/x-matroska" };
            var plugin = new NfoMetadataPlugin();
            var properties = new Dictionary<string, object>();

            var result = await plugin.GatherAsync(MetadataTarget.FilePath(path), properties, input, CancellationToken.None);

            Assert.Equal(expectedDescription is null, result.Skipped);
            Assert.Equal(expectedDescription, properties.GetValueOrDefault(KnownPropertyKeys.Description));
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }
}
