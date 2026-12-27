---
title: "macOS：腳本重啟 GUI 程式時跳出「未預期結束」視窗，不要退回強制終止"
scope: tools/macos
status: active
updated: 2026-12-28
tags: [macos, NSRunningApplication, terminate, pkill, crash-report]
---

- 腳本用 `pkill`，或先送 `SIGTERM` 再送 `SIGKILL`，都會跳出這個視窗。
- 用小的 Swift 工具以 PID 取得 `NSRunningApplication`，呼叫 `terminate()`，最多再試一次；仍不退出就報錯，**不要升級成強制終止**。程序在工具執行途中已結束，要算成功。
