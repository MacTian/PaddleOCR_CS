# Models

本目录不提交模型和现场模板。运行时至少准备：

```text
Models/
  ch_PP-OCRv2_det_infer.onnx
  ch_PP-OCRv2_rec_infer.onnx
  ch_ppocr_mobile_v2.0_cls_infer.onnx
  ppocr_keys_v1.txt
  Pattern1.bmp
```

启用二维码时还需要：

```text
Models/
  detect.prototxt
  detect.caffemodel
  sr.prototxt
  sr.caffemodel
```

上述文件放在可执行程序同级的 `Models/` 目录（例如
`bin/x64/Release/Models/`）。`app.cfg` 中的模型路径默认指向该目录；若路径
失效，启动时会回退到本地默认路径并报告缺失文件。

## 模型来源与导出

- OCR 检测/识别/方向分类模型来自 PaddleOCR 官方模型，使用 `paddle2onnx`
  导出为 ONNX；`OcrLib` 使用的输入节点名为检测 `input0`、识别和方向分类
  `input`，升级模型时需确认节点名与输入尺寸兼容。
- `ppocr_keys_v1.txt` 必须与识别模型的输出类别数一致。
- 二维码 `detect.prototxt`/`detect.caffemodel` 与 `sr.prototxt`/`sr.caffemodel`
  来自 OpenCV WeChat QRCode 模型，需在离线样本上验证检测效果。
- `Pattern1.bmp` 由现场操作员在“参数设置”中框选特征后生成，是模板匹配的
  唯一模板来源。
- 升级模型前先记录 SHA-256（PowerShell：`Get-FileHash <file> -Algorithm SHA256`），
  并在离线样本集上重新验证识别率和误判率。模型文件不提交到仓库。
