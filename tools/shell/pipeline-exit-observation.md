---
title: "管線末端成功不能代表被測程式成功"
scope: tools/shell
status: active
updated: 2026-12-21
---

# 管線末端成功不能代表被測程式成功

Strict 測試已出現 401 traceback，畫面卻顯示 rc=0；助手指出該值來自末端 tail。

驗證 CLI 的失敗契約時，記錄目標程序本身的退出狀態與產物狀態。若保留管線，使用該 shell 正確的各段狀態或失敗傳遞機制；不要把最後一段成功當成前段成功。

Bash 的 `PIPESTATUS` 必須在管線結束後立即保存在已準備好的變數。先跑 `local` 或 logging 都會改寫狀態。BenchExec 曾完成全部案例，卻因這個順序讓收尾報 `pipeline_status` unbound。用前段失敗、尾段成功的 fixture 驗證。
