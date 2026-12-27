---
title: 並行 PR 互相弄壞對方的預期值：把整合環境量到的 digest 改成各模組獨立量
scope: domains/testing
status: active
updated: 2026-12-28
tags: [testing, golden, digest, parallel-pr, rebase]
---

**症狀：** 十多個外掛模組各開一個 PR。每合併一個，其他 PR 的整合測試就因 digest 或總數不符而失敗。大家 rebase、重量、改掉別人模組的預期值再推，下一個合併後又全部過期。

**原因：** 各模組的預期值是在「全部模組一起載入」的環境量的，模組之間會互相增減資料。只把總數換成各模組自己的 digest 沒有用，因為量測環境仍是共用的。

**有效的做法：**

- 每個模組的預期值只在只載入自己和必要相依的 fixture 裡量，也只由該模組的 PR 修改。
- 整合測試只檢查共存、交易正確性和效能上限。實際總數與 digest 寫進建置報告，不提交成預期值。
- 會列出所有模組的摘要文件改成建置產物，不進版控；否則仍會衝突。
- 加一個回歸測試：用 `git merge-tree` 合併兩個各加一個模組的分支，確認改動的路徑不重疊。
- rebase 舊分支時，跳過「重量別人的 digest」那類 commit。
- 契約的 canonical digest 不是檔案 bytes 的 SHA-256，改成後者會讓驗證工具失敗；用工具重新產生。

私人細節：用 `qmd.sh --private` 搜尋「相容模組 並行 PR」。
