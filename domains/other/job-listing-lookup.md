---
title: 查企業職缺：Workday 限流、彙整站與官網逾時的判斷
scope: domains/other
status: active
updated: 2026-12-28
tags: [職缺掃描, Workday, 429, CareerOS, iCIMS]
---

# 查企業職缺

## Workday 回 `HTTP 429`

- 列表用 `POST https://<tenant>.<wdN>.myworkdayjobs.com/wday/cxs/<tenant>/<site>/jobs`，內容 `{"appliedFacets":{},"limit":20,"offset":0,"searchText":"<keyword>"}`；單筆用同一前綴的 `GET .../job/<path>`，看 `canApply` 與 `location`。
- 限流會跨公司生效：同時查多家後，所有 tenant 一起回 429，連單筆頁也可能被擋。一次一筆、拉開間隔，第一個 429 就停，回報「沒查到」而不是「沒有職缺」，隔幾小時再查。連續重試沒有用，也不要換 VPN 出口繞過。
- NVIDIA 職缺可改讀 `jobs.nvidia.com`：`/api/pcsx/search?domain=nvidia.com&query=<JR 編號>` 取得 id，再開 `/careers/job/<id>`，全文在 JobPosting JSON-LD。
- 瀏覽器出現人機驗證時，告訴使用者是哪一頁，請使用者自己點；不要代點。

## 其他來源

- `careeros.cc/job-radar` 彙整台灣職缺，總表每家只先列幾筆，完整清單在 `/companies/<公司>`。公司頁空白不代表沒有職缺（曾有公司頁空白、總表卻有）。每筆有「最後確認仍在官方頁」時間，停住不動表示它也抓不到官網。
- `amazon.jobs/en/search.json` 的國家參數沒有過濾效果，要自己篩 `location`。

## `careers.amd.com` 逾時

先看公司主網站的徵才頁有沒有停機公告，再搜尋徵才系統供應商的當機消息。`careers.amd.com` 逾時的原因是供應商 iCIMS 自 2026-12-17 起停機，`www.amd.com/en/corporate/careers.html` 有公告；同一供應商的其他公司也會一起打不開。這不代表職缺已關閉，恢復前也沒有別的投遞入口。
