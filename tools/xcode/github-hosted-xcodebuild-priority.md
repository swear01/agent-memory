---
title: GitHub hosted runner 上 xcodebuild 空等 1–4 分鐘：優先權 20 排不到 CPU
scope: tools/xcode
status: active
updated: 2026-12-28
tags: [ci, github-actions, xcode, qos, launchagent, spindump]
---

**症狀。** xcodebuild 第一行或「Beginning test session」前空等 1–4 分鐘。

**原因。** 在 GitHub hosted macOS（xcode-27）上，整棵 runner 程序樹（Runner.Worker → bash → xcodebuild）的基準優先權是 20，模擬器由 launchd 起的服務是 31–47。開機尖峰時 xcodebuild 全是 runnable，卻排不到 CPU（spindump 見 `throttle_lowpri_io`）。

## 有效做法

- `nice`／`sudo nice -20`／`taskpolicy -t0 -l0`／`launchctl asuser|submit`／ProcessType=Standard 都仍是 20。
- 只有 ProcessType=Interactive 的 launchd 工作（`launchctl bootstrap gui/$(id -u)`）是 31。用 wrapper 包成 Interactive LaunchAgent 後，A/B 中位數為 8:32 對 10:03。
- wrapper 必須自己把輸出讀到 EOF 再退出。tail 也是 20，負載下會丟尾段。
- wrapper 要在背景執行再 `wait`，才能讓 cancel 的 SIGINT 進 trap。runner 在 SIGINT 後約 7.5 秒強制結束 step。
- 比較 nice 值前，先記錄實際 Xcode PID 的優先權，初值可能已是 -10。

## 取樣

- 可用的寫法：`sudo spindump <pid> 10 10 -noProcessingWhileSampling -o file`。不給 pid 會回 `Cannot find process with pid or partial name 10`。在 3 vCPU 滿載的 runner 上，每份要處理 6–7 分鐘且耗 CPU，該輪牆鐘不能拿來比速度。

## 已排除（image 20261123.0387.2）

- runner-images #14946 的 tvOS／watchOS 重複 runtime 循環存在，但和慢段沒有關聯。
- 模擬器內的 diagnosticd 停不掉：從主機 kill 後 launchd 會立刻重啟。

整輪的其他計時見 [模擬器計時陷阱](github-hosted-simulator-timing.md)。
