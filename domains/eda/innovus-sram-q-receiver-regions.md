---
title: "Innovus：SRAM 讀出太晚時把接收 FF 固定在 Q pin 旁，繞線後要刪 region"
scope: domains/eda
tool: innovus
status: active
updated: 2026-12-28
tags: [innovus, sram, region, instgroup, checkPlace, ecoRoute]
---

# Innovus：SRAM 讀出太晚時把接收 FF 固定在 Q pin 旁，繞線後要刪 region

**症狀：** SRAM CLK→Q 幾乎吃滿一個週期，Q 到達時間超標幾到幾十 ps，每次抽 placement 都有。接收 FF 被擺在離 Q pin 470–750 µm 的地方。

## 哪些做法不夠

- 在 pin 旁加大 buffer：Q 弧線變快，但接收端多出約 120 ps，而且 macro 邊緣常沒有合法位置。
- 只重繞那幾條 Q net（放寬間距、換金屬層）：約省 8–11 ps，適合收最後一點。保留條件要寫成「最慢的 Q 必須變快」，否則重繞可能讓另一條變慢。
- 翻轉 macro 讓 pin 朝向 FF：Q 沒有改善，reg2reg 還變差。
- 只導引超標的那幾個 bank：reg2reg 比全部導引更差。
- 對全部 bank 用較鬆的 guide：有的版本剛好過，換一版 netlist 又不過。

## 有效的做法

每組 Q pin 出口各放一個固定 region，涵蓋所有接收 FF，擺放前就設好。之後各 placement 的最慢 Q 都落在限值內。代價是周圍 cell 被擠開，要同時看 reg2reg、ICG enable 和 SRAM 輸入 setup。

產生 region 時核對涵蓋數等於接收 FF 總數。合成可能改名或複製 FF，用舊名稱清單曾只抓到四分之一。

## 繞線後 checkPlace 報 region 違例

繞線後最佳化會把 region 成員推到框外一點，`checkPlace` 報幾十個違例，後面的 ECO 流程因此拒收。這些 region 只是擺放輔助：在副本上用 `deleteInstGroup` 刪掉，再確認 `checkPlace` 為「No violations found」，且所有 cell 的 master、座標、orient、狀態與刪除前相同。新的抽樣直接在最後一次 `ecoRoute` 前刪。

相關：[innovus high density timing dead ends](innovus-high-density-timing-dead-ends.md)、[innovus floorplan cts pitfalls cts](innovus-floorplan-cts-pitfalls-cts.md)
