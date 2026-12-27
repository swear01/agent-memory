---
title: "網路印表機列印：指定紙匣沒生效、缺紙警告、避免重印"
scope: tools/documents
status: active
updated: 2026-12-28
tags: [IPP, CUPS, AirPrint, Kyocera, ipptool, media-source]
---

# 網路印表機列印：指定紙匣沒生效、缺紙警告、避免重印

實測機型：Kyocera ECOSYS M6635cidn，macOS CUPS／AirPrint。

- **指定紙匣沒生效。** AirPrint PPD 的 `InputSlot` 可能是空指令，`lp -o InputSlot=…` 不保證印表機收到。改用 IPP：先 `Validate-Job` 再 `Print-Job`，指定 `media-col.media-source=tray-2`（填實際有紙的紙匣）和 `media-size`（A4 為 21000×29700，單位 1/100 mm）。
- 送印前用 `ipptool` 的 `Get-Printer-Attributes` 查 `media-col-ready`，它列出有紙的紙匣和尺寸，`media-source` 就填那個值。順便核對型號與 UUID。
- 其他紙匣空著時會有 `media-empty-report`／`media-needed-warning`，不影響指定到有紙紙匣的工作，不要因此重送。
- MP tray 錯誤會讓裝置 stopped。先清除卡住的工作，再決定要不要重送，避免印兩份。
- 明確指定 `print-color-mode=monochrome` 或 `color`、雙面長邊 `sides=two-sided-long-edge`、原尺寸 `print-scaling=none`。CUPS 對應 `Duplex=DuplexNoTumble`、`ColorModel=Gray`、`PageSize=A4`。
- **確認印完：** 用 `Get-Job-Attributes` 向印表機查 `job-state=completed`，且 `job-impressions-completed` 等於頁數乘份數。CUPS 的 completed 不證明出紙；直接送的 IPP 工作也不會出現在本機佇列。查不到時不要用重送來測。
- 印表機要經 VPN 時，先用 `route -n get <printer-ip>` 確認走預期的介面。

私人細節：用 qmd.sh --private 搜尋「Kyocera 列印」
