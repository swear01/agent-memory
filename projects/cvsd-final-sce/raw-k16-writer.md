---
title: CVSD 24-bank RAW 的 K16 祖先圖寫入
scope: projects/cvsd-final-sce
status: active
updated: 2026-11-29
tags: [sce, raw, k16, sram, timing]
---

排 RAW p0 的 K16 unary map 時，先用已知欄位及合法 delta 包絡決定 word 的活期與最後可能貢獻，再按固定欄位分配累積槽。四欄位置可正規化成 16+2×lane+delta，範圍 0..38。其絕對起點的低位只有 0/8/16/24，對齊後只牽涉相鄰兩個 32-bit words。每帶 64 B、八帶用滿 512 B RAW 孔位，絕對地址用 band、帶內 word 及低三位 111 拼接。

- 維持原 S3 g1…g7、g0 的連續日曆時，兩個邊界會在接新群時仍留兩個舊 quartets。須保留 24+8 個六位 delta、三個 bitmap words、兩個 directory halves 和兩個完成 packets。驗真 pre-edge 容量、W 先於任何 R、地址共用群及 t+2。改編碼延遲後重跑最後一帶，RAW 已排空會改寫入時槽。
- 發到 SRAM 的 owner 控制提早一拍預解，再由局部註冊副本各自驅動 D、A、WEN/CEN。用原 Liberty 量兩顆宏共有的 A mux 及 CEN setup。固定槽輸出直接套理想負載曾通過，但共用有效位經邏輯和緩衝後到真 CEN 的 setup 仍差 1.121 ns。用實際發送 FF、真接腳與雙角報表核對修正。
- 目錄 F 的絕對欄基數是 24×group，低三位已知。把 0/12 兩個 tap 按八像素量化，先確定高位基數與低位 carry，再加 delta 高位。多一拍時重排目錄保存與完成，驗實際 gate W 接回首刀，勿直接重用先前讀取日曆。
- 接腳驗證要分清控制 FF 發命令、SRAM CLK 實際取樣及 IQR 擷取。原廠 1K 在命令取樣後、下一上升沿前已更新 Q，W 也有 write-through。若把實際 macro 取樣當作 t 並等到 t+2 才送 Q 給 IQR，可能掩蓋後續 W 覆寫。RAW p0 的首例是 PAT2 e52 row0/x0，82 蓋掉 81。把 CAP 提前一拍、IQR 只擷取上拍 RAW R 後，四圖在原廠模型重播相符。換成 enable FF 要重查 Q→D，EDFFHQX2 零線即失敗，HQX4 的正裕量仍很小。 [同次功能、原廠模型與零線報表](https://github.com/swear01/cvsd-final-sce/blob/main-codex/exp/goal/LEDGER.md)
- 若已確認原廠 Q 在實際命令的下一物理沿前可見，停拍可讓 SRAM 繼續走鐘、CEN 關閉，並同時保持 IQR、待收讀值旗標、phase 與 writer。恢復拍先讓原 IQR 供消費，再擷取仍留在 Q 的值。只停 READ_RETURN 或只遮 CEN 會破壞同拍的舊 C 及新 U 或 map 提交。原 valid 直接遮罩受 TA 的輸入 setup／hold 約束；先註冊接受位，再量 CEN 與 gate 後的命令及捕捉時鐘。已驗功能停拍的閘控版本仍須通過實體時序與面積。

實測與重播索引見 [RAW p0 K16 gate、1.780 ns 局部時序與 SRAM 腳位](https://github.com/swear01/cvsd-final-sce/blob/34a626bb09618b3a520233a76be0d32604186828/exp/goal/LEDGER.md)。

## 重用 CK95 與 F95

前掃跳過左側 96 欄時，CK95 保存完整掃描同列 x95 的最小成本與右前驅勝出位，F95 保存該欄在 K16 帶首的祖先。兩者須來自同一個已發布的 full epoch。右候選成本要用當刀上一列 x96 的成本與正確列的像素重算。若原先由右前驅勝出，重用時必須同時滿足兩項條件。右候選成本須等於舊 M95，且上一列此刀的 F96 等於同列完整掃描留下的 F95。每帶第一列的 F96 取身份欄 96。若原先由 U 或 L 勝出，U/L/R 的同分優先序允許右候選成本等於舊 M95。只有更低才會改變該選擇。

在 x96 群組接受前檢查上述條件。任何一項失敗，都要作廢這次 skip 的修補資料並重跑完整前掃，再交給 traceback。串流讀取若會先覆寫 upper row 的 x95，須在覆寫前保存像素供成本比較。實作見專案的 `exp/area/sce255-24k-raw/rtl/forward_checkpoint.svh`。SCE284 的 `exp/area/sce284-forward-skip/check_skip.py` 用獨立 scalar DP 核對 `K284CK` 的列、右候選成本、F95 與 guard 決定。

## 移動 compact63 的 skip 邊界

完整掃描選定邊界 B 後，沿用該 epoch 的 skip 都用同一個 B 做逐列成本與祖先檢查。選 B 的策略只影響能省多少拍，每列是否可重用仍由 guard 決定。

B 從 96 移到 120 時，bitmap 的四個修補槽隨 q=x+ancestor 平移六個 bytes，從 k22..25 變為 k28..31。prefix 的頁碼 P 則從 bit `5*(P-1)` 開始，須逐位重算。B120 的 k56 保留舊 byte 低六位，高兩位取 C15[1:0]。k57 為 `{C16[4:0], C15[4:2]}`。用合法的 C16=16 檢查 k57[7]，可發現把 C16 截成四位的錯誤。

整機檢查要追到實際查詢的祖先。SCE293 的 `directed-26` 把每列像素向右循環移 26 欄，p5 band 1 查 x126 得到 127，直接解未修補的 SRAM 回值會得到 126。同一輸入也有回值改變但祖先相同的查詢，可用來區分兩種覆蓋。固定資料產生器見 `exp/area/sce284-forward-skip/fixture.py`。
