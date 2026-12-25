---
title: AIG Lab Freehand（agentq）批次：額度停止、續跑與判讀
scope: projects/aig-lab
status: active
updated: 2026-12-26
---

# AIG Lab Freehand（agentq）批次：額度停止、續跑與判讀

規格以 repo 的 `docs/agentq.md` 與 `docs/protocol.md` 為準。接手前先讀批次目錄 `/var/tmp/aig-lab/agentq/HANDOFF.md`。

- `halted: subscription switched to paid overage` 不代表已付費。帳號有付費點數時，程式在週額度 99% 就搶先結束所有 Codex client。看 `usedPercent`：99 就是搶先停。處理方式是等 `resetsAt` 之後，用同一輸出目錄和同一組種子重跑。完成的組會保留，中斷的組從頭開新的 attempt。
- `outcome=complete` 也包含拒答。拒答要看 run.json 的 `refused`（以拒答結束）和 `refusals`（次數，可能拒答後又繼續）。
- 執行機上的服務是 36 小時到期的 systemd 暫時單元。等額度重置時要先續期，再續跑。續期只重啟 Podman 服務與 broker，映像檔和 broker 狀態會保留。查證：映像檔 ID 不變，broker 記錄的 instance 不變。
- 同一台有名稱互為前綴的多套服務時（如 `agentq` 與 `agentqb`），移除腳本的 `mount | grep` 路徑要加結尾斜線，否則會卸載另一套的掛載。
- 要在 session 結束後繼續的工作，用 `systemd-run --user` 執行，並傳入 `PATH`、`LANG`、`HAPI_API_URL`。缺 `HAPI_API_URL` 時，`hapi ping-peer` 會報 `connect ECONNREFUSED 127.0.0.1:3006`。暫時單元在重開機後會消失，重啟指令要寫進交接檔。
