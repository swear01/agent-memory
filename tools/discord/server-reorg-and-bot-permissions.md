---
title: "Discord 伺服器重整與 bot 權限"
scope: tools/discord
status: active
updated: 2026-12-28
---

# Discord 伺服器重整與 bot 權限

- 成員 API 因 intent 不足拒絕時，不要把搜尋結果當完整名單。
- 共用頻道與內部頻道的權限分開處理，不要把休閒權限和內部權限一起搬。領取身分可用 Discord 原生 Community Onboarding，身分設單選、興趣設多選。

## 啟用社群後，仍沒有「頻道與身分組」

- Onboarding 要另外啟用。開社群由伺服器擁有者在介面完成；Onboarding 的題目與啟用，可由具管理員權限的 bot 以 API 寫入。
- `50035 Invalid Form Body`、`prompts.0.id: This field is required`：新題目也要帶 `id`。
- 啟用時的 `50013 Missing Permissions` 不代表只有擁有者能做；那次調整後 bot 就成功，紀錄沒寫明改了什麼。

## 新成員說「沒有權限講話」

先問是哪個頻道。實例是停在最上方唯讀的公告與迎新頻道，一般聊天並沒有禁言。再查 Onboarding 是否啟用、該成員有沒有對應的身分組。

私人細節：用 `qmd.sh --private` 搜尋「Discord 身份組」。
