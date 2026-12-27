---
title: HAPI 自動喚醒失敗後，把正常的 Codex session 停掉並封存
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, codex, wake, archive, resume, runner]
---

# HAPI 自動喚醒失敗後，把正常的 Codex session 停掉並封存

**症狀：** 沒有人封存，Codex session 卻在背景工作完成通知之後變成 archived，它底下的程序一起消失。Hub 紀錄有 `Runner stop acknowledgement was not received`。

**原因（v0.37.4.1 維護版查證，上游當時的 main 也能重現）：**

1. 主機負載過高，runner 短暫斷線。剛重連、還沒註冊 spawn handler 時，Hub 就要喚醒 session，指令沒送到。
2. Hub 仍留下「可能已啟動」的 `codexResumePending`。
3. 下次重試看到這個標記，就向 runner 送 `stop-session`。
4. 等確認逾時並不會取消停止，runner 照樣做完並封存。

**修正：** 上游 [#3148](https://github.com/tiann/hapi/pull/3148)（已合併）：喚醒失敗改成等一下再試，不為了喚醒而停止 session。「更新後自動重啟」原本也會先封存，見 [升級後重啟 session](session-restart-after-upgrade.md)。先核對執行中的版本是否已包含。