---
title: SCE 的 Innovus placement 與 CTS 抽樣去重
scope: projects/cvsd-final-sce
status: verified
updated: 2026-12-05
---

調 PMD 重抽 placement 時，先在 place 完成、CTS 開始前，將全部實體 instance 的名稱、cell master、座標與方向各寫成一列。以固定格式及字元排序輸出，對這份文字算 SHA-256，和同批及歷史 placement 比對。SCE385 的 48/49 與 50/47 兩種上下列配置，各自從 PMD .92 改成 .96 後，全量 cell 指紋仍逐位相同。若要取樣相異的 placement，遇到這種碰撞就換密度，省下整次 CTS 與繞線。若實驗刻意在同一 placement 改 CTS 設定，保留這個共用基準。

Innovus 25.10-p002_1 寫出的 `DBS/place.dat/SCE.place.gz` 是含建立時間與執行識別欄位的專有格式。原檔 SHA 可驗證複製完整性，同一佈局重存卻可產生不同 SHA，而且 `gzip -dc` 會失敗。SCE385 在 Innovus 內讀 `dbGet top.insts` 的 `.name`、`.cell.name`、`.pt`、`.orient`，以 Tcl `list` 形成每一列、`lsort -ascii` 排序。若輸出另行壓縮，雜湊要算解壓後的文字。

要判斷 CTS 後的樣本是否重複，在同一 post-CTS 階段再取一次 cell 指紋，並對照相同分析設定下的原生 CTS timing summary 與 SRAM low-pulse 報告（SCE 的 `TSUM cts`、`PULSE cts`）。SCE385 原 d3/d6 的 placement、CTS cell 指紋與兩行報告都相同。最後的時序裕量仍從繞線後的正式報告讀取。實測對照表在 `~/.local/state/sce385/HIST_PLACE.tsv`。[SCE385 實驗帳本](https://github.com/swear01/cvsd-final-sce/blob/main-codex/exp/goal/LEDGER.md)
