# PaddleOCR_CS Production Hardening Design

## Goal

Turn the current machine-specific WinForms snapshot into a reproducible,
testable desktop application while preserving the existing camera OCR and
laser-coordinate workflow.

## Chosen Approach

Extract deterministic policy and data-contract logic into a dependency-free
`Core` source set that is compiled by both the WinForms application and a
cross-platform test project. Keep hardware-specific code in the existing
WinForms project and make missing SDK/model dependencies fail with actionable
messages.

Alternatives considered:

1. Rewrite the application as a new .NET 8 solution. This provides modern
   tooling but discards the existing WinForms and vendor-SDK integration.
2. Keep all logic in the current project and test through the UI. This has the
   smallest file movement but cannot be verified in a clean headless
   environment.
3. Extract only deterministic policies and use adapter classes around the
   camera, OCR, database, and UI. This preserves deployment compatibility and
   makes the highest-risk logic testable. This is the selected approach.

## Architecture

- `Core/`: dependency-free C# logic for parameter defaults, template-match
  validation, OCR result evaluation, resize calculations, path resolution, and
  latest-frame buffering.
- `CV_app.csproj`: WinForms, Emgu CV, ONNX OCR, and Galaxy camera adapter.
- `tests/CV_app.Core.Tests/`: .NET 8 test runner that links the same `Core`
  source files without compiling WinForms or hardware adapters.
- `ZDatabase`: the only SQLite boundary. It validates identifiers, uses
  parameterized values, serializes access, and ensures required configuration
  rows exist.
- `Camera`: the acquisition callback only copies the newest frame and hands it
  to a dedicated worker. OCR, QR, UI rendering, and image persistence run on
  that worker.

## Data Flow

1. Application starts and creates `app.cfg` if needed.
2. Database migration ensures every required parameter exists.
3. Parameters loads local model paths and validates the OCR/QR/template assets.
4. Camera callback copies one frame into a single-slot latest-frame buffer.
5. Processing worker takes the latest frame, validates and matches the
   template, crops OCR input, recognizes text, optionally decodes QR codes,
   evaluates OK/NG, renders diagnostics, updates UI through `BeginInvoke`, and
   saves the frame when configured.
6. Every temporary `Mat`, `Bitmap`, stream, command, reader, and timer is
   disposed deterministically.

## Error Handling

- Missing files and invalid numeric configuration produce explicit messages
  rather than invisible console output.
- Low template confidence, invalid ROI, unavailable OCR, and missing QR models
  produce a visible NG/error state without terminating acquisition.
- Database failures are surfaced to the caller instead of silently returning
  `false`.
- Camera-disconnected edits return without dereferencing the vendor SDK.
- SQL identifiers are restricted to letters, digits, and underscores; values
  always use parameters.

## Verification

- Core tests cover defaults, ROI validation, match thresholds, OCR
  normalization, resize math, path resolution, and latest-frame semantics.
- A repository contract test verifies that required configuration keys are
  represented in runtime defaults.
- `dotnet test` must pass on the installed .NET 8 SDK.
- A full WinForms build requires Windows, the Galaxy SDK, OcrLib, Emgu CV
  packages, and model files. The repository documents these prerequisites and
  fails early with a clear message.

## License Scope

The project owner must select the application license. This implementation
adds `THIRD_PARTY_NOTICES.md` and a release checklist but does not assign a
license on the owner's behalf.
