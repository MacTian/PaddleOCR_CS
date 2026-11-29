# PaddleOCR_CS Production Hardening Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Make the WinForms OCR application reproducible, resilient, testable, and safe for continuous camera operation.

**Architecture:** Keep hardware adapters in the existing WinForms project. Add a dependency-free `Core` source set shared with a .NET 8 xUnit test project. Replace the synchronous camera callback processing with a single-slot latest-frame worker and deterministic disposal.

**Tech Stack:** C# 7.3-compatible core code, .NET Framework 4.7.2 WinForms, .NET 8 xUnit, Emgu CV, OcrLiteLib, Galaxy GxIAPINET.

---

### Task 1: Core Policies And Defaults

**Files:**
- Create: `Core/AppParameterDefaults.cs`
- Create: `Core/TemplateMatchPolicy.cs`
- Create: `Core/OcrResultEvaluator.cs`
- Create: `Core/ImageResizeCalculator.cs`
- Create: `Core/PathResolver.cs`
- Create: `Core/LatestFrameBuffer.cs`
- Create: `tests/CV_app.Core.Tests/CV_app.Core.Tests.csproj`
- Create: `tests/CV_app.Core.Tests/AppParameterDefaultsTests.cs`
- Create: `tests/CV_app.Core.Tests/TemplateMatchPolicyTests.cs`
- Create: `tests/CV_app.Core.Tests/OcrResultEvaluatorTests.cs`
- Create: `tests/CV_app.Core.Tests/ImageResizeCalculatorTests.cs`
- Create: `tests/CV_app.Core.Tests/PathResolverTests.cs`
- Create: `tests/CV_app.Core.Tests/LatestFrameBufferTests.cs`

- [x] Write failing tests for all required defaults, full-frame fallback, ROI rejection, match threshold, empty expected OCR, integer resize, relative image paths, and latest-only buffering.
- [x] Run `/home/mac/.dotnet/dotnet test tests/CV_app.Core.Tests/CV_app.Core.Tests.csproj -v minimal` and confirm the tests fail because the core types do not exist.
- [x] Implement C# 7.3-compatible core types with no WinForms or Emgu references.
- [x] Re-run the test command and confirm all core tests pass.

### Task 2: Database Contract And Persistence

**Files:**
- Modify: `ZDatabase.cs`
- Modify: `Database.cs`
- Modify: `IParam.cs`
- Modify: `GlobalVar.cs`
- Create: `AppLogger.cs`

- [x] Add tests that assert the required parameter catalog covers every runtime key.
- [x] Add a conditional test that exercises SQLite migrations when `Microsoft.Data.Sqlite` is available.
- [x] Replace `System.Data.SQLite` with `Microsoft.Data.Sqlite`, validate identifiers, parameterize values, and serialize connection access.
- [x] Ensure missing parameters are inserted with defaults and loaded parameters do not rewrite the database during hydration.
- [x] Replace `Tool.Log` with a local `AppLogger` and return errors instead of swallowing update failures.

### Task 3: Initialization And OCR Adapters

**Files:**
- Modify: `Parameters.cs`
- Modify: `ReadOCR.cs`
- Modify: `ReadQR.cs`
- Modify: `ImageProcess.cs`

- [x] Write failing tests for resize behavior and match policies before changing adapters.
- [x] Initialize local model paths before model loading, validate `keysPath`, and return detailed initialization errors.
- [x] Use `TemplateMatchPolicy` and reject low-confidence matches.
- [x] Dispose temporary mats and structuring elements.
- [x] Guard OCR/QR null states and return structured failures.

### Task 4: Camera Worker And Frame Lifecycle

**Files:**
- Modify: `Camera.cs`
- Modify: `Main.cs`
- Modify: `GxBitmap.cs`

- [x] Write failing tests for latest-frame replacement and disposal.
- [x] Move processing out of `__CaptureCallbackPro` into a dedicated worker consuming `LatestFrameBuffer<Mat>`.
- [x] Copy camera frames before publishing, dispose replaced/dropped frames, and expose `GetCurrentFrame()` clones for calibration tools.
- [x] Make camera ID configurable and return `false` unless the requested device actually opens.
- [x] Stop and join the worker during disconnect and application exit.

### Task 5: UI Safety And Image History

**Files:**
- Modify: `Main.cs`
- Modify: `Setting.cs`
- Modify: `Setting.Designer.cs`
- Modify: `ImageView.cs`
- Modify: `DiskSpace.cs`

- [x] Guard every camera action when disconnected or releasing.
- [x] Make setting-form close non-throwing when the camera is unavailable.
- [x] Parse numeric camera settings without crashing on partial input.
- [x] Use configured image paths for saving and viewing.
- [x] Resolve disk checks from the configured path and stop saving when space is below the threshold.

### Task 6: Build Reproducibility And Documentation

**Files:**
- Modify: `CV_app.csproj`
- Modify: `README.md`
- Modify: `.gitignore`
- Create: `Models/README.md`
- Create: `THIRD_PARTY_NOTICES.md`
- Create: `docs/RELEASE_CHECKLIST.md`
- Remove: `app.cfg`

- [x] Replace absolute reference paths with MSBuild properties and conditional existence checks.
- [x] Remove `Tool.dll` and `OperateIniFile.dll` dependencies.
- [x] Document required Galaxy SDK, OcrLib, Emgu packages, model files, platform, and exact build command.
- [x] Stop committing the live SQLite database and document automatic creation/migration.
- [x] Add third-party notices and release checks without choosing a project license.

### Task 7: Final Verification

**Files:**
- Verify: all modified files

- [x] Run `/home/mac/.dotnet/dotnet test tests/CV_app.Core.Tests/CV_app.Core.Tests.csproj -v minimal` and require zero failures.
- [x] Run a read-only repository contract check for remaining absolute developer paths and hard-coded `D:\` storage paths.
- [x] Run `git diff --check`.
- [x] Report Windows-only build and hardware verification as remaining external requirements unless those dependencies are present.
