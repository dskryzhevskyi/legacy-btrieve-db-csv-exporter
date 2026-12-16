# legacy-btrieve-db-csv-exporter

Proof-of-concept binary table parser and CSV exporter for legacy Btrieve data files, built with **C# 15** and **.NET 11**.

## Scope & Current Status

- **Binary decoding (`BinaryFieldDecoder`)**: decodes primitive/legacy field representations (such as Borland `Real48`, length-prefixed `ShortString`, single-byte booleans) and filters empty/filler slots (`0x00` / `0xFF`).
- **CSV export (`CsvRecordExporter`)**: exports non-empty records with slot index, file offset, and RFC-style quoting/escaping.
- **Unit tests (`BtvExporter.Tests`)**: `xUnit` test suite covering core decoding and export behavior.
- **CI (`.github/workflows/ci.yml`)**: restores dependencies, builds in `Release`, and runs `dotnet test` on `main`.

> Table layouts and offset mappings are experimental/placeholder until verified against real data files.

## Build & Test

```bash
dotnet restore ./BtvExporter.Tests/BtvExporter.Tests.csproj
dotnet build ./BtvExporter.Tests/BtvExporter.Tests.csproj -c Release --no-restore
dotnet test ./BtvExporter.Tests/BtvExporter.Tests.csproj -c Release --no-build
```

## Repository Layout

- `BtvExporter.csproj` — main console project targeting `net11.0` / C# 15 (`InternalsVisibleTo` enabled for tests).
- `BtvExporter.Tests/` — `xUnit` unit tests.
- `.github/workflows/ci.yml` — GitHub Actions CI pipeline.
