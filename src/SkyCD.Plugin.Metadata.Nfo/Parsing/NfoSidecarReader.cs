using System.Globalization;
using System.Xml;

namespace SkyCD.Plugin.Metadata.Nfo.Parsing;

internal static class NfoSidecarReader
{
    internal static void Read(string sidecar, IDictionary<string, object> properties, CancellationToken cancellationToken)
    {
        try
        {
            var ids = new Dictionary<string, int?>(StringComparer.Ordinal);
            using var reader = XmlReader.Create(sidecar, new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                MaxCharactersInDocument = 128 * 1024
            });
            while (reader.Read())
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (reader.NodeType != XmlNodeType.Element || reader.Name != "uniqueid") continue;
                var key = reader.GetAttribute("type")?.ToLowerInvariant() switch
                {
                    "imdb" => "ImdbId",
                    "anidb" => "AniDbId",
                    "ann" or "animenewsnetwork" => "AnimeNewsNetworkId",
                    _ => null
                };
                if (key is null || !reader.Read() || reader.NodeType != XmlNodeType.Text) continue;
                var value = reader.Value.Trim();
                var numeric = key == "ImdbId" && value.StartsWith("tt", StringComparison.Ordinal) ? value[2..] : value;
                if (int.TryParse(numeric, NumberStyles.None, CultureInfo.InvariantCulture, out var id) && id > 0)
                {
                    ids[key] = ids.TryGetValue(key, out var previous) && previous != id ? null : id;
                }
            }
            foreach (var (key, id) in ids)
            {
                if (id is not null) properties[key] = id.Value.ToString(CultureInfo.InvariantCulture);
            }
        }
        catch (XmlException)
        {
            // Many .nfo files contain plain text instead of XML metadata.
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }
}
