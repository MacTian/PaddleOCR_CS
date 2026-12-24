# PaddleOCR_CS

基于 PaddleOCR 的工业视觉识别桌面应用，使用 C# WinForms 对接大恒/ Galaxy
工业相机、Emgu CV、OcrLiteLib 和 WeChat QR Code。

## 功能

- OCR 文字检测与识别
- 二维码检测与可选内容校验（WeChat QR Code）
- 大恒 Galaxy 工业相机采集
- ROI、模板匹配和图像预处理
- 激光打标坐标计算
- SQLite 参数持久化和识别记录

## 架构与稳定性

- 相机 SDK 回调只复制最新帧，模板匹配、OCR、二维码、UI 更新和存图由独立
  工作线程执行。处理不过来时会丢弃旧帧，而不是阻塞相机采集。
- OCR 引擎、二维码模型和模板切换使用同步保护，避免设置保存时回收正在使用
  的 native 对象；`OcrLite` 及推理中间 `Mat` 均按帧释放。
- 模板匹配同时校验搜索区域、OCR 区域和匹配置信度。低置信度会进入 NG，
  不会继续对任意位置执行 OCR。
- 计数、NG 计数和输出脉冲由线程安全的 Core 策略管理；二维码模型初始化失败
  会自动关闭 `readqr`，避免持续产生 NG。
- 参数编辑会校验阈值、枚举、奇偶和负数范围；`imagesave` 等列表参数保存候选值。
- 图像保存目录、磁盘空间检查和记录查看统一使用 `imagespath`；日志按大小轮转。
- SQLite 参数使用参数化写入，首次启动自动建表并补齐默认参数；旧版
  `app.cfg` 可以直接沿用并由程序迁移。

## 关键参数

| 参数 | 说明 |
| --- | --- |
| `cameraid` | 相机 User ID，默认 `CCD1` |
| `imagespath` | 图片根目录，可使用绝对路径或程序目录下的相对路径 |
| `imagesave` | `null`、`ng` 或 `all` |
| `mindiskfree` | 剩余磁盘空间低于该值（MB）时停止存图，默认 `1000` |
| `matchthreshold` | 模板匹配置信度，默认 `0.8` |
| `xstart/ystart/swidth/sheight` | 模板搜索区域；宽或高为 `0` 时搜索整幅图像 |
| `readqr` | 二维码识别开关，模型校验成功后才允许开启 |
| `qrcontent` | 二维码期望内容，留空表示只要求解码成功；非空时未匹配判 NG |

## 运行环境

- Windows 10/11 x64
- Visual Studio 2019 或更高版本
- .NET 8 SDK（`global.json` 要求 8.0.x，`rollForward: latestFeature`）
- .NET Framework 4.7.2 Developer Pack（CI 也使用 NuGet ReferenceAssemblies 提供引用程序集）
- Galaxy 工业相机驱动

## 外部依赖

仓库已经包含本次需要的两个托管 DLL：

```text
third_party/GalaxySDK/2.6.2611.9031/GxIAPINET.dll
third_party/GalaxySDK/2.6.2611.9031/GxIAPI.dll
third_party/OcrLib/lib/OcrLib.dll
```

`GxIAPINET.dll` 和 `GxIAPI.dll` 从大恒官方 Galaxy Windows SDK 提取，
来源、版本和 SHA-256 记录在
[third_party/GalaxySDK/2.6.2611.9031/NOTICE.md](third_party/GalaxySDK/2.6.2611.9031/NOTICE.md)。
`OcrLib.dll` 由 GPLv2 上游源码构建，构建工程、源码和许可证位于
[third_party/OcrLib](third_party/OcrLib)。

如需替换为厂商更新版本，可以通过环境变量覆盖：

```powershell
$env:GX_SDK_DIR = "C:\vendor\galaxy-sdk"
$env:OCR_LIB_DIR = "C:\vendor\ocrlib"
```

相机驱动仍需在工控机上安装。模型文件不随仓库分发，放置规则见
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

主项目为 SDK 风格 `net472` 工程，CI 会在 `windows-latest` 上执行
`dotnet msbuild` 构建；在安装 .NET 8 SDK 的 Linux/WSL 环境也可用
`dotnet msbuild CV_app.csproj /t:Build /p:Configuration=Release /p:Platform=x64`
做编译检查。

未设置环境变量时，构建自动使用 `third_party` 中的已校验依赖。缺少 DLL
时仍会给出明确错误，不再依赖开发者电脑上的绝对路径。

重新构建 `OcrLib.dll`：

```bash
dotnet build third_party/OcrLib/OcrLib.csproj -c Release
```

## 发布

仓库目前不包含安装包工程，按以下方式交付：

1. 以 `Release|x64` 构建，取 `bin/x64/Release/` 目录。
2. 将模型和现场模板放入同级 `Models/` 目录；保留 `GxIAPI.dll`、
   `GxIAPINET.dll`、`OcrLib.dll` 及 Emgu/ONNX Runtime/SQLite 原生依赖。
3. 在工控机安装 Galaxy 相机驱动，按
   [docs/RELEASE_CHECKLIST.md](docs/RELEASE_CHECKLIST.md) 完成现场验收。

## 测试

跨平台核心测试不需要相机或 OCR 模型：

```bash
dotnet test tests/CV_app.Core.Tests/CV_app.Core.Tests.csproj
```

完整 WinForms 构建和相机端联调必须在 Windows 工控机上执行。发布前请按
[docs/RELEASE_CHECKLIST.md](docs/RELEASE_CHECKLIST.md) 验收。

## 许可证

项目许可证尚未由仓库所有者确定。`OcrLib.dll` 使用 GPLv2，发布组合应用
前必须确认应用整体许可能够满足 GPLv2。完整第三方条款见
[THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md)。
