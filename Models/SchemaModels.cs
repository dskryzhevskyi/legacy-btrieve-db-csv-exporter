namespace BtvExporter.Models;

/// <summary>
/// Supported field representations inside legacy Pascal/Btrieve record layouts.
/// </summary>
internal enum FieldKind
{
    ShortString,
    FixedAscii,
    Int32,
    Int16,
    UInt16,
    Byte,
    ByteBool,
    Real48,
    ByteArrayHex
}

/// <summary>
/// Describes a single field's byte offset, length, and decoding kind within a record buffer.
/// </summary>
/// <param name="Name">Output column name for the field.</param>
/// <param name="Offset">Zero-based byte offset relative to the start of a record.</param>
/// <param name="Length">Byte length occupied by the field in the record buffer.</param>
/// <param name="Kind">How raw bytes should be decoded or validated.</param>
/// <param name="Note">Optional layout or domain note for reference.</param>
internal readonly record struct FieldSpec(
    string Name,
    int Offset,
    int Length,
    FieldKind Kind,
    string? Note = null
);

/// <summary>
/// Describes a table's record size and field layout.
/// </summary>
/// <param name="TableName">Logical table identifier (such as customer, invoice, or detail).</param>
/// <param name="RecordSize">Default record size in bytes.</param>
/// <param name="Fields">Ordered list of field specifications.</param>
internal sealed record TableSpec(
    string TableName,
    int RecordSize,
    IReadOnlyList<FieldSpec> Fields
);

/// <summary>
/// Holds record layouts extracted from legacy Pascal/Btrieve definitions for layout testing and export.
/// </summary>
internal static class TableSchemas
{
    /// <summary>
    /// Lookup dictionary of table schemas keyed by table name.
    /// </summary>
    public static IReadOnlyDictionary<string, TableSpec> ByName { get; } =
        new Dictionary<string, TableSpec>(StringComparer.OrdinalIgnoreCase)
        {
            ["customer"] = new TableSpec(
                TableName: "customer",
                RecordSize: 550,
                Fields:
                [
                    new("Status", 0, 4, FieldKind.Int32),
                    new("Code", 4, 9, FieldKind.ShortString),
                    new("Name", 13, 41, FieldKind.ShortString),
                    new("Name2", 54, 41, FieldKind.ShortString),
                    new("Street", 95, 31, FieldKind.ShortString),
                    new("City", 126, 31, FieldKind.ShortString),
                    new("Tax", 157, 17, FieldKind.ShortString),
                    new("Phone", 174, 20, FieldKind.ShortString),
                    new("Clas", 194, 10, FieldKind.ShortString),
                    new("Discount", 204, 10, FieldKind.ShortString),
                    new("DiscCut", 214, 10, FieldKind.ShortString),
                    new("ZipCode", 224, 10, FieldKind.ShortString),
                    new("OldBal", 234, 6, FieldKind.Real48),
                    new("IntOff", 240, 1, FieldKind.ByteBool),
                    new("CoaCode", 241, 9, FieldKind.ShortString),
                    new("Fax", 256, 20, FieldKind.ShortString),
                    new("Max", 276, 6, FieldKind.Real48),
                    new("Id", 282, 16, FieldKind.ShortString),
                    new("Flags1_20", 472, 20, FieldKind.ByteArrayHex)
                ]
            ),

            ["invoice"] = new TableSpec(
                TableName: "invoice",
                RecordSize: 450,
                Fields:
                [
                    new("Status", 0, 4, FieldKind.Int32),
                    new("Vend", 4, 1, FieldKind.ByteBool),
                    new("InvCode", 5, 9, FieldKind.ShortString),
                    new("CusCode", 14, 9, FieldKind.ShortString),
                    new("PoNumber", 23, 9, FieldKind.ShortString),
                    new("OrigDate", 32, 9, FieldKind.ShortString),
                    new("Method", 41, 10, FieldKind.ShortString),
                    new("IntDate", 51, 9, FieldKind.ShortString),
                    new("Howpay", 69, 9, FieldKind.ShortString),
                    new("AdvName", 78, 29, FieldKind.ShortString),
                    new("AdvPhone", 107, 14, FieldKind.ShortString),
                    new("OrigBal", 136, 6, FieldKind.Real48),
                    new("CurrBal", 142, 6, FieldKind.Real48),
                    new("DiscUsed", 148, 6, FieldKind.Real48),
                    new("DiscTaken", 154, 6, FieldKind.Real48),
                    new("Stax", 172, 6, FieldKind.Real48),
                    new("Id", 178, 16, FieldKind.ShortString),
                    new("InvTyp", 210, 1, FieldKind.FixedAscii),
                    new("Owing", 211, 1, FieldKind.ByteBool),
                    new("Payable", 212, 1, FieldKind.ByteBool),
                    new("StatCode", 213, 1, FieldKind.Byte),
                    new("Posted", 351, 1, FieldKind.ByteBool),
                    new("Flags1_20", 352, 20, FieldKind.ByteArrayHex),
                    new("DueDate", 378, 9, FieldKind.ShortString),
                    new("SubTotal", 397, 6, FieldKind.Real48),
                    new("LaborTotal", 403, 6, FieldKind.Real48),
                    new("Deposit", 409, 6, FieldKind.Real48),
                    new("MaterialsTotal", 415, 6, FieldKind.Real48),
                    new("Refund", 421, 6, FieldKind.Real48)
                ]
            ),

            ["detail"] = new TableSpec(
                TableName: "detail",
                RecordSize: 266,
                Fields:
                [
                    new("Status", 0, 4, FieldKind.Int32),
                    new("InvCode", 4, 9, FieldKind.ShortString),
                    new("PrdCode", 13, 9, FieldKind.ShortString),
                    new("OldDescrip", 22, 31, FieldKind.ShortString),
                    new("ExtraDtl", 53, 10, FieldKind.ShortString),
                    new("Units", 63, 10, FieldKind.ShortString),
                    new("ExciseTax", 73, 6, FieldKind.Real48),
                    new("ExciseType", 79, 1, FieldKind.Byte),
                    new("Disc", 83, 3, FieldKind.ShortString),
                    new("Taxable", 86, 1, FieldKind.ByteBool),
                    new("Package", 87, 9, FieldKind.ShortString),
                    new("Surtax", 96, 7, FieldKind.ShortString),
                    new("PartialR", 103, 6, FieldKind.Real48),
                    new("Measure", 109, 2, FieldKind.UInt16),
                    new("TypChrg", 110, 1, FieldKind.FixedAscii),
                    new("DepositDate", 112, 9, FieldKind.ShortString),
                    new("FlatRate", 121, 6, FieldKind.Real48),
                    new("Price", 127, 13, FieldKind.ShortString),
                    new("BigCode", 141, 21, FieldKind.ShortString),
                    new("Description", 162, 51, FieldKind.ShortString),
                    new("VendorCode", 213, 9, FieldKind.ShortString),
                    new("Xtra4", 222, 6, FieldKind.Real48),
                    new("Xtra5", 228, 6, FieldKind.Real48),
                    new("Xtra6", 234, 1, FieldKind.ByteBool),
                    new("Flags1_20", 235, 20, FieldKind.ByteArrayHex),
                    new("Labor", 256, 1, FieldKind.ByteBool),
                    new("Date", 257, 9, FieldKind.ShortString)
                ]
            )
        };
}
