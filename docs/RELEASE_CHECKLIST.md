# Release Checklist

## Ownership And Licenses

- [ ] Choose and commit the application `LICENSE`.
- [ ] Confirm Emgu CV open-source or commercial deployment rights.
- [ ] Review the bundled OcrLib GPLv2 source/license and choose a compatible application license.
- [ ] Review the bundled Galaxy SDK EULA and third-party notices.
- [ ] Record ONNX Runtime, SQLite, Emgu CV, and model licenses.
- [ ] Ship `THIRD_PARTY_NOTICES.md` and required license files.
- [ ] Confirm the installer may redistribute every native DLL.

## Build

- [ ] Build on a clean Windows machine with .NET Framework 4.7.2 Developer Pack.
- [ ] Verify bundled DLL hashes, or explicitly override `GX_SDK_DIR` and `OCR_LIB_DIR`.
- [ ] Run `dotnet test tests/CV_app.Core.Tests/CV_app.Core.Tests.csproj`.
- [ ] Build `Release|x64` and inspect warnings.
- [ ] Verify all NuGet runtime assets are copied for x64.

## Models

- [ ] Record SHA-256 for every model and dictionary file.
- [ ] Validate OCR detection, recognition, and classification models together.
- [ ] Validate QR model absence leaves `readqr=false` after restart.
- [ ] Validate `qrcontent` empty accepts any decoded QR and non-empty rejects mismatch.
- [ ] Validate camera ID, search ROI, OCR ROI, offsets, and match threshold.
- [ ] Verify an empty expected laser content produces NG, not false OK.
- [ ] Verify invalid parameter edits (threshold, blocksize, imagesave) are rejected.
- [ ] Verify saved NG images render Chinese diagnostics legibly.

## Hardware

- [ ] Run at least 8 hours of continuous acquisition without native memory growth.
- [ ] Confirm frame dropping stays within the production requirement.
- [ ] Disconnect and reconnect the camera repeatedly.
- [ ] Confirm output signal pulses only for configured NG gaps.
- [ ] Verify low-disk behavior stops image saving and logs the condition.

## Data And Recovery

- [ ] Start without `app.cfg` and verify automatic migration.
- [ ] Modify a parameter containing an apostrophe and restart the application.
- [ ] Confirm invalid ROI and low template score produce visible NG diagnostics.
- [ ] Confirm image history opens from the configured `imagespath` in order.
- [ ] Confirm log rotation occurs when `log.txt` exceeds the configured size.
- [ ] Back up and restore an existing production database from a copied file.
