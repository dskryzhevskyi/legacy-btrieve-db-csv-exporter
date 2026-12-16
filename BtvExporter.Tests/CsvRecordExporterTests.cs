using System.Text;
using BtvExporter.Export;
using BtvExporter.Models;
using Xunit;

namespace BtvExporter.Tests;

/// <summary>
/// Unit tests for <see cref="CsvRecordExporter"/> CSV serialization and slot filtering.
/// </summary>
public sealed class CsvRecordExporterTests
{
    /// <summary>
    /// Verifies that empty/filler slots are skipped, <c>startOffset</c> is respected, and CSV special characters are escaped.
    /// </summary>
    [Fact]
    public void ExportToCsv_SkipsEmptySlotsAndEscapesSpecialCharacters()
    {
        var spec = new TableSpec(
            TableName: "sample",
            RecordSize: 16,
            Fields:
            [
                new("Id", 0, 4, FieldKind.Int32),
                new("Title", 4, 12, FieldKind.ShortString)
            ]
        );

        const int headerOffset = 8;
        var raw = new byte[headerOffset + 16 * 3];

        // Slot 0: all zeros (should be skipped)
        // Slot 1: Id = 101, Title = A, "B"
        var slot1Offset = headerOffset + 16;
        BitConverter.TryWriteBytes(raw.AsSpan(slot1Offset, 4), 101);
        var textBytes = Encoding.ASCII.GetBytes("A, \"B\"");
        raw[slot1Offset + 4] = (byte)textBytes.Length;
        textBytes.CopyTo(raw, slot1Offset + 5);

        // Slot 2: all 0xFF (should be skipped)
        raw.AsSpan(headerOffset + 32, 16).Fill(0xFF);

        var tempCsv = Path.Combine(Path.GetTempPath(), $"btv_test_{Guid.NewGuid():N}.csv");

        try
        {
            var count = CsvRecordExporter.ExportToCsv(raw, spec, recordSize: 16, startOffset: headerOffset, tempCsv);

            Assert.Equal(1, count);

            var lines = File.ReadAllLines(tempCsv, Encoding.UTF8);
            Assert.Equal(2, lines.Length);
            Assert.Equal("_SlotIndex,_FileOffset,Id,Title", lines[0]);
            Assert.Equal("1,24,101,\"A, \"\"B\"\"\"", lines[1]);
        }
        finally
        {
            if (File.Exists(tempCsv))
            {
                File.Delete(tempCsv);
            }
        }
    }
}