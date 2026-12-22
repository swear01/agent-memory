---
title: 查企業職缺：Workday 限流、彙整站與官網逾時的判斷
scope: domains/other
status: active
updated: 2026-12-23
tags: [internship, 實習, 職缺掃描, Workday, 429, CareerOS, AMD]
---

# 查企業職缺

查之前先用職缺編號比對 [投遞紀錄](2027-internship-applications.md)。別的 agent 給的「還沒投」清單曾混入已投的職缺。

## Workday 回 `HTTP 429`

- 列表用 `POST https://<tenant>.<wdN>.myworkdayjobs.com/wday/cxs/<tenant>/<site>/jobs`，內容 `{"appliedFacets":{},"limit":20,"offset":0,"searchText":"intern Taiwan"}`；單筆用同一前綴的 `GET .../job/<path>`，看 `canApply` 與 `location`。
- 限流會跨公司生效：同時查多家後，所有 tenant 一起回 429，連單筆頁也可能被擋。一次一筆、拉開間隔，第一個 429 就停，隔幾小時再查。連續重試沒有用，也不要換 VPN 出口繞過。
- 429 或逾時要回報「沒查到」，不能寫成「沒有職缺」。

## 其他來源

- `careeros.cc/job-radar/internships` 彙整台灣實習，總表每家只先列幾筆，完整清單在 `/companies/<公司>`。公司頁空白不代表沒有實習（高通頁曾空白，總表卻有）。每筆有「最後確認仍在官方頁」時間，停住不動表示它也抓不到官網。
- 搜尋結果常把外國職缺當成台灣的，要打開職缺頁核對地點。
- `amazon.jobs/en/search.json` 的國家參數沒有過濾效果，要自己篩 `location`。

## 官網逾時時分辨哪一端的問題

比對 DNS、同區其他主機的 TCP，再用 check-host.net 從多國節點測。`careers.amd.com` 在 2026-12-23 就是 DNS 正常、各國節點全部逾時，所以是網站那端，不是本機網路。這也不代表職缺已關閉。
