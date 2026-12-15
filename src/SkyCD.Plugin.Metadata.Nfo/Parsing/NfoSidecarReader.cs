using System.Globalization;
using System.Xml;
using System.Xml.Linq;
using SkyCD.SDK.Properties;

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
            var root = XElement.Load(reader);
            foreach (var element in root.Descendants("uniqueid"))
            {
                cancellationToken.ThrowIfCancellationRequested();
                var key = ((string?)element.Attribute("type"))?.ToLowerInvariant() switch
                {
                    "imdb" => "ImdbId",
                    "anidb" => "AniDbId",
                    "ann" or "animenewsnetwork" => "AnimeNewsNetworkId",
                    _ => null
                };
                if (key is null || element.FirstNode is not XText text) continue;
                var value = text.Value.Trim();
                var numeric = key == "ImdbId" && value.StartsWith("tt", StringComparison.Ordinal) ? value[2..] : value;
                if (int.TryParse(numeric, NumberStyles.None, CultureInfo.InvariantCulture, out var id) && id > 0)
                {
                    ids[key] = ids.TryGetValue(key, out var previous) && previous != id ? null : id;
                }
            }
            cancellationToken.ThrowIfCancellationRequested();
            var plot = root.Element("plot")?.Value.Trim();
            var description = string.IsNullOrEmpty(plot) ? root.Element("outline")?.Value.Trim() : plot;
            if (!string.IsNullOrEmpty(description))
            {
                properties[KnownPropertyKeys.Description] = description;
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
