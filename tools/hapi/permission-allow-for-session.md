---
title: HAPI「Allow for session」在各 agent 的實際範圍
scope: tools/hapi
project: hapi
status: active
confidence: high
updated: 2026-12-28
tags: [hapi, permissions, acp, claude, codex, allowedTools, plan-mode]
---

# 症狀

按了「Allow for session」仍一直詢問，或新 session 完全不再詢問。HAPI 的按鈕文字固定，各 agent 的實際行為不同。

# 各 agent

- Claude remote：HAPI 自己記白名單，忽略 `can_use_tool` 的 `permission_suggestions`。Bash 只比對完全相同的單行指令；多行指令永遠比不中（`parseBashPermission` 的 regex 沒有 `s` flag）；WebFetch 會放行所有網域。Abort 或換 model 會清空。
- Codex：`acceptForSession` 有效，以完全相同的指令或單一檔案為單位。例外見下。
- agy：原生畫面有「這個對話」和「寫入 settings.json」兩種允許，但 ACP 對指令、編輯、讀檔都只送 Allow / Deny；HAPI 會退回 `allow_once`，等於只允許一次。
- Grok：`allow_always` 永久寫入 `~/.grok/sessions/<cwd>/permission.toml`，只含完全相同的指令，雖然選項文字寫「bash commands」。
- OpenCode（原始碼）：always 以專案為單位永久保存；檔案編輯存成 `*`，等於整個專案的所有檔案。沒有可保存的規則時不提供此選項。
- Cursor（原始碼）：`allow-always` 寫入設定的 allowlist（`Shell(...)`、`Write(path)`、`Mcp(server:tool)`），永久有效。
- Copilot（1.0.40 原始碼；新版是 binary，讀不到）：名稱是「Always allow」，實際是 `approve-for-session`。
- Kimi：選項是「Approve for this session」；plan review 和提問都會送多個 `allow_once`，HAPI 只會選第一個。

# Claude：用原生規則時的陷阱

- 回覆 `updatedPermissions`，只套用畫面上顯示的規則，`destination` 設 `session`。建議值的 `localSettings` 會永久寫入專案；建議裡的 `setMode` 和 `addDirectories` 不要順便套用。
- **不要用 `--allowedTools` 還原 session 規則。** 它會在 `)` 後面的逗號或空白切開規則，有些規則遺失，有些反而放寬：`Bash(echo "(x)",Bash,"y")` 實測讓 `node -e 1` 不經詢問就執行。改由 stdin 送 `apply_flag_settings`：不寫檔，也會和原本 `--settings` 的規則合併。
- 建議附帶 `addDirectories` 時，只給規則往往不夠：專案外的 `touch`、專案內的 `npm run foo > out.txt` 仍會再問。沒有可用規則時，可由 host 記住完全相同的指令（含多行）。
- **plan mode 不等於唯讀。** Claude 2.1.357 在 plan mode 可以直接執行會寫檔的指令而不詢問 host（`touch a.txt`），不經 HAPI 也能重現，host 端擋不住。

# Codex 0.179.0 的例外

- 依原始碼，`acceptForSession` 對 stdin 寫入和只限真人核准的指令沒有作用；帶 `reason` 的檔案變更核准也不會被記住，不要提供 session 選項。
- MCP 核准記住的是整個工具，不看參數，不能標成「同一個請求不再問」。
- **受管規則保留給真人的指令直接失敗，顯示 `approval request failed`，使用者看不到提示。** Codex 只把這類請求送給有宣告 `requiredHumanApproval` 的 client；宣告後提示出現，`decline` 也正常。只影響有公司或 MDM 受管規則的機器，個人使用不必處理。

# 注意

HAPI 的 YOLO/bypass 自動核准也會選 `allow_always`，在 Grok、OpenCode、Cursor 會留下永久授權。自動核准應該用 `allow_once`。

HAPI 的 Codex YOLO 送 `approvalPolicy: never`，所以 `rm -rf` 會被 Codex 直接拒絕，網頁上看不到任何請求。原因與正確設定見 [Codex 的指令沒有執行](../codex/exec-rejected-or-missing-workdir.md)。

驗證範圍：同一指令跑兩次，再於同一目錄開新 session 跑一次，看是否詢問。

私人細節：用 `qmd.sh --private` 搜尋「HAPI 上游 PR 取捨」。
