---
title: "Skillshare audit 報警：改寫上游 skill 後 content-tampered，以及路徑旁省略號誤判成 data-exfiltration"
scope: tools/skillshare
status: active
updated: 2026-12-28
tags: [skillshare, audit, metadata, content-tampered, data-exfiltration]
---

## `content-tampered`：把上游安裝的 skill 改成自行維護

Skillshare v0.20.25 的 `<skillshare-source>/.metadata.json` 保存已安裝 skill 的來源與內容雜湊。大幅改寫某個 skill 後，舊紀錄仍指向上游，audit 會報警，一般 `update` 也會重新安裝上游內容，蓋掉你的版本。

只改 `SKILL.md` 或 frontmatter 不會移除這筆追蹤。決定自行維護後，從 `.metadata.json` 移除 `entries.<skill 名稱>`，保留改寫的內容、其他 skill 的紀錄與各工具的同步連結，再跑一次 audit 確認。這不是消除 integrity 警告的通用解法：不是自己改的差異，先查明原因。

## `data-exfiltration-3` 誤判（HIGH，riskScore 約 15）

這條規則偵測疑似用編碼子網域做的 DNS 外洩。Markdown 的反引號裡若有 Windows 磁碟代號緊鄰省略號（冒號、反斜線加連續的點），也會命中。

- 不要寫假的絕對路徑範例。用 `$REPO_ROOT`、相對路徑，或以文字說明「不可使用絕對路徑」。
- 提交前跑 `skillshare audit <skill-name> --json`，應為 `riskScore: 0`、`riskLabel: "clean"`。

私人細節：用 `qmd.sh --private` 搜尋「Skillshare fleet 升級」。
