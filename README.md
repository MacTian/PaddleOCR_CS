# PaddleOCR_CS

基于 PaddleOCR 的工业视觉识别桌面应用，使用 C# WinForms 对接大恒/ Galaxy
工业相机、Emgu CV、OcrLiteLib 和 WeChat QR Code。

## 功能

- OCR 文字检测与识别
- 二维码/条码检测
- 大恒 Galaxy 工业相机采集
- ROI、模板匹配和图像预处理
- 激光打标坐标计算
- SQLite 参数持久化和识别记录

## 运行环境

- Windows 10/11 x64
- Visual Studio 2019 或更高版本
- .NET Framework 4.7.2 Developer Pack
- Galaxy 工业相机驱动和 `GxIAPINET.dll`
- 与目标平台匹配的 `OcrLib.dll`

## 外部依赖

仓库不包含厂商 SDK、OCR 动态库和模型文件。构建前设置：

```powershell
$env:GX_SDK_DIR = "C:\third_party\galaxy\sdk"
$env:OCR_LIB_DIR = "C:\third_party\ocrlib"
```

目录要求：

```text
%GX_SDK_DIR%\GxIAPINET.dll
%OCR_LIB_DIR%\OcrLib.dll
```

SDK 所需的 native DLL 仍须由安装程序或部署目录提供。模型文件放置规则见
[Models/README.md](Models/README.md)。

## 数据库

首次运行会在程序目录创建 `app.cfg`。应用会自动创建 `app_ccd` 表，并补齐
所有必需参数。`app.cfg`、日志和现场图片不会提交到仓库。

## 构建

```powershell
msbuild CV_app.sln /t:Restore /p:Configuration=Release /p:Platform=x64 `
  /p:GalaxySdkDir="$env:GX_SDK_DIR" /p:OcrLibDir="$env:OCR_LIB_DIR"
msbuild CV_app.sln /t:Build /p:Configuration=Release /p:Platform=x64 `
  /p:GalaxySdkDir="$env:GX_SDK_DIR" /p:OcrLibDir="$env:OCR_LIB_DIR"
```

缺少 `GxIAPINET.dll` 或 `OcrLib.dll` 时构建会直接给出明确错误，不再依赖
开发者电脑上的绝对路径。

## 测试

跨平台核心测试不需要相机或 OCR 模型：

```bash
dotnet test tests/CV_app.Core.Tests/CV_app.Core.Tests.csproj
```

完整 WinForms 构建和相机端联调必须在 Windows 工控机上执行。发布前请按
[docs/RELEASE_CHECKLIST.md](docs/RELEASE_CHECKLIST.md) 验收。

## 许可证

项目许可证尚未由仓库所有者确定。第三方组件条款见
[THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md)。
