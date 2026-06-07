# PaddleOCR_CS

基于 PaddleOCR 的工业视觉识别桌面应用，C# WinForms 实现。

## 功能

- **OCR 文字识别** — 集成 PaddleOCR（ONNX Runtime），支持工业场景下的文字检测与识别
- **二维码识别** — 基于 WeChat QR Code 检测器，支持条码/二维码读取
- **工业相机集成** — 对接大华/Galaxy 系列工业相机（GxIAPINET SDK）
- **图像处理** — Emgu.CV 实现图像预处理、ROI 区域提取、特征标注
- **激光打标坐标计算** — 根据视觉坐标与激光坐标映射，自动计算打标位置
- **数据库管理** — SQLite 存储参数配置与识别记录

## 技术栈

| 组件 | 技术 |
|------|------|
| 框架 | .NET Framework 4.7.2, WinForms |
| OCR 引擎 | PaddleOCR (OcrLiteLib, ONNX Runtime 1.10) |
| 图像处理 | Emgu.CV 4.5.4 |
| 相机 SDK | GxIAPINET（大华工业相机） |
| 数据库 | SQLite |
| 二维码 | WeChat QR Code Detector |

## 项目结构

```
├── Main.cs              # 主窗体
├── Camera.cs            # 工业相机控制
├── ReadOCR.cs           # OCR 文字识别
├── ReadQR.cs            # 二维码识别
├── ImageProcess.cs      # 图像处理
├── Database.cs          # 数据库操作
├── Parameters.cs        # 参数管理
├── Setting.cs           # 设置界面
├── ImageView.cs         # 图像查看器
├── GlobalVar.cs         # 全局变量
├── GxBitmap.cs          # 相机图像转换
└── DiskSpace.cs         # 磁盘空间监控
```

## 环境要求

- Windows 10/11 x64
- Visual Studio 2019+
- .NET Framework 4.7.2
- 大华/Galaxy 工业相机及 SDK（如使用相机功能）

## 构建

```bash
# 克隆仓库
git clone https://github.com/MacTian/PaddleOCR_CS.git

# 用 Visual Studio 打开解决方案
# 还原 NuGet 包后编译
```
