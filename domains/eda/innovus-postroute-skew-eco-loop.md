---
title: "Innovus post-route：調單顆 flop 的 clock 收 setup"
scope: domains/eda
tool: innovus
status: active
updated: 2026-12-28
tags: [innovus, ECO, useful skew, setup, hold, clock gate, ecoAddRepeater]
---

適用情境：佈線完成，放大 gate 已沒有效果，但少數 flop 的前後級餘裕不對稱。案例為 130 nm、高密度設計。

## 手段與步階

| 做法 | 實測時脈變化 | 用在 |
|---|---|---|
| 在 CK 前插 clock buffer（`ecoAddRepeater -term`） | 晚 100–200 ps，對其他 flop ≤ 1 ps | capture 端，且它發出的路徑有約 0.2 ns 以上餘裕 |
| 從 leaf 的上一層並聯一顆小 inverter，只帶這顆 flop | 有的晚約 30 ps，有的早 41–76 ps | 量到方向後決定用在 capture 或 launch |
| 把 CK 改接到同相樹上游的 tap | 提早 | 輸出 flop 的 D 端有餘裕、輸出 path 差幾 ps，放大輸出 driver 沒用時 |
| 換 leaf 尺寸 | 一步 15–100 ps，底下幾十顆 flop 一起動 | 少用 |
| 調 leaf 到 flop 的線長 | 約 10 ps | 微調 |

- **方向要實測。** 同一顆最小 inverter 在不同 leaf 可能變早或變晚；換大一級再試，每次量 CK 到達時間。
- 差十幾 ps 以內時不要插 buffer，步階太粗。先改資料路徑，見 [innovus last picoseconds skew and load eco](innovus-last-picoseconds-skew-and-load-eco.md)。
- launch 端優先挑一次發出多條違例、自己 D 端裕量大的 flop。

## 會被牽動的東西

- 除了同 leaf 的 sink，也要量 macro low pulse。capture flop 的下游若是讀 SRAM，通常不能延後。
- 新 tap 必須留在同一個 clock gate 根（或同樣不閘控），否則 flop 可能整段沒有 clock。
- clock 直接由 clock gate 輸出的 flop 不能改接上游 tap，改調它的 launch 端或資料路徑。
- clock gate 的 enable 違例：提早 enable 路徑的 launch flop。縮小 clock gate 上游的 driver 會牽動數百顆 flop。
- 新增的 tap 緊貼 flop 會擋住 D pin，留下 `ecoRoute -fix_drc` 修不掉的 M2 spacing。把 tap 移開即可。
- 已接近收斂時不要再跑全域 clock-skew 調整，五次都變差。

## Hold

- 迴圈用的約束若沒有 hold uncertainty，會放過 signoff 的 hold 違例。迴圈的 hold 下限設成 signoff uncertainty 再加裕量。

大規模排 skew 之前先看 [innovus skew closure feasibility](innovus-skew-closure-feasibility.md)。

相關：[innovus postroute eco closing](innovus-postroute-eco-closing.md)、[innovus eco script rollback traps](innovus-eco-script-rollback-traps.md)、[innovus in session checkpoint reload](innovus-in-session-checkpoint-reload.md)

私人細節：用 `qmd.sh --private` 搜尋「innovus postroute skew eco loop」。
