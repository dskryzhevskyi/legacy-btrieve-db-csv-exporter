using System.Globalization;
using System.Text;
using BtvExporter.Decoding;
using BtvExporter.Models;

namespace BtvExporter.Export;

/// <summary>
/// Exports decoded record buffers into a UTF-8 CSV file.
/// </summary>
internal static class CsvRecordExporter
{
    /// <summary>
    /// Extracts non-empty records from <paramref name="data"/> according to <paramref name="spec"/> and writes them to CSV.
    /// </summary>
    /// <param name="data">Raw file contents.</param>
    /// <param name="spec">Table layout specification.</param>
    /// <param name="recordSize">Record size in bytes.</param>
    /// <param name="startOffset">Starting byte offset in <paramref name="data"/>.</param>
    /// <param name="outCsvPath">Destination CSV file path.</param>
    /// <returns>Number of exported non-empty records.</returns>
    public static int ExportToCsv(byte[] data, TableSpec spec, int recordSize, int startOffset, string outCsvPath)
    {
        var totalRecords = Math.Max(0, (data.Length - startOffset) / recordSize);

        var outDir = Path.GetDirectoryName(Path.GetFullPath(outCsvPath));
        if (!string.IsNullOrEmpty(outDir))
        {
            Directory.CreateDirectory(outDir);
        }

        using var writer = new StreamWriter(outCsvPath, false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

        var headers = new List<string> { "_SlotIndex", "_FileOffset" };
        headers.AddRange(spec.Fields.Select(f => f.Name));
        writer.WriteLine(string.Join(",", headers.Select(EscapeCsv)));

        var exported = 0;
        for (var idx = 0; idx < totalRecords; idx++)
        {
            var offset = startOffset + idx * recordSize;
            var record = data.AsSpan(offset, recordSize);

            if (BinaryFieldDecoder.IsAllZeroOrFill(record))
            {
                continue;
            }

            var row = new List<string>
            {
                idx.ToString(CultureInfo.InvariantCulture),
                offset.ToString(CultureInfo.InvariantCulture)
            };

            foreach (var field in spec.Fields)
            {
                row.Add(BinaryFieldDecoder.ReadFieldAsString(record, field));
            }

            writer.WriteLine(string.Join(",", row.Select(EscapeCsv)));
            exported++;
        }

        return exported;
    }

    private static string EscapeCsv(string? value)
    {
        value ??= string.Empty;
        const char quote = '"';
        if (value.IndexOf(quote) >= 0 || value.IndexOf(',') >= 0 || value.IndexOf('\n') >= 0 || value.IndexOf('\r') >= 0)
        {
            var escaped = value.Replace("\"", "\"\"");
            return "\"" + escaped + "\"";
        }

        return value;
    }
}