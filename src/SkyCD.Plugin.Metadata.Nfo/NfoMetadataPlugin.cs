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
        input.MimeType?.StartsWith("video/", StringComparison.OrdinalIgnoreCase) == true &&
        input.Path is { } path && Path.IsPathFullyQualified(path) && !Path.GetExtension(path).Equals(".nfo", StringComparison.OrdinalIgnoreCase);

    public Task<MetadataGatheringResult> GatherAsync(MetadataTarget target, IDictionary<string, object> properties,
        CancellationToken cancellationToken) =>
        Task.FromResult(MetadataGatheringResult.Skip(SourceId));

    public Task<MetadataGatheringResult> GatherAsync(MetadataTarget target, IDictionary<string, object> properties,
        MetadataGatheringInput input, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!IsSupported(input) || input.Path is not { } path)
        {
            return Task.FromResult(MetadataGatheringResult.Skip(SourceId));
        }

        var sidecar = Path.ChangeExtension(path, ".nfo");
        if (!File.Exists(sidecar))
        {
            sidecar = path + ".nfo";
        }

        var metadata = new Dictionary<string, object>(StringComparer.Ordinal);
        NfoSidecarReader.Read(sidecar, metadata, cancellationToken);
        foreach (var (key, value) in metadata)
        {
            properties[key] = value;
        }

        return Task.FromResult(metadata.Count == 0 ? MetadataGatheringResult.Skip(SourceId) : MetadataGatheringResult.Success(SourceId));
    }
}
