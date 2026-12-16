using BtvExporter.Decoding;
using BtvExporter.Models;

namespace BtvExporter.Diagnostics;

/// <summary>
/// Provides layout sanity checks and starting-offset probing for raw data files.
/// </summary>
internal static class LayoutDiagnostics
{
    /// <summary>
    /// Scans non-empty record slots and reports heuristic mismatch rates per field.
    /// </summary>
    /// <param name="data">Raw file contents.</param>
    /// <param name="spec">Table layout specification.</param>
    /// <param name="recordSize">Record size in bytes used for slicing.</param>
    /// <param name="startOffset">Byte offset where record scanning begins.</param>
    public static void RunSanityCheck(byte[] data, TableSpec spec, int recordSize, int startOffset)
    {
        var totalRecords = Math.Max(0, (data.Length - startOffset) / recordSize);
        var nonEmptyCount = 0;
        var suspectByField = spec.Fields.ToDictionary(f => f.Name, _ => 0);

        for (var idx = 0; idx < totalRecords; idx++)
        {
            var offset = startOffset + idx * recordSize;
            var record = data.AsSpan(offset, recordSize);
            if (BinaryFieldDecoder.IsAllZeroOrFill(record))
            {
                continue;
            }

            nonEmptyCount++;

            foreach (var field in spec.Fields)
            {
                if (BinaryFieldDecoder.IsFieldSuspicious(record, field))
                {
                    suspectByField[field.Name]++;
                }
            }
        }

        Console.WriteLine(
            $"Layout check [{spec.TableName}] | RecordSize: {recordSize} | " +
            $"StartOffset: {startOffset} | Non-empty slots: {nonEmptyCount}");

        if (nonEmptyCount == 0)
        {
            Console.WriteLine("No non-empty records found; try --probe or adjust recordSize/startOffset.");
            return;
        }

        foreach (var field in spec.Fields)
        {
            var bad = suspectByField[field.Name];
            var pct = bad * 100.0 / nonEmptyCount;
            var status = pct > 25.0 ? "SUSPECT" : "OK";
            Console.WriteLine(
                $"  [{status,7}] {field.Name,-16} off={field.Offset,3} len={field.Length,2} " +
                $"kind={field.Kind,-12} bad={bad,4}/{nonEmptyCount,4} ({pct,5:F1}%)");
        }
    }

    /// <summary>
    /// Probes candidate start offsets across a byte range and prints offsets where string fields look readable.
    /// </summary>
    /// <param name="data">Raw file contents.</param>
    /// <param name="spec">Table layout specification.</param>
    /// <param name="recordSize">Record size in bytes used for slicing.</param>
    /// <param name="startOffset">First candidate start offset.</param>
    /// <param name="maxProbeOffset">Last candidate start offset to test.</param>
    public static void RunProbe(byte[] data, TableSpec spec, int recordSize, int startOffset, int maxProbeOffset)
    {
        Console.WriteLine(
            $"Offset probe [{spec.TableName}] | RecordSize: {recordSize} | " +
            $"Range: {startOffset}..{maxProbeOffset}");

        var candidateStrFields = spec.Fields
            .Where(f => f.Kind is FieldKind.ShortString or FieldKind.FixedAscii && f.Length >= 4)
            .Take(4)
            .ToArray();

        var shown = 0;
        for (var off = startOffset; off <= maxProbeOffset; off++)
        {
            if (off + recordSize > data.Length)
            {
                break;
            }

            var record = data.AsSpan(off, recordSize);
            if (BinaryFieldDecoder.IsAllZeroOrFill(record))
            {
                continue;
            }

            var score = 0;
            var previews = new List<string>();

            foreach (var field in candidateStrFields)
            {
                if (field.Offset + field.Length > record.Length) continue;

                var slice = record.Slice(field.Offset, field.Length);
                var value = BinaryFieldDecoder.ReadFieldAsString(record, field);
                var printableRatio = BinaryFieldDecoder.GetPrintableRatio(value);

                if (value.Length >= 2 && printableRatio >= 0.9 && slice.Length > 0)
                {
                    score++;
                    previews.Add($"{field.Name}=\"{Truncate(value, 18)}\"");
                }
            }

            if (score >= 2)
            {
                Console.WriteLine($"  offset={off,5} (score={score}) -> {string.Join(" | ", previews)}");
                shown++;
                if (shown >= 30)
                {
                    Console.WriteLine("  ...showing first 30 matching offsets.");
                    break;
                }
            }
        }

        if (shown == 0)
        {
            Console.WriteLine("  No promising offsets found by text heuristics; check RecordSize or encoding.");
        }
    }

    private static string Truncate(string value, int maxLen) =>
        value.Length <= maxLen ? value : string.Concat(value.AsSpan(0, maxLen), "...");
}