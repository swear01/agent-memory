---
title: Python 內外兩層 process group：外層太早 KILL，內層來不及寫 sidecar，leaf 仍存活；TimeoutExpired.stdout 是 bytes
scope: tools/python
tool: Python subprocess
status: active
updated: 2026-12-28
tags: [python, subprocess, timeout, process-group, signal]
---

# Python 內外兩層 process group 的中斷

歷史復現中 outer leader 收到 TERM 後先退出，`proc.wait()` 返回便立即 KILL，反而殺掉還在轉送和寫 sidecar 的 inner capture；另開 session 的 leaf 仍存活。外層保留完整 grace，不因 leader 退出提前 escalation 或先 reap 再重用 PID 發訊號。給內層完成 TERM/grace/flush 的時間。已驗證案例內層預設 10 秒、外層明確 `--termination-grace 15`；按實際層次配置。

排程測試須驗 leader-first exit、inner/outer interrupted sidecars、獨立 leaf 確實退出、outer 傳原信號。setup failure fixture 可由 launcher 用阻塞 `subprocess.run(inner)`，不要完成後還等未必出現的 leaf marker。Limit 必須正且有限，grace 非負且有限。NaN/Inf fixture 一次用 `--name=value` 改一個欄位，以免因別人的非法值提早拒絕而假綠。

## `TimeoutExpired.stdout` 在 `text=True` 時仍是 bytes

Linux、Python 3.14 實測；沒有輸出時可能是 `None`。逾時處理裡的 `.decode()` 是需要的，審查 bot 曾兩次誤稱多餘。
