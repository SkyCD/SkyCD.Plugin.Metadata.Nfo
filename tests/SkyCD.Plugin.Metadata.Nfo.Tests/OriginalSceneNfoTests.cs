using System.Security.Cryptography;
using SkyCD.SDK.Capabilities.Media;
using SkyCD.SDK.Properties;
using Xunit;

namespace SkyCD.Plugin.Metadata.Nfo.Tests;

public sealed class OriginalSceneNfoTests
{
    private const string VerifyVariable = "SKYCD_VERIFY_ORIGINAL_NFOS";
    private const string Archive = "https://raw.githubusercontent.com/Defacto2/websites/"
        + "442233ba13170251490ee54b8e951386675539be/defacto2-2010/groups/pe/";

    [OriginalSceneNfoTheory]
    [InlineData("FATALW.NFO", "8e87f878d7ccf17896c14d187edbe979ea93a889a14f01f3bf006437ea1c452f", "Hi-res EGA/VGA")]
    [InlineData("KHALAAN.NFO", "fb9b5f1cdb84b2452c6e1e4c28f728412ed211d2c70c37ef6a2d448c1c4e3c31", "CGA/EGA/VGA")]
    public async Task GatherReadsOriginalSceneRelease(string name, string expectedHash, string graphics)
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        var bytes = await client.GetByteArrayAsync(Archive + name);
        Assert.Equal(expectedHash, Convert.ToHexStringLower(SHA256.HashData(bytes)));

        using var stream = new MemoryStream(bytes, writable: false);
        using var input = new MetadataGatheringInput(stream) { FileName = name };
        var properties = new Dictionary<string, object>();
        var plugin = new NfoMetadataPlugin();

        Assert.True(plugin.IsSupported(input));
        var result = await plugin.GatherAsync(MetadataTarget.Text(name), properties, input, CancellationToken.None);

        Assert.False(result.Skipped);
        var description = Assert.IsType<string>(properties[KnownPropertyKeys.Description]);
        Assert.Contains(graphics, description);
        Assert.DoesNotContain("Installation notes:", description, StringComparison.OrdinalIgnoreCase);
    }

    private sealed class OriginalSceneNfoTheoryAttribute : TheoryAttribute
    {
        public OriginalSceneNfoTheoryAttribute()
        {
            if (Environment.GetEnvironmentVariable(VerifyVariable) != "1")
            {
                Skip = $"Set {VerifyVariable}=1 to run the network-backed original release tests.";
            }
        }
    }
}
