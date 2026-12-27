---
title: 把舊備份裡的多個 Git repo 合併成 bundle：missing blob 來源、假的 deleted 與不可達物件
scope: tools/git
status: active
updated: 2026-12-28
tags: [git, bundle, fsck, backup, pipefail]
---

# 把舊備份裡的多個 Git repo 合併成一個 bundle

## 盤點

- 搜 `.git`，不要只處理已知專案；一個帳號就可能有上百個。
- 先排除套件管理器裝的 repo，例如 `.local/share/nvim`。那裡有缺物件的 repo，混進同一個物件池會讓 `git fsck` 滿是 `missing blob`、`broken tree`。
- 只抽出「有差異的物件」所得到的 `.git` 不是完整 repo，要重新取整個 `.git`。
- 刻意沒抽出 `.git/index` 時，`git status` 會把所有檔案顯示成 deleted。用臨時 index 重建再看。
- 大量未追蹤的實驗輸出會讓 dirty 清單暴增。先證明那些目錄沒有 tracked 檔，再用 pathspec 排除。

## 檢查

- 少數物件缺失時，先以 repo 分組檢查，只有失敗的那組才逐 tip 找；壞的 ref 另外記錄，不放進 bundle。
- `error: need a repository to verify a bundle`：`git bundle verify` 要在 repo 裡執行，不是 bundle 壞掉。
- 舊的第三方 tag 報 `missingSpaceBeforeDate` 是日期格式問題。保留嚴格 fsck 的報告，再只用 `fsck.missingSpaceBeforeDate=ignore` 重跑。
- `set -o pipefail` 下的 `… | grep -q` 會誤判：找到就關閉 pipe，前段收到 SIGPIPE，整條變成失敗。先寫檔再 grep。
- 不可達的 blob 可能是 `git add` 過但沒 commit 的原始碼，bundle 不含它們。量不大時先替它們建 ref 再打包。
