---
title: HAPI canonical gist 同步：現況與歷史分檔、API 快取延遲
scope: tool
tool: hapi
status: active
created: 2026-10-26
updated: 2026-12-08
tags: [hapi, gist, skill, docs-sync]
---

# HAPI canonical gist 同步

## 分檔規則（2026-10-26 起）

- Gist `hapi-readme.md` 只放現況：值改變就原地更新，不追加帶日期的 rollout 段落。
- 帶日期的 rollout、審計、事故紀錄寫進同一 gist 的 `hapi-history.md`；它不鏡像進 skill，agent 預設不載入。
- 原因：舊檔以流水帳方式累積到 92 KB，約 35% 是帶日期的完成敘述，現況被埋住，agent 也容易把舊版本號當成現況。拆分後現況檔約 25 KB，skill 的 `config.md` 只留機器值（約 10 KB）。
- shared-skills `hapi/tests/test_hapi_session_preservation.py` 限制 `config.md` < 12 KB、`gist-latest.md` < 30 KB；超過代表又開始往現況檔追加歷史。

## 現況首頁化（2026-12-08 起，取代上面的大小數字）

- `hapi-readme.md` 只當現況首頁：範圍與維護狀態、安全與真值來源、一段架構、主機清單、目前版本、程序索引。程序、指令、檢查清單與陷阱以 hapi skill 的分檔（`fleet-ops.md`、`upgrade.md`、`hub-sessions.md`、`release-build.md`、`agent-tools.md`、`config.md`）為正本，gist 不再重複。
- 起因：readme 長到 29,973 bytes，離 30 KB 測試上限只剩幾十 bytes，一次例行的版本記錄就讓 `main` 的測試變紅，卡住無關的文件 PR。瘦身後 6,721 bytes；測試上限改為 `config.md` 與 `gist-latest.md` 都小於 12,000 bytes。
- 新增內容時先問它是現況還是程序：現況值改 gist，程序寫進分檔。`config.md` 已貼近上限，機器值以外的東西放主題分檔。
- 搬移做法：移出的每個非空行原文存進 `hapi-history.md` 的當日段落，用腳本核對舊 readme 每行都在新 readme 或 history；仍有效的規則逐節對照分檔，缺的用英文補進去。

## API 快取延遲

- `gh api -X PATCH gists/<id>` 之後，未認證的 `curl https://api.github.com/gists/<id>`（`hapi-ctl.sh fetch-gist` 使用）可能約一分鐘內仍回舊內容，`gh api` 已是新內容。
- 刷新鏡像前先輪詢 API 回傳的 `files["hapi-readme.md"].size` 等於新值，再跑 `fetch-gist`。
- `gh api ... --jq '.content'` 會多加一個結尾換行，不能拿來和鏡像做 byte 比對；以 `fetch-gist` 的輸出為準。

## 精簡大型文件的做法

- 刪除內容時用逐行檢查保證不遺失：原檔每一個非空行，都必須逐字出現在新現況檔或歷史檔中。
- 子 agent 標成「已被子 skill 涵蓋」的政策要抽查；本次有一筆 swop 備份位置與 Windows bootstrap 版本陷阱被漏掉，是人工複查時補回的。

Related: [[supervisor-safe-operations]]
