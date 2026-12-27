---
title: "用環境變數標記找 vitest 殘留程序：ps eww -axo 在 Linux 報錯、孫程序掛到 PID 1"
scope: tools/observability
status: active
updated: 2026-12-28
tags: [ps, procps-ng, process-leak, vitest, orphan]
---

- `ps eww -axo …` 在 procps-ng 4.0.4 報 `must set personality to get -x option`，改成 `ps eww -eo …`。舊寫法失敗時程式回傳空清單，回歸測試因此假通過。
- `ps e` 會印出整個環境，可能含憑證：只用來取 PID，診斷訊息另用不帶 `e` 的 `ps`。
- 殘留的多是孫程序，父程序結束後已掛到 PID 1，沿程序樹往下殺找不到。
- 清掃要每輪重新掃描、重新殺，直到清空或逾時；只殺一次會漏掉途中才產生的程序。
- vitest 的 `it.fails` 會把 `afterEach` 裡的失敗也算成「預期的失敗」，不能用來驗證清理。改寫成一般測試，直接斷言程序已結束。
