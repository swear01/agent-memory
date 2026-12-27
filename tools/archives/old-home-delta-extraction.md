---
title: 從多代舊家目錄抽出必要差異：git 未追蹤目錄、重複保存與腳本 `unexpected EOF`
scope: tools/archives
status: active
updated: 2026-12-28
tags: [backup, git, rsync, bundle, dedup, bash]
---

# 從多代舊家目錄抽出必要差異

抽出的差異要連同它所依據的現行版本一起保存，不能單獨當成完整備份。

- **先和現行家目錄逐位元組比對。** 只看「相對 HEAD 是 dirty」會把現行已有的大檔再存一份。
- **未追蹤的項目可能是整個目錄。** Git 預設把未追蹤目錄縮成一行，交給 rsync 就會遞迴帶進裡面的 repo 和 build。列舉到檔案層級（可用 `git status -uall`，未驗證；巢狀 repo 仍只列成一行），搬完再掃一次有沒有 `.git`、`.ssh`、`.cache`。
- **不要用目錄名稱整棵刪或整棵留。** `target/` 可能是 Rust 產物，也可能是測試目標，只排除 `target/debug`、`target/release`；`log`、`tmp` 裡曾混著 benchmark 輸入與原始碼。
- 舊 commit 的 `badTimezone` 會讓嚴格的 `git fsck` 失敗。確認只有這一種錯，再單獨忽略它重跑。`.idx is too small` 可能是 macOS 留下的 `._*.idx`，不一定是 pack 壞掉。
- **不要改執行中的 bash 腳本。** Bash 邊跑邊讀，跑到尾段會報 `unexpected EOF`。長工作用固定副本來跑。

相關：[大型 tar.7z 備份](long-backup-tar-7z-pitfalls.md)
