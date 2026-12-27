---
title: "本機快速分出動漫圖片：雙模型與 ONNX Runtime 退出崩潰"
scope: domains/media
status: active
updated: 2026-12-28
tags: [onnxruntime, image-classification, anime, telemetry]
---

- **模型。** [deepghs/anime_classification](https://huggingface.co/deepghs/anime_classification) 的輕量模型約 17 MB，在一台 Mac 上約每秒 20 張，圖片不必外傳。
- **只做「動漫／實拍」二分類會誤判。** 表格與 QR code 截圖會被判成動漫。再加一個輕量模型排除文件截圖，兩者都通過才自動歸類，其餘留人工看。人工決議要綁來源 SHA256。
- **結果已存好，程序卻在結束時崩潰，拖停後面的流程。** 原因是 ONNX Runtime 的遙測背景執行緒。依[官方 Privacy 文件](https://github.com/microsoft/onnxruntime/blob/main/docs/Privacy.md)停用遙測後，後續批次都正常退出。遇到時先確認結果檔完整，不必重跑分類。
