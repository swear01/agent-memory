---
title: Claude 桌面版內建瀏覽器上傳本機檔案：Discord 回 0 files、手機核准、沒有 file_upload 時
scope: tools/claude-desktop
tool: Claude desktop app built-in browser
status: active
confidence: high
created: 2026-11-21
updated: 2026-12-28
tags:
  - claude-desktop
  - built-in-browser
  - file-upload
  - remote-control
  - discord
  - messenger
---

# 內建瀏覽器上傳本機檔案

搜尋關鍵字：內建瀏覽器上傳檔案、附件、Discord 傳檔、Messenger 傳 PDF、file input、ERR_BLOCKED_BY_CLIENT、nobody answered there in time。

- 用 `mcp__Claude_Browser__find` 取得 file input 的 `ref`，再用 `mcp__Claude_Browser__file_upload` 傳 `origin`、`ref`、`paths`。不要點附件按鈕，那會開 agent 操作不到的原生選檔視窗。
- Discord 會回 `the input now holds 0 files`，這不是失敗：網站已把檔案收進待送附件。截圖確認附件都在，再送出。
- `This needs approval in the Claude app on their computer, and nobody answered there in time (not a refusal)`：使用者正用 Remote Control，核准卡片沒人按。不要繞過；說明要核准什麼，等回覆再重試。使用者可在電腦的 Claude app 允許手機核准這類卡片，之後不必回到電腦前。

## 沒有 file_upload 時

`window.open` 轉送和從網頁 `fetch` 本機伺服器（`ERR_BLOCKED_BY_CLIENT`）都不通，不要再試。把檔案放進 macOS 剪貼簿，請使用者在自己的瀏覽器按 Cmd+V：

```bash
F="<absolute path to file>"
osascript -l JavaScript -e "ObjC.import('AppKit'); var pb=\$.NSPasteboard.generalPasteboard; pb.clearContents; pb.writeObjects(\$([\$.NSURL.fileURLWithPath('$F')]))"
```

`set the clipboard to (POSIX file ...)` 只放 `furl`，瀏覽器不一定當附件；`writeObjects` 才可靠。
