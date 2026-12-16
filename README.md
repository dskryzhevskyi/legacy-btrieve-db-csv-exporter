# Legacy Btrieve DB CSV Exporter

![.NET 11.0](https://img.shields.io/badge/.NET-11.0-512BD4?logo=dotnet&logoColor=white)
![C# 15](https://img.shields.io/badge/C%23-15-239120?logo=csharp&logoColor=white)
![Format](https://img.shields.io/badge/Format-Btrieve%20%7C%20Pascal-blue)
![Output](https://img.shields.io/badge/Output-UTF--8%20CSV-informational)
![License](https://img.shields.io/badge/License-MIT-green)

A C# 15 / .NET 11 CLI utility for extracting and exporting legacy Pascal and Btrieve database records (`customer`, `invoice`, `detail`) to UTF-8 CSV, including offset probing and layout sanity checks.

Built on hands-on experience reverse-engineering and migrating legacy binary data formats, this repository provides a clean, deterministic pipeline for reading fixed-size binary records and converting them into standard CSV files.

## Overview

Legacy Pascal/Delphi and Btrieve applications store fixed-size binary records with compiler-specific representations such as `ShortString`, `Real48`, `ByteBool`, and byte flag arrays. Across application versions, branches, or data files, record sizes, page/header offsets, and field alignments can vary.

This tool provides a modular workflow to:
1. Export non-empty database records to UTF-8 CSV (`ExportToCsv`) with `_SlotIndex` and `_FileOffset` metadata columns.
2. Run heuristic sanity checks (`--check`) across non-empty record slots to catch misaligned offsets or unexpected types before exporting.
3. Probe candidate starting offsets (`--probe`) across a byte range to locate where readable text fields begin.
4. Refine record sizes, start offsets, and field schemas incrementally against target database files.

## Project Structure

```text
legacy-btrieve-db-csv-exporter/
├── .github/
│   └── workflows/
│       └── ci.yml
├── BtvExporter.Tests/
│   ├── BtvExporter.Tests.csproj
│   ├── BinaryFieldDecoderTests.cs
│   └── CsvRecordExporterTests.cs
├── Decoding/
│   └── BinaryFieldDecoder.cs
├── Diagnostics/
│   └── LayoutDiagnostics.cs
├── Export/
│   └── CsvRecordExporter.cs
├── Models/
│   └── SchemaModels.cs
├── Schemas/
│   ├── CustomerRecord.pas
│   ├── DetailRecord.pas
│   └── InvoiceRecord.pas
├── BtvExporter.csproj
├── Program.cs
└── README.md
```

* `BtvExporter.csproj` — console application targeting `net11.0` with C# 15 (`<LangVersion>15</LangVersion>`), exposing internal types to `BtvExporter.Tests` via `InternalsVisibleTo` and excluding `BtvExporter.Tests/**` from default main-project compilation.
* `Program.cs` — CLI entry point and argument parsing for CSV export, `--check`, and `--probe` modes.
* `Models/SchemaModels.cs` — defines `FieldKind`, `FieldSpec`, `TableSpec`, and `TableSchemas.ByName` for `customer`, `invoice`, and `detail`.
* `Decoding/BinaryFieldDecoder.cs` — decodes `ShortString`, `FixedAscii`, `Int32`, `Int16`, `UInt16`, `Byte`, `ByteBool`, `Real48`, and `ByteArrayHex`, skips empty/filler slots, and evaluates field sanity heuristics.
* `Diagnostics/LayoutDiagnostics.cs` — implements `--check` (per-field suspect rate report) and `--probe` (offset scan with readable string previews).
* `Export/CsvRecordExporter.cs` — writes UTF-8 CSV output with BOM and proper field escaping.
* `Schemas/` — reference Pascal record declarations (`CustomerRecord.pas`, `InvoiceRecord.pas`, `DetailRecord.pas`) used when aligning field offsets and lengths.
* `BtvExporter.Tests/` — `xUnit` unit test suite (`BinaryFieldDecoderTests.cs`, `CsvRecordExporterTests.cs`) targeting `net11.0` / C# 15.
* `.github/workflows/ci.yml` — GitHub Actions CI pipeline running dependency restore, `Release` build, and unit tests.

## Supported Field Types

* `ShortString` — 1-byte length prefix followed by character bytes (clamped to available field length), decoded with legacy encoding (CP437 by default, fallback to Latin-1) and trimmed of trailing nulls and spaces.
* `FixedAscii` — fixed-length character slice decoded with the legacy code page and trimmed of trailing nulls and spaces.
* `Int32`, `Int16`, `UInt16`, `Byte` — little-endian integer values.
* `ByteBool` — single-byte boolean (`!= 0` maps to `true`; values `> 1` are flagged as suspicious during `--check`).
* `Real48` — 6-byte Borland/Turbo Pascal floating-point format (biased exponent in byte 0, sign bit in byte 5, and 40-bit mantissa with implicit leading bit).
* `ByteArrayHex` — raw byte block rendered as uppercase hexadecimal (useful for inspecting flag arrays such as `flag[1..20]`).

## Usage

### 1. Export Records to CSV

Exports non-empty records to a UTF-8 CSV file with BOM, including `_SlotIndex` and `_FileOffset`:

```bash
dotnet run -- detail "path\to\detail.btv" ".\out\detail.csv" [recordSize] [startOffset]
```

### 2. Check Layout Sanity (`--check`)

Scans non-empty slots and reports suspicious field ratios (out-of-range `ShortString` lengths, control characters in text, or out-of-range `Real48` exponent bytes):

```bash
dotnet run -- invoice "path\to\invoice.btv" --check [recordSize] [startOffset]
```

### 3. Probe Candidate Start Offsets (`--probe`)

Scans `[startOffset..maxProbeOffset]` and highlights offsets where string fields decode cleanly:

```bash
dotnet run -- customer "path\to\customer.btv" --probe [recordSize] [startOffset] [maxProbeOffset]
```

Example scanning the first 8,192 bytes with a 550-byte record size:

```bash
dotnet run -- customer "path\to\customer.btv" --probe 550 0 8192
```

### 4. Build & Run Unit Tests

```bash
dotnet restore ./BtvExporter.Tests/BtvExporter.Tests.csproj
dotnet build ./BtvExporter.Tests/BtvExporter.Tests.csproj -c Release --no-restore
dotnet test ./BtvExporter.Tests/BtvExporter.Tests.csproj -c Release --no-build
```

## Working With Legacy Database Files

When adapting the schemas to specific data files or versions:
* Pass `recordSize` and `startOffset` directly on the CLI to align the record frame without recompiling.
* Update field offsets, lengths, and `FieldKind` entries in `Models/SchemaModels.cs` using `--check` diagnostics and the reference `.pas` declarations in `Schemas/`.
* Keep local binary files, dumps, and generated CSV outputs ignored via `.gitignore`.

## References & Further Reading

* [.NET Documentation](https://learn.microsoft.com/en-us/dotnet/) — .NET SDK, CLI (`dotnet run`), and C# language reference.
* [Actian Zen / Btrieve Documentation](https://docs.actian.com/zen/) — Btrieve file concepts, record management, and status codes.
* [Free Pascal / Turbo Pascal Type Reference](https://www.freepascal.org/docs-html/ref/ref.html) — Pascal data types including `ShortString`, `ByteBool`, and floating-point representations.
