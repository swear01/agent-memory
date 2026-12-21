---
title: 遠端 Git 歷史含私人資料時的改寫與 QMD 清除步驟
scope: global
status: active
created: 2026-08-18
updated: 2026-12-22
tags:
  - shared-memory
  - git-history
  - github
  - qmd
---

# 遠端 Git 歷史含私人資料時的改寫與 QMD 清除步驟

覆蓋檔案只能清 working tree，遠端歷史仍會保留舊內容。只有經明確授權做歷史清理時，才改寫遠端歷史，並依下列步驟執行。`$Q` 即 [shared-memory.md](shared-memory.md) 所述的包裝腳本。

## 改寫前後

- 先把 refs 和未提交差異備份到私有且未索引的位置。
- 隔離重寫後，逐筆核對受影響的 commit、目標 tree、最新遠端 SHA 與完整 CI。
- 只更新指定 branch，並以舊 SHA 作 lease 推送。
- 若只改 metadata，先確認工具會否重寫早期簽章。`git filter-branch --env-filter` 曾擴大受影響範圍。

## 固定原文連結

- 歷史改寫會改變固定原文連結。用私有的舊 SHA → 新 SHA 映射更新現行筆記與封存檔。
- 用 `git cat-file -e <sha>:<path>` 逐一驗證每個連結的目標是否存在。

## 其他 checkout 與快取

- 其他 checkout 要在乾淨的遠端 main 上重套本機工作，避免再次推回舊歷史。
- 即使 branch 和 PR refs 都已清乾淨，舊 SHA 仍可能由 GitHub API 或快取讀取。
- 遠端快取清除須另查 GitHub Support 的處理結果。

## 敏感內容曾進入 QMD

- 先更新來源與排除範圍。
- 再對共享和獨立索引執行 `$Q update`、`$Q cleanup`，查資料庫與可搜尋文件是否仍有匹配。
- QMD 快照須來自沒有寫入中的資料庫，並核對嵌入模型相容。
