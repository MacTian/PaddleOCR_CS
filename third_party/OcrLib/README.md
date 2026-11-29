# OcrLib

`OcrLib.dll` is a deterministic x64 .NET Framework 4.7.2 build of the
`OcrLiteLib` sources from:

- Upstream: https://github.com/DayBreak-u/chineseocr_lite
- Revision: `54a3df53af823f3bffdde9393d0c021b4f6d94cd`
- Source path:
  `dotnet_projects/OcrLiteOnnxCs/OcrLiteLib`
- Upstream license: GNU General Public License v2.0, preserved in `LICENSE`

The project was adjusted to use the same dependency versions as the
application:

- Emgu CV `4.5.4.4788`
- Microsoft.ML.OnnxRuntime `1.10.0`
- clipper_library `6.2.1`

One compatibility overload was added to `OcrLite.cs`:
`DetectAndRecognize(Mat, ...)`. It converts a grayscale or BGR in-memory
image to the RGB input expected by the upstream detector, performs the same
padding, scaling, detection and recognition flow, and disposes its temporary
mats. No recognition algorithm was changed.

Rebuild:

```bash
dotnet build third_party/OcrLib/OcrLib.csproj -c Release
```

The build target copies `OcrLib.dll` and `OcrLib.pdb` into `lib/`.

| File | SHA-256 |
| --- | --- |
| `lib/OcrLib.dll` | `04067f8e71ca805b9474c04b3331294f681982262943c1a5b54bb2985dca0d69` |
| `lib/OcrLib.pdb` | `2e9d975e745b6082b0579b98a680c3fd4d49e682731910f001dbad8219aedd8a` |
