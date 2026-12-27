---
title: "重壓 PDF／PPTX 內嵌影像：不降採樣，用 HEIC 結果當等值品質的門檻"
scope: domains/media
status: active
updated: 2026-12-28
---

# 重壓 PDF／PPTX 內嵌影像

- 從原始來源處理，避免對有損中間檔反覆轉碼。保留解析度、日期、EXIF／ICC、HDR、透明度。
- **找 JPEG／JPEG2000 的等值品質。** 可用同一張圖的 HEIC 結果當 reference 比 PSNR。曾用的門檻是不比 reference 低超過 0.25 dB、最低 32 dB，且不再降採樣。這只是單一流程的校準，不代表跨編碼器的感知品質相同，換工具要重做。

私人細節：用 `qmd.sh --private` 搜尋「影像 重壓 偏好」。
