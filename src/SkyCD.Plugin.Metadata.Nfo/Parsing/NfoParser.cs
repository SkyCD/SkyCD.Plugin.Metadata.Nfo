using System.Buffers;
using System.Text;

namespace SkyCD.Plugin.Metadata.Nfo.Parsing;

internal static class NfoParser
{
    private const int MaxFileBytes = 512 * 1024;

    internal static void Read(Stream source, IDictionary<string, object> properties, CancellationToken cancellationToken)
    {
        var buffer = ArrayPool<byte>.Shared.Rent(MaxFileBytes + 1);
        try
        {
            var count = source.ReadAtLeast(buffer.AsSpan(0, MaxFileBytes + 1), MaxFileBytes + 1, throwOnEndOfStream: false);
            cancellationToken.ThrowIfCancellationRequested();
            if (count > MaxFileBytes) return;

            using var document = new MemoryStream(buffer, 0, count, writable: false);
            using var probe = new StreamReader(document, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, leaveOpen: true);
            int first;
            do
            {
                first = probe.Read();
            } while (first >= 0 && char.IsWhiteSpace((char)first));

            var next = probe.Peek();
            if (first == '<' && (next is '?' or '!' || next >= 0 && char.IsLetter((char)next)))
            {
                document.Position = 0;
                KodiNfoParser.Read(document, properties, cancellationToken);
            }
            else
            {
                SceneNfoParser.Read(buffer.AsSpan(0, count), properties, cancellationToken);
            }
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }
}
