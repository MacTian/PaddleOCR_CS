# Third-Party Notices

本仓库不分发下列第三方二进制或模型。发布应用前必须逐项确认许可证、再
分发权限和署名义务。

| Component | Use | Distribution note |
| --- | --- | --- |
| PaddleOCR | OCR model family and upstream algorithms | Apache-2.0 upstream project; verify the chosen model package and notices. |
| OcrLiteLib | OCR inference adapter | Obtain `OcrLib.dll` from its authorized source and preserve its license. |
| Emgu CV | .NET OpenCV wrapper | Open-source and commercial licensing differ; confirm the deployment license. |
| OpenCV | Computer vision runtime | Preserve the copyright and license notice for the selected version. |
| Galaxy GxIAPINET SDK | Industrial camera integration | Vendor SDK is not included; redistribute only under the vendor agreement. |
| WeChat QRCode models | QR detection and super resolution | Confirm model provenance and redistribution terms before shipping. |
| Microsoft.Data.Sqlite / SQLite | Local configuration database | Include SQLite and package notices in the installer. |
| Microsoft.ML.OnnxRuntime | OCR inference runtime | Include the runtime package notices in the installer. |

The repository owner must add a project-level `LICENSE` before publicly granting
rights to use, modify, or redistribute this application.
