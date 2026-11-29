# Third-Party Notices

本仓库分发 Galaxy SDK 运行库和自行构建的 `OcrLib.dll`，但不分发 OCR
模型。发布应用前必须逐项确认许可证、再分发权限和署名义务。

| Component | Use | Distribution note |
| --- | --- | --- |
| PaddleOCR | OCR model family and upstream algorithms | Apache-2.0 upstream project; verify the chosen model package and notices. |
| OcrLiteLib | OCR inference adapter | `OcrLib.dll` is built from GPLv2 source at revision `54a3df53af823f3bffdde9393d0c021b4f6d94cd`; source and license are in `third_party/OcrLib`. |
| clipper_library 6.2.1 | Polygon clipping used by OCR post-processing | NuGet package notice must be included in the installer. |
| Emgu CV | .NET OpenCV wrapper | Open-source and commercial licensing differ; confirm the deployment license. |
| OpenCV | Computer vision runtime | Preserve the copyright and license notice for the selected version. |
| Galaxy GxIAPINET SDK | Industrial camera integration | Official SDK `V2.6.2611.9031` runtime DLLs are included with the vendor EULA and third-party license file in `third_party/GalaxySDK`. |
| WeChat QRCode models | QR detection and super resolution | Confirm model provenance and redistribution terms before shipping. |
| Microsoft.Data.Sqlite / SQLite | Local configuration database | Include SQLite and package notices in the installer. |
| Microsoft.ML.OnnxRuntime | OCR inference runtime | Include the runtime package notices in the installer. |

The repository owner must add a project-level `LICENSE` before publicly granting
rights to use, modify, or redistribute this application.
