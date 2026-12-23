---
title: SwairM5 Kyocera ECOSYS M6635cidn 列印（IPP / 紙匣）
scope: machines/swairM5
status: active
created: 2026-09-29
updated: 2026-12-23
---

# Kyocera ECOSYS M6635cidn 列印

- **每份先核對再送印。** 列出檔名、頁數、單／雙面、黑白／彩色等設定，等使用者明確同意該份。後來找到的教材、考古題或自製附件不算原印件。
- SwairM5 CUPS 佇列 `Kyocera_ECOSYS_M6635cidn` 使用 AirPrint，印表機 `ipp://192.168.1.100:631/ipp/print`（也支援 IPPS）。先查本機是否直接可達。需 VPN 時用原生 [DVLab IKEv2](dvlab-ikev2-shortcuts.md)，以 `route -n get 192.168.1.100` 查預期介面；用 `Get-Printer-Attributes` 確認型號和 UUID。
- AirPrint PPD 的 `InputSlot` 可為空指令，`lp -o InputSlot=…` 不保證設備收到指定紙匣。需要精確紙匣時，用 IPP `Validate-Job` 再 `Print-Job`，指定 `media-col.media-source=tray-2` 或實際裝紙匣，以及 A4 `media-size`（21000×29700，單位 1/100 mm）。MP tray 錯誤會令裝置 stopped；先清除卡住工作並確定是否需要另送，避免雙印。
- 送印前用 `ipptool` 的 `Get-Printer-Attributes` 查 `media-col-ready`，它列出有紙的紙匣和尺寸，`media-source` 就填那個值。其他紙匣空著時會有 `media-empty-report`／`media-needed-warning`，不影響指定到有紙紙匣的工作，不要因此重送。
- 明確指定 `print-color-mode=monochrome` 或 `color`；雙面長邊用 `sides=two-sided-long-edge`，原尺寸用 `print-scaling=none`。CUPS 可另用 `Duplex=DuplexNoTumble`／`ColorModel=Gray`／`PageSize=A4`，仍不依賴 PPD 的 InputSlot。DOCX 需先用 Word 匯出 PDF 並查實際頁數。
- 用印表機 `Get-Job-Attributes` 查 `job-state=completed`、`job-completed-successfully` 與 `job-impressions-completed` 是否等於文件頁數乘份數。CUPS accepted／completed 與 HTTP 成功都不證明出紙；sandbox 無法查 IPP 時回報證據限制，不重送來測。和舊卡件分開核對本次 job ID。
