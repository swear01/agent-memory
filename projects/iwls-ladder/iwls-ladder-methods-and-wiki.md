---
title: IWLS ladder 合成方法與 Wiki 更新
scope: projects/iwls-ladder
status: active
updated: 2026-12-22
tags: [IWLS, wiki, seed, butterfly, handoff]
---

## 續跑與方法索引

[100 題方法索引](https://github.com/swear01/iwls-contest/blob/main/ladder/METHODS.md)整理歷輪正負例與重建方式。
- 續跑先查 `ladder/HANDOFF.md`。
- 用 `python3 scripts/seed_history.py ex258 --depth 17 --details` 找既有架構和座標，避免把 ABC 參數掃描當成新架構。
- 第十四輪後期的 `closing`、`fusion`、`neighbor` 可用 `gen/replay_mix.py` 從實驗目錄重跑，圖合併受讀入順序影響。
- 第十五輪以 `experiments/2026-seed15/final.tsv` 續跑，`ladder/FRONTS.tsv` 仍是第十四輪基準，`seed_batch.py` 要傳 `--before`。後續輪次先確認 `ladder/HANDOFF.md`。
- `--skew` 允許最後一層接不對稱子樹，與原本的搜尋各有贏的深度，應逐點取優。ex240 證實共同深度改變會讓面積縮小而模擬分降低，需分列固定與模擬分。

## Wiki 更新

[Wiki](https://github.com/swear01/iwls-contest/wiki) 有獨立的 `iwls-contest.wiki.git` 與 `master` 分支。只更新主 repo 不會同步 Wiki。
- 更新成績時核對首頁、方法、圖表、逐題分數、分析與重跑頁，推送後重新讀回。
- 固定分與 13 隊重建共同前緣的模擬分分開報。後者保留超出凍結最深上限的未受支配點。
- IWLS Wiki 首頁保留使用者偏好的 5 × 20 深度面積階梯圖，依 ex200–299 排列，按分數排序的散點圖放 Results。
- Wiki 的 `_Sidebar.md` 要依「成績總覽、合成研究、實驗紀錄」分區，按題號跳轉的 10 組放進可展開區。
- 用 `python3 scripts/wiki_fronts.py experiments/2026-seed15 --out run/wiki`（輪次隨資料調整）核對固定目標，並產生總圖與每十題一頁的放大圖、逐深度表格。
- 更新逐題成績時保留題號到 `Fronts-280#ex286` 這類連結。

## Butterfly 與真值核對

[ex285–289](https://github.com/swear01/iwls-contest/wiki/Butterfly) 自控交換保留置位數，但 f(16) 和 f(32) 都等於 2048。必須使用原始 key、層內快照並略過缺搭檔的線。用 `python3 scripts/butterfly_audit.py --out run/truth.tsv` 核對原始真值和參考實作。

## 舊盲測目錄與多模型分工

- 舊盲測目錄已移除，直接在 iwls-contest 執行 `python3 blindid/verify_results.py` 重驗初答和修正結果。
- 同一輪多模型檢查時，Pi 的 DeepSeek 指定 `opencode-go/deepseek-flash`（V4.1 Flash），其餘為 Claude Opus 5.5 和 GPT-6.3 Astra。先獨立列式再交叉檢驗。
- 規格清楚的實作與測試優先交給 Pi 的 DeepSeek V4.1 Flash，明列範圍、命令和驗收條件。架構、困難除錯、最終審核由主線或強推理模型負責。
- 批次生成後跑 `scripts/seed_batch.py`，保留完整檔案，只回傳改善點與例外。全輪計分與最終等價複驗仍須完成。合併里程碑再更新 Issue #2。
- 續跑時每輪更新 `ladder/HANDOFF.md` 的目標、最佳結果、已試方向、路徑與驗收指令。按實測增益或新假設選少量方向；久置長上下文用短交接開新 thread，避免批量喚醒。
