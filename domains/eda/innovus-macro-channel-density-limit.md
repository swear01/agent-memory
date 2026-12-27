---
title: "Innovus：macro 之間的 std cell 通道能縮多窄，以及把元件塞進 SRAM 外圈的結果"
scope: domains/eda
tool: innovus
status: active
updated: 2026-12-28
tags: [innovus, floorplan, utilization, macro, SRAM, channel, power-ring, soft-blockage, createSoftGuide, overlap]
---

情境：die 大半是 SRAM，std cell 只放在幾條長而窄的通道，想靠縮通道減少 die。Innovus 25.1，130 nm。

## 先確認量到的東西合法

- **縮通道的 fit check 過得太容易，先核對 row。** 只用 LEF 的 OVERLAP 框切 row，會在 macro 外框的電源環帶也建 row，多出大片假空間，整批結論作廢。要用 macro 的完整外框切。先用已簽核版本的 DEF 對帳：同樣的通道高度要得到同樣的 row 數與可放面積。
- **macro 重疊不會自動報錯。** 相鄰電源環疊在一起時，geometry、connectivity 和 LVS 都可能過。間距用 GDS 的實際外框（不是 LEF `SIZE`）計算，並解析最終 GDS，確認任兩顆外框交集為零。能不能共用電源環要先問提供 macro 的人。
- macro 靠近後，用 LEF 的 VDD／VSS pin 套上擺放方向，加上 DB 的 special wire，逐層檢查重疊與間距。
- 抽象 GDS 沒有電晶體層，DRC 乾淨不代表真實版圖沒有衝突。

## 使用率上限

- 擺放後的 CTS 與最佳化還會長約 4.5%（時脈樹、放大 cell、buffer）。擺放前的實際上限約 0.885–0.90；0.91 以上到 CTS 已有 cell 放不下。用「擺放前 95%」估 die 會太樂觀。
- 門檻隨設計和週期變，另一個設計列填充 88.4% 以下收斂過、88.8% 以上多輪修正都收不了。先跑只到 place opt 的試跑，用工具回報的使用率，不要用 LEF 面積換算（曾差約 2.6%）。
- 拿已縮小過的網表試，原始合成網表會直接超過 100%。
- 網表變小不等於能少幾列。低於某個列數後，瓶頸是時序，不是放不放得下。

## 試過沒有用的

- soft／partial blockage、halo、`createSoftGuide`：CTS 後一度較好，post-route 後反而更差，因為吃掉可放面積又讓線繞遠。A/B 要比到 post-route。
- 靠 useful skew 換面積：幾乎沒省。
- 換 macro 的陣列形狀、加寬 die、風車式排列：面積大約是 macro 外框加 row 面積，形狀改變幾乎不省。
- 加大 driver 去扛 700–900 µm 的輸出長線，效果有限；改移 pin 並換輸出 flop，見 [innovus floorplan cts pitfalls](innovus-floorplan-cts-pitfalls.md)。

## 微調

加寬一個 site 與加一列，每 µm² 換到的 std 容量相同，但加寬的步階細很多。前提是 macro 陣列的寬度允許。列數奇偶對 rail 極性的影響也見上述 floorplan 筆記。

# 把標準元件放進 SRAM 外圈的窄直條：省下的 die 不划算

想法：有些 SRAM 四周的電源環帶低層金屬是空的，把相鄰 macro 的外圈對齊成直條，放標準元件來縮 die。在一個數十顆 SRAM 的設計實跑佈局後否決。

| | 原擺法 | die −1.7% | die −3.7% |
|---|---|---|---|
| CTS 後不過的端點 | 48 | 58 | 62 |
| 繞線後不過的端點 | 210 | 350 | 574 |
| 繞線後 DRC | 0 | 15 | 352 |

- **原因是出口，不是空位。** 橫向出線層幾乎被電源環占滿，每條直條只剩極少軌道能把線帶出來；短路集中在離通道最遠的中段。直條填到 48% 就不夠用，把密度上限降到 20–40% 仍有 DRC。
- **工具會放錯東西。** 除了對外接線少的儲存陣列，它也把餘裕很小的管線暫存器和運算邏輯搬進去。
- **CTS 後的端點數看不出這個問題。** 三種擺法只差 14 個，繞線後才拉開。這類擺法要繞線後才下結論。
- **只算面積的排名過度樂觀。** 估算前先數每個區域在各層的出線軌道數。
- 電源骨架可以做到 DRC 0、開路 0。做法是每條直條加貫穿的低層電源線，並用整個形狀（不是中心點）比對既有接點，避免重複放 via。
- 沒試過：加寬 macro 間隙以增加出線軌道、只允許餘裕大的暫存器進直條。
