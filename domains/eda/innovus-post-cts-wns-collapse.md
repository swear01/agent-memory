---
title: "Innovus：CTS 後 WNS 崩掉、每次 placement 都卡在負幾十 ps"
scope: domains/eda
tool: innovus
status: active
updated: 2026-12-28
tags: [innovus, CTS, CCOpt, ICG, path-group, useful-skew, legalization]
---

# Innovus：CTS 後 WNS 崩掉、每次 placement 都卡在負幾十 ps

Innovus 25.10，約五萬個 instance、多顆 SRAM、標準元件區密度約 90%。

## 機制

Pre-CTS 停在 slack 0，留下上千個餘裕不到 40 ps 的 endpoint；真的 clock skew 標準差約 71 ps，把它們打成負的。Post-CTS 最佳化修回來後，legalization 搬動上萬個 cell 又弄壞。所以調 density、列數、post-route target slack、週期看不出趨勢。

## 有幫助的設定

- **限制 clock gate 的尺寸。** 大尺寸 ICG 的時脈輸入到輸出延遲可能明顯比小尺寸慢，而且幾乎不隨負載變小。CCOpt 選到大的，整棵樹變晚。先查自己 library 的 ICG delay 表，只允許小到中等尺寸；最差的一次抽樣 reg2reg 由 −103 變 −51 ps，output 由負轉正。
- **Pre-CTS 留餘裕。** `setupTargetSlack` 設 50 ps，存 DB 前清回 0。設太高（0.20）會讓密度爆掉，見 [innovus high density collapse](innovus-high-density-collapse.md)。
- **所有 ICG enable 自成一個 path group 並加權重。** `from` 和 `to` 都要指定，否則既有的 reg2reg group 會先抓走。最佳化前印出 group 的 endpoint 數，曾有一次抓到 0 條而整個實驗等於沒做。單一對照中 enable 由 −52 變 −9 ps；另一案群組早已存在，只把權重從 5 加到 12 幾乎沒變化。
- 三項加上調整 output flop 的 insertion delay，違規由 242 條／−51 ps 降到 21 條／−17 ps，再由手動 ECO 收尾。
- 這個配方不穩定：換 placement 結果散在 −17 到 −102 ps。要多抽幾份再挑。

## 試過沒用

- 多跑一輪 post-CTS 最佳化：違規數變少，WNS 不變。
- 收緊 target skew 和 leaf slew：CTS 時較好，繞線後較差。
- `opt_skew_max_allowed_delay 0`：結果逐位相同，useful skew 照樣 clone inverter。
- CTS 後對 output flop 的 clock net 設 `dont_touch`：擋住 clone，output 變好，但損失轉到 reg2reg。
- pre-CTS 固定少數 flop 的位置想保住好結果：幾乎所有 cell 仍會移位。只能做 post-route ECO。
- CTS 前修 reset 路徑：時鐘樹長好後會自己改善，先不要花力氣。CTS 前用 ideal clock 看 latch path 的 slack 也沒有意義，只看 FF 到 FF。

相關：[innovus floorplan cts pitfalls cts](innovus-floorplan-cts-pitfalls-cts.md)、[innovus floorplan cts pitfalls sampling](innovus-floorplan-cts-pitfalls-sampling.md)、[innovus postroute eco closing](innovus-postroute-eco-closing.md)、[innovus restored db constraints](innovus-restored-db-constraints.md)
