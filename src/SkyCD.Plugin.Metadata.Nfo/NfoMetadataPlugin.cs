using SkyCD.Plugin.Metadata.Nfo.Parsing;
using SkyCD.SDK.Capabilities.Media;

namespace SkyCD.Plugin.Metadata.Nfo;

public sealed class NfoMetadataPlugin : IMetadataGatherer
{
    public string SourceId => "nfo-sidecar";
    public string DisplayName => "NFO Sidecar Metadata";
    public int GatheringPriority => 200;
    public bool IsOptIn => false;

    public bool IsSupported(MetadataGatheringInput input) =>
        IsNfo(input.FileName) || FindSidecar(input.Path) is not null;

    public Task<MetadataGatheringResult> GatherAsync(MetadataTarget target, IDictionary<string, object> properties,
        CancellationToken cancellationToken) =>
        Task.FromResult(MetadataGatheringResult.Skip(SourceId));

    public Task<MetadataGatheringResult> GatherAsync(MetadataTarget target, IDictionary<string, object> properties,
        MetadataGatheringInput input, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var metadata = new Dictionary<string, object>(StringComparer.Ordinal);
        try
        {
            if (IsNfo(input.FileName))
            {
                NfoParser.Read(input.Stream, metadata, cancellationToken);
            }
            else if (FindSidecar(input.Path) is { } sidecar)
            {
                using var source = File.OpenRead(sidecar);
                NfoParser.Read(source, metadata, cancellationToken);
            }
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
        catch (MetadataInputStreamUnavailableException)
        {
        }

        foreach (var (key, value) in metadata)
        {
            properties[key] = value;
        }

        return Task.FromResult(metadata.Count == 0 ? MetadataGatheringResult.Skip(SourceId) : MetadataGatheringResult.Success(SourceId));
    }

    private static bool IsNfo(string? path) =>
        string.Equals(Path.GetExtension(path), ".nfo", StringComparison.OrdinalIgnoreCase);

    private static string? FindSidecar(string? path)
    {
        if (path is null || !Path.IsPathFullyQualified(path) || IsNfo(path)) return null;

        var sidecar = Path.ChangeExtension(path, ".nfo");
        if (File.Exists(sidecar)) return sidecar;

        var appended = path + ".nfo";
        if (File.Exists(appended)) return appended;

        // DOS release archives commonly use uppercase extensions on case-sensitive file systems.
        sidecar = Path.ChangeExtension(path, ".NFO");
        if (File.Exists(sidecar)) return sidecar;

        appended = path + ".NFO";
        return File.Exists(appended) ? appended : null;
    }
}
