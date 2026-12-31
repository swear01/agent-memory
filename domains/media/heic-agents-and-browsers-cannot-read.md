---
title: "HEIC 圖片打不開：coding agent 與 Chrome 都不支援，要先轉 JPEG"
scope: domains/media
status: active
updated: 2026-12-31
tags: [HEIC, agent, Chrome, JPEG]
---

HEIC 顯示失敗時，把「agent 讀圖」和「網頁顯示」分開查，兩邊原因各自獨立。

## Agent 讀圖

- Claude Code 的 Read：`This tool cannot read binary files. The file appears to be a binary .heic file.`
- Codex 的 `view_image`：`unable to process image: invalid or unsupported image data`；用 `-i` 附 HEIC 不會報錯，但模型看不到圖。

先轉檔再讀，方向會照 EXIF 轉正：

```bash
uv run --with pillow --with pillow-heif python -c "
import sys, pillow_heif; from PIL import Image, ImageOps
pillow_heif.register_heif_opener()
ImageOps.exif_transpose(Image.open(sys.argv[1])).convert('RGB').save(sys.argv[2], quality=92)" in.heic out.jpg
```

## 網頁顯示

- Chromium 的 `<img>` 不能解 HEIC，把 MIME 標對也沒用；Safari 可以。
- 網頁可在 `<img>` 觸發 error 後，用 `heic-to`（libheif）轉成 JPEG。解碼器約 3 MB，要動態載入，並排除在 PWA precache 之外。它是 LGPL，發布時要附授權條文和出處。
- 瀏覽器給 HEIC 的 `File.type` 可能是空的或 `application/octet-stream`，要改看副檔名或檔頭的 `ftyp` brand。`mif1` 也用於 AVIF，要再看 compatible brands。
- Vitest 的 `vi.mock` 碰到同時多個 `import()` 時，可能載入真的模組；測試要逐一觸發。
