---
title: "Innovus 高密度設計差幾十 ps：試過沒用的手段（含外部 LP 擺放）"
scope: domains/eda
tool: innovus
status: active
updated: 2026-12-28
tags: [innovus, timing-closure, path-group, useful-skew, clock-gate, placement, LP, guide, region]
---

情境：cell 密度約 0.85 以上、多顆 SRAM，reg2reg 最差約 −50 ps、數百個 endpoint 為負，修掉一群下一群就露出來。結果多為 Innovus 25.10 繞線後的數字，換設計要重測。怎樣比較才有效見 [innovus floorplan cts pitfalls sampling](innovus-floorplan-cts-pitfalls-sampling.md)。

| 手段 | 結果 |
|---|---|
| 所有 reg2reg path group 加暫時的負 slack adjust | −0.10 或更負：TNS 變差或 hold 違例。−0.06：TNS 小好，深尾巴幾乎不動 |
| soft guide 把 launch FF 和下游邏輯拉近 | 被導引的 path 變好，周圍被擠開，總 TNS 變差；換 placement 結果可能相反 |
| 用 LP／線長模型重排關鍵 cell | 每輪冒出新違例，不收斂；只有一兩成 cell 落在 guide 裡 |
| 硬釘上千顆 cell | WNS 從 −30 變 −154 ps |
| 兩份 placement 各取較好的區域拼起來 | 過 CTS 與最佳化後輸給兩個原本 |
| 固定 FF 位置後增量重擺 | 一次大好，換兩份 placement 都變差，只是另一次抽樣 |
| 關掉 clock gate merge（`cts_merge_clock_gates`） | ICG 全留下，enable 掉到 −1.7 ns |
| 替每顆 capture FF 指定 insertion delay | 最差 path 小好，ICG enable 和輸出變差 |
| 繞線後放大 launch FF 或整條 path 的 cell | 繞線前轉正，legalize 加重繞後更差 |
| 複製 FF 分擔負載（繞線後） | 旁邊沒有合法位置，放遠了延遲暴增。回到 RTL 或 placement 前做 |
| 封掉一個 row 再 `refinePlace -eco` | 動到數千顆無關 cell，掉約 1 ns。要少 row 就重做 placement |
| 違規 net 整批抬到高層金屬重繞 | 弱 driver 推更長的線加 via，明顯更差。只對少數關鍵控制線有效 |
| 收尾時重跑 CTS | 違規重新洗到全晶片 |

## 比較有用的方向

- 先看最差的 40 條 path 屬於幾個 family。分散在約 10 個互不相關的 family、彼此只差十幾 ps，就是 RTL 的地板，ECO 只能推進 1 ps 左右。
- 放大前先數 fanout：只有 1–5 個 sink 時問題是線長，放大和分流都沒用。
- 負載分散在 200 µm 以上時，一個 guide 框不住兩端。在 RTL 依消費端分群複製暫存器。
- 早到的 ICG 分支會讓上面的 capture FF 少掉約 90 ps。能證明功能相同時，把那組 FF 移回一般 clock 分支；不能只看 slack 就拿掉 gate。
- SRAM 讀到暫存器之間沒有邏輯仍不過時，改 RTL 邏輯沒用。延後 capture clock，或把 capture flop 放到 Q pin 旁，見 [innovus sram q receiver regions](innovus-sram-q-receiver-regions.md)。

# 在 Innovus 外用 LP 解關鍵元件位置再餵回去

想法：用線長×延遲模型解出關鍵路徑元件的位置，再讓 Innovus 照著擺。兩種餵法都失敗：

- **soft guide（前 10 群再加硬 region）**：只有 12–19% 的元件照做，p90 偏離約 200 µm；兩個 seed 的 post-route WNS 和對照組互有勝負。
- **固定 1638 顆元件在解出的座標**（合法化誤差 1.6 µm 內）：−154 ps、663 個失敗端點；對照 −30 ps、187 個。

原因：模型沒有 CTS 後的 clock skew，也沒有後續最佳化會換尺寸、插 buffer；固定元件又拿走工具調整的空間。

只替最差約 50 條路徑設初始位置的小規模做法沒有試過（未驗證）。

## 求解器的假成功

第一次解報告「只剩 1 條路徑修不好」，實際是 1880 個節點有 1759 個塌到 (0,0)：該格被 SRAM 蓋住，密度檢查卻略過了它。修正後仍有四成路徑超出預算。

信任解之前檢查：總線長是否合理（該例掉到原本的 0.2%）、不重複座標數、每一格的密度（含被 macro 蓋住、容量為 0 的格）。

相關：[innovus postroute eco closing](innovus-postroute-eco-closing.md)、[innovus high density collapse](innovus-high-density-collapse.md)

私人細節：用 `qmd.sh --private` 搜尋「innovus high density timing dead ends」。
