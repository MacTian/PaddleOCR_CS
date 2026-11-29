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

OCR 模型必须来自受信任的 PaddleOCR 导出流程，并与 `OcrLib` 支持的输入
格式一致。二维码模型来自部署环境确认过的 OpenCV WeChat QRCode 模型。
`Pattern1.bmp` 由现场操作员通过“参数设置”生成。

模型和模板都有版本与来源要求。升级前应记录 SHA-256，并在离线样本集上
重新验证识别率和误判率。
