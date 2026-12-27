---
title: 長時間實驗跑到一半壞掉或根本沒跑：Bash 邊跑邊讀腳本、變數沒 export、閒置檢查誤判
scope: tools/experiments
status: active
updated: 2026-12-28
tags: [experiments, bash, java, worktree, taskset, xargs]
---

## 正在跑的 checkout 不能改

- **Bash 腳本**：Bash 邊執行邊讀檔。執行中修改 runner，後段會出現 `unexpected EOF while looking for matching` 之類的錯誤，常死在最後的合併步驟。逐題紀錄若都完整，可以手動合併救回。
- **Java classes**：執行中重新編譯，題目會大量以 `NoClassDefFoundError` crash。
- **NFS 上 `ant build` 很快成功，執行時卻有大量 `NoSuchMethodError`**：mtime 讓增量編譯沒重編。換機器或同步後先 `ant clean`。
- 只在文件寫「執行中禁止改檔」沒有用，同一個 agent 寫完又再犯。每次執行開一個獨立 git worktree，內含自己的 classes 與 log；開發留在主 checkout。

## 看起來跑完，其實沒有跑

「很快就結束」或「每題都是 UNKNOWN」先當成啟動失敗，打開一份 log 確認工具真的有啟動。遇過：

- `xargs … bash -c` 的子 shell 拿不到沒有 `export` 的變數，變成 `taskset -c ""`，每題立即失敗，冒煙測試還被當成通過。
- 非互動 SSH 的 PATH 沒有 `java`，整批全部記成逾時的 UNKNOWN。
- 對照用的指令漏了一個設定變數，退回預設設定，兩組其實在比不同設定。每列結果都記下 log 開頭印出的實際設定名稱；讀不到就寫 unknown，不要填預設值。

## 啟動前的 CPU 閒置檢查會誤判

- `mpstat` 的標題列也以時間開頭，要查 CPU 欄是不是純數字。
- 用 `ps` 找佔用者時要排除 root 的 kernel thread，否則永遠不通過。
