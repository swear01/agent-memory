---
title: "Innovus RC 抽取：IMPEXT-3082 漏抽、signoff 抽取失敗與局部時序查法"
scope: domains/eda
tool: innovus
status: verified
updated: 2026-12-28
tags: [innovus, quantus, RC, SPEF, IMPEXT-3082, IMPEXT-5016, EXTIQUANTUS-291, EXTGRMP-341, signoff]
---

實測版本 Innovus 25.10，`setExtractRCMode -engine postRoute -effortLevel low`。

## `IMPEXT-3082`：net 被抽取略過

- 連通性與 DRC 乾淨、SPEF 寫檔成功，仍可能有 net 完全沒有 RC。0 個 extracted component 不代表電阻為 0。
- 先查 `IMPEXT-3082` 訊息與 `<design>.opennet`，再查目標 net 在 SPEF 是否有含值的 `*D_NET`／`CAP`／`RES`。只列在 `NAME_MAP` 不算有抽到。也可用 `reportDelayCalculation` 看 wire R/C 是否非零（和 pin load 分開看）。
- 抽取前放一條已知抽得到的標準元件網當對照，才能分辨是整次抽取壞掉還是只有目標網被略過。
- 可試的修法（逐網驗證，其中有些幾何完全不變）：確認 wire centerline 接到 via 中心；分支接在主線中段時補明確的 T 節點；補片 `RECT` 的錨點移到 centerline／via 中心並反向補償相對座標；邊接改成正面積重疊。
- **macro 腳位的 net 一直被略過**：在既有 DB 上用 `defIn -nets` 增量替換時，接真的 driver、把腳位旁的 `RECT` 換成同形 `PATH`、centerline 穿過 via 中心、換原廠 via，全部疊加仍被略過。唯一成功的例子是從原始 DEF／netlist 完整重新 init，並把腳位旁兩段 `RECT` 換成 `PATH`。只有一條 net，未拆開哪一項是必要條件。
- 可選的 arc 查詢可能因 inactive view 報錯中止，要保留的 RC 先 `saveRC`。

## Timing 查詢

- `report_timing -begin_end_pair` 預設只回違例。查正裕量要加夠大的 `-max_slack`，再對照 fanout 確認端點數。
- 全域 begin/end 報告會把同起終點的不同支路合併。改 cone 前用 per-endpoint `report_timing -to ... -max_paths ... -nworst ...`（必要時加 `-through`）。
- MMMC 只啟用 setup view 時，`report_constraint -view <hold view>` 用預設 late 會報 `TCLCMD-997`。
- 多個 active view 可能讓同一個 clock 查詢回傳重複值。
- 同一份 RC 量第二個週期：先 `saveRC`，只改 SDC 的 period／waveform，`update_constraint_mode`、`update_analysis_view -latency_file` 重套 latency，再 `restoreRC`。並確認 SI 用的 clock 也更新：繞線後的串音延遲可能仍照舊週期算，slack 因此偏樂觀（曾差 126 ps）。

# signoff RC 抽取失敗：缺 RCgen 模型或 layer map

Innovus 25.10-p002_1。設計套件只附舊格式 RC 檔時會遇到：

- IQuantus high 回報 `EXTIQUANTUS-291`：只有舊 ICECAPS 模型，缺必要的 RCgen 模型。
- Standalone Quantus signoff 的內層回報 `EXTGRMP-341`：缺 LEF 層到技術層的映射。外層可能只顯示 `IMPEXT-5016` 與 `No such file or directory`，所以先讀內層 extractor log，判斷是模型、映射還是執行檔的問題。
- TQuantus medium 回 `NREX-87`／`NRIF-19` 時，同一個檔仍可能用 native detailed low 成功。可改用 low 繼續產出，但結果要標註實際的抽取引擎與 effort，並保留 medium 的錯誤碼。low effort 的結果只適合流程診斷。

要做 signoff 時，先取得對應製程的 RCgen techfile 與 CCL layer map，並在小型 routed DB 確認 signoff `extractRC` 成功，才採計 STA。

DRC 與 PG 的盲點見 [innovus postroute rc coverage drc blind spots](innovus-postroute-rc-coverage-drc-blind-spots.md)。

私人細節：用 `qmd.sh --private` 搜尋「innovus postroute rc coverage」。
