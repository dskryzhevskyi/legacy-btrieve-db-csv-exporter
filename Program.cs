using BtvExporter.Diagnostics;
using BtvExporter.Export;
using BtvExporter.Models;

namespace BtvExporter;

/// <summary>
/// Entry point for the Btrieve/binary record inspector and CSV exporter.
/// </summary>
internal static class Program
{
    public static int Main(string[] args)
    {
        if (args.Length < 2)
        {
            PrintUsage();
            return 1;
        }

        var tableKey = args[0];
        var filePath = args[1];

        if (!TableSchemas.ByName.TryGetValue(tableKey, out var spec))
        {
            Console.Error.WriteLine($"Unknown table '{tableKey}'. Available: customer, invoice, detail.");
            return 2;
        }

        if (!File.Exists(filePath))
        {
            Console.Error.WriteLine($"File not found: {filePath}");
            return 3;
        }

        var hasCheck = args.Contains("--check", StringComparer.OrdinalIgnoreCase);
        var hasProbe = args.Contains("--probe", StringComparer.OrdinalIgnoreCase);

        var positional = args.Skip(2)
            .Where(a => !a.StartsWith("--", StringComparison.Ordinal))
            .ToArray();

        var recordSize = positional.Length >= 2 && int.TryParse(positional[1], out var rs) && rs > 0
            ? rs
            : spec.RecordSize;

        var startOffset = positional.Length >= 3 && int.TryParse(positional[2], out var so) && so >= 0
            ? so
            : 0;

        var data = File.ReadAllBytes(filePath);

        if (hasProbe)
        {
            var maxProbeOffset = positional.Length >= 4 && int.TryParse(positional[3], out var mp) && mp > startOffset
                ? Math.Min(mp, data.Length - recordSize)
                : Math.Min(4096, data.Length - recordSize);

            LayoutDiagnostics.RunProbe(data, spec, recordSize, startOffset, maxProbeOffset);
            return 0;
        }

        if (hasCheck)
        {
            LayoutDiagnostics.RunSanityCheck(data, spec, recordSize, startOffset);
            return 0;
        }

        if (positional.Length < 1)
        {
            PrintUsage();
            return 1;
        }

        var outCsvPath = positional[0];
        var exported = CsvRecordExporter.ExportToCsv(data, spec, recordSize, startOffset, outCsvPath);

        Console.WriteLine(
            $"Done. File: {filePath} | Table: {spec.TableName} | " +
            $"RecordSize: {recordSize} | StartOffset: {startOffset} | Exported: {exported} -> {outCsvPath}");

        return 0;
    }

    private static void PrintUsage()
    {
        Console.WriteLine("Usage:");
        Console.WriteLine("  dotnet run -- <table> <path-to-file> <output-csv> [recordSize] [startOffset]");
        Console.WriteLine("  dotnet run -- <table> <path-to-file> --check [recordSize] [startOffset]");
        Console.WriteLine("  dotnet run -- <table> <path-to-file> --probe [recordSize] [startOffset] [maxOffset]");
    }
}
