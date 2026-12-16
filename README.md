# Legacy Btrieve DB CSV Exporter

![.NET](https://img.shields.io/badge/.NET-11.0-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-15-239120?style=flat-square&logo=csharp&logoColor=white)
![Format](https://img.shields.io/badge/Format-Btrieve%20%7C%20Pascal-0078D4?style=flat-square)
![Output](https://img.shields.io/badge/Output-UTF--8%20CSV-2EA44F?style=flat-square)
![License](https://img.shields.io/badge/License-MIT-blue?style=flat-square)

A C# 15 / .NET 11 CLI tool for extracting, validating, and exporting legacy Pascal and Btrieve database records (`customer`, `invoice`, `detail`) to UTF-8 CSV.

Built on practical experience reverse-engineering and migrating legacy binary data formats, this repository provides a clean, deterministic pipeline for reading fixed-size binary records and inspecting layout alignment across different data versions.

## Overview

Legacy Pascal/Delphi and Btrieve-based applications store fixed-size binary records using compiler- and platform-specific representations such as `ShortString`, `Real48`, `ByteBool`, and byte flag blocks. Across application releases, branches, or database snapshots, record sizes, page/header offsets, and field alignments can vary.

`BtvExporter` enables you to:
1. **Export Records to CSV:** Decode non-empty binary slots into a UTF-8 CSV file (with BOM) enriched with `_SlotIndex` and `_FileOffset` metadata.
2. **Validate Field Layouts (`--check`):** Run per-field heuristic sanity checks across non-empty records to catch misaligned offsets or unexpected data types before exporting.
3. **Probe Start Offsets (`--probe`):** Scan across a byte range to locate candidate starting offsets where expected text fields decode cleanly.
4. **Adapt Schemas Incrementally:** Tune record sizes, starting offsets, and field definitions against real `.btv` files and reference `.pas` record declarations.

## Project Structure

```text
legacy-btrieve-db-csv-exporter/
├── BtvExporter.csproj          # Console app targeting net11.0 with C# 15
├── Program.cs                  # CLI argument parsing and mode dispatch
├── README.md
├── .gitignore
├── Models/
│   └── SchemaModels.cs         # FieldKind, FieldSpec, TableSpec, and TableSchemas.ByName
├── Decoding/
│   └── BinaryFieldDecoder.cs   # Binary type decoders, slot filters, and field sanity heuristics
├── Diagnostics/
│   └── LayoutDiagnostics.cs    # --check and --probe diagnostic modes
├── Export/
│   └── CsvRecordExporter.cs    # UTF-8 CSV writer with RFC-compliant escaping
└── Schemas/
    ├── CustomerRecord.pas      # Reference Pascal declaration for customer records
    ├── InvoiceRecord.pas       # Reference Pascal declaration for invoice records
    └── DetailRecord.pas        # Reference Pascal declaration for detail records
```

## Supported Field Types

* `ShortString` — 1-byte length prefix followed by character bytes (safely clamped to the remaining field length), decoded using legacy code page `CP437` (with fallback to `Latin-1`) and trimmed of trailing nulls and spaces.
* `FixedAscii` — fixed-width character slice decoded with the configured legacy code page and trimmed of trailing nulls and spaces.
* `Int32`, `Int16`, `UInt16`, `Byte` — standard little-endian integer values.
* `ByteBool` — single-byte boolean (`!= 0` evaluates to `true`; values `> 1` are flagged during `--check`).
* `Real48` — 6-byte Borland/Turbo Pascal floating-point representation (biased exponent in byte `0`, sign bit in byte `5`, and 40-bit mantissa with implicit leading bit).
* `ByteArrayHex` — raw byte sequence formatted as uppercase hexadecimal (useful for inspecting flag blocks such as `flag[1..20]`).

## Usage

### 1. Export Records to CSV

Extracts non-empty records and writes them to a UTF-8 CSV file (including `_SlotIndex` and `_FileOffset` columns):

```bash
dotnet run -- detail "path\to\detail.btv" ".\out\detail.csv" [recordSize] [startOffset]
```

### 2. Check Layout Sanity (`--check`)

Scans non-empty record slots and reports how frequently each field fails heuristic validation (such as out-of-range `ShortString` length prefixes, non-printable control characters, or out-of-range `Real48` exponent bytes):

```bash
dotnet run -- invoice "path\to\invoice.btv" --check [recordSize] [startOffset]
```

### 3. Probe Candidate Start Offsets (`--probe`)

Slides the record frame across `[startOffset..maxProbeOffset]` and lists offsets where multiple string fields decode with readable text:

```bash
dotnet run -- customer "path\to\customer.btv" --probe [recordSize] [startOffset] [maxProbeOffset]
```

Example probing the first 8,192 bytes using a 550-byte record size:

```bash
dotnet run -- customer "path\to\customer.btv" --probe 550 0 8192
```

## Working With Real Data Files

When adapting the schemas to specific database files or application versions:
* Pass `recordSize` and `startOffset` via the CLI to test frame alignment quickly without recompiling.
* Update field offsets, lengths, and `FieldKind` entries in `Models/SchemaModels.cs` based on `--check` reports and the reference `.pas` definitions in `Schemas/`.
* Keep local binary databases, raw dumps, and generated CSV files out of version control via `.gitignore`, committing layout adjustments and decoder updates incrementally.

## References & Further Reading

* [.NET Documentation](https://learn.microsoft.com/en-us/dotnet/) — .NET SDK, CLI (`dotnet run`), and C# language reference.
* [Actian Zen / Btrieve Documentation](https://docs.actian.com/zen/) — Btrieve file architecture, record management, and status codes.
* [Free Pascal / Turbo Pascal Type Reference](https://www.freepascal.org/docs-html/ref/ref.html) — legacy Pascal data types including `ShortString`, `ByteBool`, and floating-point representations.
