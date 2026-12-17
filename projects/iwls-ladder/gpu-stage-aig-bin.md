---
title: IWLS ladder 合成方法、前緣驗證與 GPU 階段排錯
scope: projects/iwls-ladder
status: active
updated: 2026-12-17
tags: [IWLS, transcripts, AIG, GPU, polish_compare, AIG_BIN, athena, seed_history, butterfly]
---

## 合成方法與 Wiki

[100 題方法索引](https://github.com/swear01/iwls-contest/blob/main/ladder/METHODS.md)整理歷輪正負例與重建方式。續跑先查 `ladder/HANDOFF.md`，用 `python3 scripts/seed_history.py ex258 --depth 17 --details` 找既有架構和座標，避免把 ABC 參數掃描當成新架構。第十四輪後期的 `closing`、`fusion`、`neighbor` 可用 `gen/replay_mix.py` 從實驗目錄重跑，圖合併受讀入順序影響。

[Wiki](https://github.com/swear01/iwls-contest/wiki) 有獨立的 `iwls-contest.wiki.git` 與 `master` 分支。只更新主 repo 不會同步 Wiki。更新成績時核對首頁、方法、圖表、逐題分數、分析與重跑頁，推送後重新讀回。固定分與 13 隊重建共同前緣的模擬分分開報。後者保留超出凍結最深上限的未受支配點。

IWLS Wiki 首頁保留使用者偏好的 5 × 20 深度面積階梯圖，依 ex200–299 排列，按分數排序的散點圖放 Results。Wiki 的 `_Sidebar.md` 要依「成績總覽、合成研究、實驗紀錄」分區，按題號跳轉的 10 組放進可展開區。用 `python3 scripts/wiki_fronts.py experiments/2026-seed15 --out run/wiki`（輪次隨資料調整）核對固定目標並產生總圖與每十題一頁的放大圖、逐深度表格。更新逐題成績時保留題號到 `Fronts-280#ex286` 這類連結。

第十五輪以 `experiments/2026-seed15/final.tsv` 續跑，`ladder/FRONTS.tsv` 仍是第十四輪基準，`seed_batch.py` 要傳 `--before`。後續輪次先確認 `ladder/HANDOFF.md`。`--skew` 允許最後一層接不對稱子樹，與原本的搜尋各有贏的深度，應逐點取優。ex240 證實共同深度改變會讓面積縮小而模擬分降低，需分列固定與模擬分。

[ex285–289](https://github.com/swear01/iwls-contest/wiki/Butterfly) 自控交換保留置位數，但 f(16) 和 f(32) 都等於 2048。必須使用原始 key、層內快照並略過缺搭檔的線。用 `python3 scripts/butterfly_audit.py --out run/truth.tsv` 核對原始真值和參考實作。

## GPU 階段被誤判成本機沒有 GPU

`iwls-ladder` 的 GPU 階段 `scripts/polish_compare.py` 有兩份副本，行為不同，先確認跑的是哪一份：`~/iwls-contest/scripts/` 這份從 `$AIG_BIN` 找引擎（預設 PATH 上的 `aig`）、沒有主機檢查；`~/aig-round6/iwls-sem/scripts/` 那份是舊版，`DEFAULT_AIG` 指向 valkyrie 的 worktree build，而且第 167 行有硬寫的主機白名單 `("valkyrie", "cthulhu", "mazu")`，在 athena 會直接 `parser.error("GPU runs need a GPU host ...")`。athena 有 CUDA 建置的引擎 `$HOME/AIG/build/aig` 但 PATH 上沒有 `aig`，所以用新版副本但沒設 `AIG_BIN` 時，子程序直接 `[Errno 2] No such file or directory: PosixPath('aig')`，`jobs.tsv` 記成 `gpu_error`、0 candidates。2026-12-14 的 udiv session 因此寫下「athena 無 GPU、腳本拒收非 GPU 主機」——athena 其實是 RTX 4090（driver 620.70.10、CUDA 13.5、24 GB），「拒收」只發生在舊副本。

正確跑法，並在 `gpu_error` 時先檢查這行再下結論：

```sh
AIG_BIN=$HOME/AIG/build/aig python3 scripts/polish_compare.py run/sel.tsv run/gpu-x --caps vbs6
```

驗證方式：`jobs.tsv` 的 status 要是 `ok`、`verified` 等於 `candidates`；`nvidia-smi` 應看得到 RTX 4090；引擎的 CUDA 連結用 `ldd $HOME/AIG/build/aig | grep cudart` 確認。實測 udiv 的 ex265/267/269 三個前緣種子，3.4 GPU 秒就讓 ex267 前緣 381@10→356@10、ex269 2424@14→2256@14。

每個家族收工前都該把前緣最淺幾階丟進 `--caps plus` 與 `vbs6` 各掃一次，不要因為產生器已經做完就跳過：2026-12-14 補跑 fp8、dot/矩陣/FMA、isqrt 共 20 題（每題前緣最淺 4 階、78 個種子），只花 193 GPU 秒、1850 個候選全數 `&cec` 通過，家族平均就從 60.95/74.37/77.05 升到 64.71/79.59/77.52（合計 +66.12）。增益集中在淺段已經是手工解、中深段還沒 GPU 收面積的題（ex251 +13.61）；淺段本身就在下限的家族（isqrt 的 cofactor）只有 +0.47。

GPU 主機是 valkyrie / mazu / cthulhu / athena；鎖 `/tmp/aig-ge-gpu.lock` 是每台機器各自的檔案，只互斥同一台機器上的 worker，跨主機不互斥。`PLAYBOOK.md` 原本只列前三台，這是誤判的另一個來源；已補上 athena 與 `AIG_BIN` 說明。

前緣記錄用 `scripts/front_report.py`（只讀已登記的 `points.tsv`，不寫入），產出 `FRONTS.md` / `FRONTS.tsv`：每題每個深度上的最小 AND、是哪個 `src`（家族/旋鈕/GPU 分支）做的，分數與 `fam_gap.py` 同一算法。收 GPU 點用 `scripts/import_gpu.py <rundir> [--prefix P]`：預設把 `src` 記成 `P/<分支>`，P 取自 run 目錄名（`run/gpu-udiv` → `gpu-udiv`），已存在的檔案會跳過；修掉之前硬寫 `gpu-mulsq/` 的來源標記錯誤。

2026-12-14 夜間的全庫平滑輪：100 題 × 10 個深度種子，其中 3 個最淺的用 `--caps vbs`（VBS 每個深度都切一次）、其餘用 `--caps plus`，分兩台 RTX 4090 各跑一半。20,352 個候選全部 `&cec` 通過後才算分，官方口徑 63.14 → 64.48、前緣階數 11.1 → 13.0、93/100 題有進步。

要讓階梯變平滑，槓桿是**在每個 VBS 深度都切一次**（`--caps vbs`）而不是增加種子數量或打磨時間：`vbs6` 只切 5 個深度，`plus` 切「種子深度 + {0,2,5,10,20}」，兩者都留著大跳階。種子要涵蓋不同深度（`scripts/build_seeds.py`），且 tag 必須唯一（`polish_compare` 以 (arm, bench, tag) 判重，重複深度會直接拒收整批）。

同輪修掉：`ladder/ex275/points.tsv` 有 25 個點指向 `/tmp/isq/`（session 暫存），只有 athena 有、別台跑 GPU 會 `seed is missing` 整批失敗；已搬進 `ladder/fam/ex275/aig/isq/` 並改寫路徑。登記點的檔案必須放在共用 home，不能留在 /tmp。

bf16 sine 的語意結構也已驗證可行（`gen/fptrig_proto.py`，0/65536）：34 位小數的每指數 2/π 常數、8×36 乘法、Q24、四項級數；三項會錯 6 個輸入，且不需要 leading-zero 正規化。

bf16 sine 的語意資料通路（2026-12-14，`gen/fptrig_proto.py` + `gen/fptrig_aig.py`）：定點模型 0/65,536 逐位元正確，AIG `&cec` 通過，面積 17,721@288 → 14,895@237（表解是 31,198@29，VBS 7,892@358）。三個會改變做法的數字：約化常數要 **34 位小數**（26 位錯 60 個輸入）、級數要**四項**（三項錯 6 個）、**不需要 leading-zero 正規化**。兩個看似有利的方向實測為零：quarter-quadrant octant 需要 (cos±sin)/√2 反而更貴；Booth radix-4 因為負 digit 要在執行期補數（每個 pp cell 多一個 XOR），淨值接近零。這個 class 的地板約 **14k AND**：逐位元正確逼出 K=26/Q=23，而一個 partial product ≈ 8 AND。真正的收益來源是**每級 Horner 用不同的 accumulator 尺度**（內層誤差被 t ≤ 0.25 衰減），不是拓撲。

fp16 sine（ex226，`gen/fptrig16_proto.py` + 格式參數化的 `gen/fptrig_aig.py`）：0/65,536、`&cec` 通過、14,132@419（bf16 版 11,541@348），ex226 分數 31.94 → 40.55。兩個可直接沿用的結論：(1) **fp32→fp16 的兩段捨入不需要模擬**——全輸入量測顯示真值最接近 fp16 tie 的距離是 2^-21.0 ulp，而 binary32 那一跳最多移動 2^-24 ulp，所以單次 11-bit 捨入就是正確的；反而「模擬不夠寬的中間 hop」（20 bit）會錯 42 個輸入，比不模擬更糟。(2) 格式參數化的關鍵是約化常數用 `2^(p−ULOG)`（ULOG = 乘數 MSB 的 log2，bf16 = 7、fp16 = 10），那個 −ULOG 讓 mod 4 合法，改格式時不能省。

評估語意 seed 時，先用固定 VBS 檢查它能改善哪些深度。單一算式的面積估計不能排除整個函數。ex207 的全精度 sin/cos 除法成本過高，但折疊 2/π 餘數後，依前導零、象限和高位分段，直接對可達的低位擬合整數直線，再用稀疏 XOR 修正少數例外，已能優於凍結 VBS 的最小面積。對 exp 類先試可達輸入的捨入門檻，表過大再試相同的分段線性法。先跑全域模擬，再用 ABC `&cec` 對原始 truth 與 `print_stats` 複驗，通過才送 GPU。[產生器與實驗證據](https://github.com/swear01/iwls-contest/issues/2)

以下精度需求僅適用於直接計算商的架構。含除法函式的精度傳播：商的相對誤差 = 分子分母兩條鏈的相對誤差相加，所以兩條都要 ~2^-26 relative。tan 的 tie 統計最緊 2^-18.1 ulp（= 2^-26.1 relative），sine 只要 2^-24.5；實務後果是 Q 23→26、常數 32→38 位、且各級 pp 截斷必須關掉——sine 那套便宜截斷不能搬到任何含除法的函式（用 sine 的截斷時，常數加到 42 位仍固定錯 2 個輸入）。tan 的極點無害（max |tan| = 6.2e3，指數欄位只到 139，不需要 inf mux），符號是 `r ^ q0` 而不是 `r ^ q0 ^ q1`（n mod 4 = 2 映回 +tan(r)，因為 tan 週期是 π）。

面積掃描（2026-12-14，20 題 log/root/reciprocal，179 個候選全 `&cec` 通過）：官方口徑 64.82 → **65.54**、面積比中位數 1.543 → **1.477**、17 題有進步（ex233 +11.7、ex215 +9.0、ex237 +5.3）。三個真正有效的旋鈕，順序比變體重要：(1) `&dch` + `&deepsyn` 要放在**深度上限映射之前**（同深度 −15~25%；`&if -D L` 才是深度上限，`-K` 是 LUT 大小，常被搞混）；(2) bipartite 子表用 BDD mux 建（power −10%、log −7%）；(3) 砍定點寬度（fp16 log −18%），但必須配 BDD mux 才有效，bf16 只 −3%（那裡是加法器/移位器吃面積）。被量測否決：truth 表通用 ABC（ex225 63,112@57，10x 差）、近 1 ULP 帶表（9,628 vs 6,456）、映射後再 `&dch`（973→1,237）、`&synch2`（有 choices 會 assert）、NAF 有號數移位加（1,933→2,046）。

面積掃描的關鍵是**迭代**而不是變體數量（2026-12-14 第二、三輪）：把 `&dch;&deepsyn` 當 head、每個 VBS 深度重映射一次，然後把倖存者塞回 pool 再跑一輪；37 題五輪累計回收 0.53 → 0.71 → 0.94 → 1.30 → 1.36 → 1.46 → 1.55 → 1.63（官方口徑 65.54 → 67.16、面積比中位數 1.477 → 1.409）。單輪就見底的話題（ex297/ex255/ex283）五輪都是 0，不值得再掃。新變體（`pow/bipXY` split grid）在 raw 上 −6~15%，但被 deepsyn head 重合成掉，端到端只值 +0.02——**先量端到端再加變體**。
被量測否決且值得記住的：`&if -g -D L` 想到達家族結構 dmin 以下的深度，實測三題全部回同一個面積（mapper 做不到）；`&synch2` 當降深工具是 2–3 倍面積換 6–7 層，連空槽都贏不了；只把現有已註冊變體併進前緣 = +0.00（前緣早就持有每個家族最小的 seed）。

做多架構 seed 篩選時，即使被舊前緣支配，也先保留每種不同資料路徑的代表做 GPU 深度掃描。使用同一份固定 VBS，分開比較原始生成、ABC 重映射、GPU 和跨輸出合併的效果。同一架構只調 K、精度或移位順序歸在同一組。第六輪逐一把每顆 seed 的 GPU 輸出加回原基準時，19 題存在原先受支配卻能反超的候選。若某一深度的面積突然差十幾倍，先量各輸出各自的深度，試 `gen/cone_portfolio.py` 在深度上限內選擇不同來源，按共享後的 AND 聯集計價，再跑全電路 `&cec`。這種混合會沿用舊 seed，若來源已包含本輪 GPU 輸出，分析時不能算在 GPU 前的增益。[研究紀錄](https://github.com/swear01/iwls-contest/issues/2)

如果從現有前緣逐輸出挑選仍卡在某一層，檢查下一層的小電路能否分別重映射各輸出。用 `gen/remap_outputs.py` 保留同一個 seed 在多種 K 及 SOP 平衡下的不同結果，即使某次整體映射未達深度，也保留其中達標的輸出。若仍有少數高位拖慢平方器，用 `gen/focus_outputs.py` 分別映射整體、臨界群和單一位元，再用共享 AND 聯集選解。全電路通過 ABC 等價及面積深度檢查後再送 GPU。多個映射仍屬同一來源，報告要分開比較新語意架構、舊電路重組及聯集。[第七輪實驗與對照](https://github.com/swear01/iwls-contest/issues/2#issuecomment-7736729465)

IWLS 2026 比較排名時分開報告固定 VBS 封頂分數與加入我方後的模擬排名。固定數列用 `scripts/score_ladder.py` 做輪次比較。排名用 `scripts/score_joined.py` 對 12 隊已獲官方認可的 10,537 份 AIG 實際跑 ABC print_stats，核對 scores.csv 全部 1,200 格及 12 個總平均後才把我方快照加入聯集，再重建 VBS 重算所有隊伍。直接讀 AIGER header 的面積在 ex211、ex216、ex253 各有一個前緣值比 ABC 多 1，會改變深度集合。固定分數不能直接插進官方榜。公開隊伍的電路只用於評分。

若 log 在接近 1 的兩個指數區間需要昂貴的直接表，嘗試用輸出指數的單調門檻預算位移和半 ULP，對同一尾數跨輸入指數求合法捨入區間交集，分段擬合後對例外做稀疏精確修正。比較直接表、兩小表與修正成本，先做原真值表完整電路等價驗證，再比較相同深度的最小 AND。[第八輪研究](https://github.com/swear01/iwls-contest/issues/2#issuecomment-7743363579)

IWLS 保留通過真值表驗證、符合命名層數範圍的完整 Pareto 前緣。若新電路比該題最深的凍結目標更深但面積更小，固定深度分數不變，加入第 13 隊重算時卻可能新增共同深度。用上輪前緣加本輪未超過原上限的新點做對照，別連同既有深點一起刪掉。追蹤優勢題時先從上輪 joined.tsv 固定領先題目，再分開計算固定深度、完整前緣與對手分差。參見 [第九輪驗證](https://github.com/swear01/iwls-contest/tree/main/ladder/seed9)。

對多個等價 AIG 做組合時，若只選整個輸出的邏輯錐已難改善，可用 `gen/seed10/splice.py` 對小輸入數做全域位元模擬，連同反相辨認等價的內部訊號。移植時沿著已經共用的線停下來，依實際新增 AND 和每個節點剩餘深度做決定。要限制圖的總節點與每個移植的大小，整張新圖仍要驗證。

若成對的環狀 CA 在旋轉兩位下具等變性，先用偶數位決定旋轉等價類，用相同位移對齊奇數位，查表後反向旋回輸出。每類選擇合併最多相同輸出列的方向可省面積。週期相同時固定取最小位移即可，若再用奇數位打破平手，須計入選擇器成本。奇數長度且每輪清除尾位的版本不具這個對稱性。參見 [第十輪](https://github.com/swear01/iwls-contest/tree/main/ladder/seed10)。

小輸入 IWLS 全面減面積可交替使用兩種條件。先在原 DAG 逆序逐點反相、重算輸出，將確實影響輸出的輸入組合當成必要條件，找此條件下等價的更小電路。多點同時替換可能互相干擾，每次修改後要重算。再跨種子交換全域真值相同的內部實作。前者可以改變內部函數，後者可共用其他種子的結果。每輪重新做整圖 CEC，並保留未被支配的面積與深度組合。見 [care 與 refine 範例](https://github.com/swear01/iwls-contest/tree/main/gen/seed11)。

同一輪多模型檢查時，Pi 的 DeepSeek 指定 `opencode-go/deepseek-flash`（V4.1 Flash），其餘為 Claude Opus 5.5 和 GPT-6.3 Astra。先獨立列式再交叉檢驗。對二輸入 AIG，XOR 算兩層。前綴選擇可試鏡像折疊和 popcount 的次低位，用原始真值表逐位檢查捨去的條件。

IWLS 的兩個內部節點若要同時替換，分別強制為 00、01、10、11，對每個原始輸入重算所有輸出，記下可接受的四種組合。逐輸入檢查新函數對是否落在可接受集合，再做整圖等價驗證。直接合併兩次單點無關條件可能改變輸出。若跨電路以 CP-SAT 選共享節點，須讓每條選用的邊都嚴格遞減深度，才能排除迴圈。OPTIMAL 只保證所給候選池內的目標，FEASIBLE 則只表示找到可行解。見 [pair 和 extract](https://github.com/swear01/iwls-contest/tree/main/gen/seed12)。

IWLS 續跑優先讀 repo 的 `ladder/HANDOFF.md`，每輪更新目標、最佳結果、已試方向、路徑與驗收指令。按實測增益或新假設選少量方向，久置長上下文用短交接開新 thread，避免批量喚醒。規格清楚的實作與測試優先交給 Pi 的 DeepSeek V4.1 Flash，明列範圍、命令和驗收條件。架構、困難除錯、最終審核由主線或強推理模型負責。批次生成後跑 `scripts/seed_batch.py`，保留完整檔案，只回傳改善點與例外。全輪計分與最終等價複驗仍須完成。合併里程碑再更新 Issue #2。

IWLS 的淺層差距按每題最小凍結深度至加兩層分開追蹤，逐點平均和百題等權總分要分開報。若多一層就能大幅降低面積，從更深的種子只抽取晚到輸出，按單位元與重疊三位元分組重做映射，再用共享 AND 聯集成本選錐。乘法 ex264 L18 特別有效。FP16 尾數可分成四位輸入的共用函數庫和高位選列，立方根依指數模三分路。見 [第十三輪](https://github.com/swear01/iwls-contest/tree/main/gen/seed13)。舊盲測目錄已移除，直接在 iwls-contest 執行 python3 blindid/verify_results.py 重驗初答和修正結果。

小規模 AIG 重寫可將最多五個切割輸入的真值投影到會影響最終輸出的輸入集合。只在有觀測的列上比對，並限制替換子樹到達時間。以同起點、同亂數種子做對照，完整模擬及 ABC 等價檢查仍要保留。IWLS 的 [第十四輪](https://github.com/swear01/iwls-contest/tree/main/gen/seed14) 另比較輸入對稱交換與多輪擾動。binary16 的平方會在尾數欄位 424 因捨入先產生進位，不能只看乘積有無跨過 2。跨模型推導若對邊界說法不一，直接用完整真值表裁決。

## 舊對話紀錄位置（在主工作機上）

要回顧第 6～15 輪的決策或 worker 過程時，原始對話都在本機，不必重建：
- Codex 第 6～15 輪協調者：`~/.codex/archived_sessions/rollout-2026-12-15T14-05-59-01a2784e-*.jsonl`。它已封存，不在 `~/.codex/sessions/` 裡。
- 盲辨識（每題一個 Codex session）：`~/.codex/sessions/2026/12/12/`。
- Claude 各族群 worker（第 5～7 輪）：`~/.claude/projects/` 下名稱含 `aig-round6-iwls-ladder-run-seed{5,6,7}` 的目錄。第 6 輪的架構設計討論在名稱以 `aig-round6` 結尾的目錄。目錄名以 `-` 開頭，shell 迴圈要用 `./*` 和 `du -sh --`。
- Pi／DeepSeek worker 與 LLM explorer：`~/.pi/agent/sessions/`。
