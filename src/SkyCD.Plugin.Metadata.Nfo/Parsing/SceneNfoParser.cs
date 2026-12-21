using System.Text;
using System.Text.RegularExpressions;
using SkyCD.SDK.Database.Catalog.Properties;

namespace SkyCD.Plugin.Metadata.Nfo.Parsing;

internal static partial class SceneNfoParser
{
    private static readonly Encoding Utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);
    private static readonly Encoding Dos = CodePagesEncodingProvider.Instance.GetEncoding(437)!;

    internal static void Read(ReadOnlySpan<byte> data, IDictionary<string, object> properties, CancellationToken cancellationToken)
    {
        var text = Decode(data);
        if (text.Any(character => char.IsControl(character) && character is not ('\r' or '\n' or '\t' or '\u001a')))
        {
            return;
        }

        string? description = null;
        var sectionPriority = 0;
        var bestPriority = 0;
        var lines = new List<string>();
        using var reader = new StringReader(text);
        while (reader.ReadLine() is { } rawLine)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var line = Border().Replace(rawLine.Trim(), "").Trim();
            var heading = line.Trim('[', ']', '<', '>', ' ', '=', '-', '*');
            var match = SectionHeading().Match(heading);
            if (match.Success || (line.Length == 0 && lines.Count > 0 && HorizontalRule().IsMatch(rawLine)))
            {
                SaveSection();
                var name = match.Groups["name"].Value;
                sectionPriority = name.ToLowerInvariant() switch
                {
                    "description" or "synopsis" or "story" => 3,
                    "game notes" or "program notes" or "about the game" or "about the program" => 2,
                    "release notes" => 1,
                    _ => 0
                };
                if (sectionPriority > 0 && match.Groups["body"].Value.Trim() is { Length: > 0 } body)
                {
                    lines.Add(body);
                }
                continue;
            }

            if (sectionPriority > 0 && (line.Length > 0 || lines.Count > 0))
            {
                lines.Add(ContinuationUnderline().Replace(line, ""));
            }
        }

        SaveSection();
        if (description is not null)
        {
            properties[KnownPropertyKeys.Description] = description;
        }

        void SaveSection()
        {
            var value = string.Join('\n', lines).Trim();
            if (sectionPriority > bestPriority && value.Any(char.IsLetter))
            {
                bestPriority = sectionPriority;
                description = value;
            }
            lines.Clear();
        }
    }

    private static string Decode(ReadOnlySpan<byte> data)
    {
        if (data.StartsWith(Encoding.Unicode.Preamble))
        {
            return Encoding.Unicode.GetString(data[Encoding.Unicode.Preamble.Length..]);
        }

        if (data.StartsWith(Encoding.BigEndianUnicode.Preamble))
        {
            return Encoding.BigEndianUnicode.GetString(data[Encoding.BigEndianUnicode.Preamble.Length..]);
        }

        try
        {
            return Utf8.GetString(data).TrimStart('\ufeff').TrimEnd('\u001a');
        }
        catch (DecoderFallbackException)
        {
            return Dos.GetString(data).TrimEnd('\u001a');
        }
    }

    [GeneratedRegex(@"^[\s\u2500-\u259f]+|[\s\u2500-\u259f]+$|^[-=*_]{3,}$")]
    private static partial Regex Border();

    [GeneratedRegex(@"[-=*_─━═]{3,}")]
    private static partial Regex HorizontalRule();

    [GeneratedRegex(@"^~{3,}(?:\s+|$)")]
    private static partial Regex ContinuationUnderline();

    [GeneratedRegex(@"^(?<name>description|synopsis|story|game notes|program notes|about the game|about the program|release notes|release info(?:rmation)?|installation(?: notes| instructions)?|install(?: notes| instructions)?|system requirements|requirements|group news|greet(?:ings|z|s)|credits|contact)(?:\s*[:\-║│]\s*(?<body>.*))?$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex SectionHeading();
}
