---
title: "Gate sim 的 clock gate 與 latch：STA 乾淨卻脈寬違規、卡死或 latch setup violation"
scope: domains/eda
status: active
updated: 2026-12-28
tags: [clock-gating, ICG, latch, width, compile_ultra, specify]
---

# Gate sim 的 clock gate 與 latch

共同原因：合成把 clock 當理想網路，clock gate 的 CK→輸出延遲算成 0；SDF 模擬有算。合成 0 違規的 netlist 也要先過 gate sim 再投入 APR。

## 合成後就有上千萬筆 `$width`，或整個卡死

- 常見於 `compile_ultra -gate_clock`。各 pattern 的違規筆數完全相同，代表 reset 後、讀到輸入前就卡住。違規主要報在**被閘控的 flop**，要往前追它的 gate 和 fanout。也有 0 violation 直接卡死的：gate 延遲超過週期，脈衝傳不出去。
- 成因：SDC 的 `set_dont_touch_network` 穿過 gate，DC 不能在閘控後的 net 加 buffer；`set_ideal_network` 只到 gate 為止，輸出端以完整負載和 wire-load model 算延遲。小 gate 推數十個 sink 就可能和週期同級。
- 快速檢查：gate sim 前從 SDF 列出所有 gate 的 CK→輸出延遲最大值，和週期、最小脈寬比。
- 做法：
  - 約束可以改時，合成階段把 gate 輸出的 clock net 也設成 ideal network，交給 APR 前拿掉，讓 CTS 穿過 gate 建樹。
  - 約束不能改時，拿掉 `-gate_clock`，只在需要處手放 gate（代價是面積），並調驅動大小、限制每顆推的 sink 數。大小沒有單調規則：有設計要換最大級才過，也有較大級卡住、小一級通過。每種都要跑。
  - 改 RTL 前可先在 netlist／SDF 副本換 cell 與延遲，驗證假設。
- layout 會重建 clock tree，這種失敗不能推論到 post-layout，要另跑 post-sim。
- 自動腳本用名稱找 gate 時，前後都留萬用字元；CTS 可能改名（後綴 `_clone`）。

## Latch 發出的資料晚到

- 症狀：gate sim 在 DC 說 MET 的端點報 setup violation，只有部分 pattern 觸發，換合成設定或 seed 只會換一個端點。
- 原因：latch 的 G 被 gate 延遲，比 DC 以為的晚打開，剛打開就被讀走的路徑因此變慢。
- 事先找：`report_timing -from <latch G>`，slack 扣掉 SDF 裡 gate 的 CK→輸出延遲。gate sim 全過仍可能有端點為負，只是測資沒踩到。

## Post-layout 的 latch 提早關閉

- SDF 有列 gate 的下降延遲，但 cell model 的 `specify` 只宣告 `posedge CK` 路徑，模擬時輸出與 CK 同時落下，latch 透明窗比 STA 認為的短。annotation 整體成功不代表 rise 和 fall 都有對應的 path。
- 判別：從 SDF 逐弧累加 clock 與 data，拿掉這筆下降延遲後，預測和波形對得上就是它。cell model 會依自己的精度逐弧取整，重算也要逐弧取整；testbench 改用更細的精度沒有用。
- **先預檢再跑長模擬：** 每顆 latch 的 D 到達時間，對「扣掉 gate 下降延遲後」的 G 關閉時間算裕量。負 3–4 ps 也真的會失敗；預檢全過的 DB，post-sim 也乾淨。
- 有效：把 ICG 拆成一顆獨立 latch 加一顆 AND，延遲落在模擬有建模的 cell 上，setup 幾乎不變。可在 CTS 前整批做，要查 AND 的 max transition。
- 可用但有代價：從 placement 起就對 latch 的 G pin 加夠大的 setup uncertainty，post-route 才加太晚。新增 latch 陣列時確認約束涵蓋新的 instance 名稱。
- 無效：放大 latch 資料端的 driver（數十顆共用同一棵 launch tree，只會加重上一級）；在 gate 輸出插 buffer（latch 修好了，但真實開啟時間延後，latch 出發的 setup 大幅變差）。

## Enable 太晚：0 violation 但資料錯

ICG 的 E 端 setup 只差幾 ps，gate 就可能多出或少掉一個脈衝，沒有任何訊息。每一支 E 都要 slack ≥ 0。逐個 ICG 數輸出脈衝，和放寬週期的正常模擬比，找第一個數量不同的。

- 先改 RTL 或合成約束，見 [clock gate enable setup wall](clock-gate-enable-setup-wall.md)。
- 佈局後只差幾 ps：讓 launch flop 的 clock 早一點（同一個 gate 根的獨立小 leaf，重查 hold），或放大 E 的資料路徑。把 launch 往後延會更糟。

RTL 手放 clock gate 時零延遲模擬跑不完，見 [rtl sim hand instantiated cells race](rtl-sim-hand-instantiated-cells-race.md)。

相關：[gate level sdf sim debug](gate-level-sdf-sim-debug.md)
