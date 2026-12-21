---
title: CVSD SCE 交件後重匯 SDF 與重現實際時脈
scope: projects/cvsd-final-sce
status: verified
updated: 2026-12-21
---

有些 SCE 候選的 APR 報告與 post-sim 各採不同週期。驗證封包時，從乾淨解壓的 `final` 還原資料庫，記錄 `i_clk` 週期與 `getDelayCalMode -SIAware -quiet`，再直接 `write_sdf`。排除 DATE 後比較交件 SDF 的內容，並把重匯的檔案實際代入 post-sim。SI-aware delay 會隨週期改變。v2 在 2.95 ns 重匯時有 9,375 個 delay entries 改變，PAT0 開始出現 timing violations。只恢復 1.81 ns 再匯出，即與交件版本相同。SCE343 的匯出流程已把 `SDFSI=0` 設為預設，使 finish、匯出及存檔使用一致模式。每個新封包仍可用上述重匯比較確認。[v2 稽核紀錄](https://github.com/swear01/cvsd-final-sce/blob/5214ffa9fe5e151ae84608d9b0093d7ebbd155c1/exp/goal/LEDGER.md) · [SCE343 匯出設定](https://github.com/swear01/cvsd-final-sce/commit/33d3353604c204083c126a1045e68590e3e275ed)

SCE343 實測 `SDFSI=0` 的封包在另一個 Innovus 程序還原後，仍為 2.95 ns、SI-aware false。從還原的 DB 重匯，與同一路由在 1.81 ns、2.95 ns 的兩份獨立匯出，三份 SDF 排除 DATE 後的 SHA-256 相同（`cc879a58…`）。但打包程序在 `saveDesign` 後又做 RC extraction、timing 與實體檢查，才寫出 `pkg/chk`。這一份和乾淨還原版的有效 netlist 相同，290,629 筆 timing entries 中仍有 664 筆不同，含 223 筆 SETUPHOLD。差異的具體成因仍待隔離。新封包應在另一個 Innovus 程序還原交件 DB，比對排除 DATE 的 SDF 與 netlist，再以預定交件的 SDF 跑申報週期的 post-sim 與 SRAM 脈寬檢查。此比對只驗證了匯出差異。原始紀錄在 valkyrie 的 `/tmp/sce343-private-pkg.engasNMJ/comparison.txt`、`pkgdb.out` 與 `restore.out`。

驗證私有 APR 封包能否搬到另一台主機時，先將 DB 中連到原工作目錄的 LEF、timing library、cap table 與 RC tech 檔複製成包內實體檔，用相對路徑列 SHA-256。把封包解到別台主機的新目錄，核對封包與檔案清單，再用全新 Innovus 還原。先讀回已存的時脈與 SI 模式，保留原值重匯。用 `report_analysis_views` 核對 timing 與 RC 的實際載入路徑，用 restore log 核對 LEF 取自新位置。逐檔比較功能 netlist、含電源接腳的 PG netlist 與 SDF。SDF 只略過 DATE，兩種 netlist 只略過檔頭的主機、生成時間與輸出命令註解，其餘內容逐位元組核對。SCE351 的 ready178 私有包從 mazu 移到 valkyrie，9 個技術檔均與清單相符，三份重匯檔案均只有上述 metadata 改變。原始清單、載入路徑與差異在 `~/.local/state/sce351/v098/harvest/tgd1_gate/ready178/portable/` 的 `library.sha256`、`views.rpt`、`replay.out.gz` 與 `semantic-diff.txt`。

評估接近 SRAM pulse 下限的申報週期時，保留官方 TB 的完整回歸，再用同一 netlist、SDF 和 cell models 另跑只將 TB precision 改成 1 ps 的診斷。官方 TB 用 10 ps precision 對 `#(PERIOD / 2.0)` 每半拍取整。宣告 1.79 ns 時，VCS 的實際時脈是 1.80 ns。用被動 monitor 量根時脈和每個 SRAM CK 的 high/low，報告明列宣告與實測週期。v2 的 trunk＋ready ECO 在這兩個 TB 跑 PAT2 都得到 42,884 cycles 和零 timing violations，但 28 個 SRAM 的最短 low 分別為 914 ps 和 909 ps。相同功能結果可能掩蓋這 5 ps 脈寬差。實測存於 valkyrie 的 `/var/tmp/xm-duty-gpt/release/{decl179,exact179}/pat2/result.json`。

### Finish 之後才出現 setuphold

若 prefinish 的 G2 與 post-sim 都過，交件 SDF 卻有新違規，先取 finish 紀錄的 `QNSWAP` 清單，逐 instance 比對前後網表。對同一個自然 pattern 找到第一個失敗 edge，比較兩版的 launch CK→Q、資料路徑與 capture CK，並在 tar 解出的 DB 上重測 G2。SCE389 的 98-row 版本只將 `msave_reg_3_` 由 EDFFX2 換成 EDFFX1，因為當時整個 EDFFX2 類別沒有使用 QN。捕捉端和時脈接線都未改，launch Q 仍晚了 153 ps，使下游 D 晚 168 ps；同一拍的實測 setup margin 從 +137 變成 −31 ps。

若該級需要保留驅動強度，可在 finish 前找一個確實使用 Q、QN 且有足夠裕量的同功能 donor 調整 drive。另一個已驗證的情形是 enable 由 TIEHI 單獨驅動且 QN 未用，可改為合適的單 Q flop，先證明時序邏輯功能等價。修改後重跑正常 finish，確認 QN audit 無待修 master，並用實際 tar 的 G2、SDF raw timing log 及 ICV/LVS 驗證。在這兩種修正的 98-row tar 上，同一個先前失敗的 edge 均恢復 +137 ps。[前後波形與正式 tar 檢查紀錄](https://github.com/swear01/cvsd-final-sce/blob/79605285f8b99110aee6c2228073fa3f5c8e2262/exp/goal/LEDGER.md)

### 自製 testbench 寫死的 SDF 路徑

`tb_adv.sv` 的 `$sdf_annotate` 寫死 v23.1 的 `SCE_pr.sdf`，換 netlist 後仍會標到舊 SDF。v4 因此 13/13 timeout。v3 當時沒有 timeout，但它的 13 筆 adversarial post-sim 結果也是用錯的 SDF 測的，不能當證據。每次換版本都要從 VCS log 核對實際載入的 SDF 路徑與 annotation 錯誤數，PASS 本身不能證明標對檔案。`flow/v4/adv.sh` 會先改寫路徑再編譯，修正後 v4 為 13/13 PASS。
