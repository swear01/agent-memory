---
title: AIG GPU 寬 resub cut 用分組真值表控制每 thread stack
scope: projects/aig-gpu
status: active
updated: 2026-12-18
tags: [AIG, CUDA, resub, truth-table]
---

移植 `resub -K 12` 時，先用 Nsight 按 pass 確認 CPU fallback、整圖搬運和搜尋時間。twenty 的最後一次 `-N 2` 原本在 CPU 花 25.6 秒，整條鏈的雙向裝置複製共約 63 ms。單純把 64 個 64-bit words 放在一個 CUDA thread，`cuobjdump --dump-resource-usage` 仍量到 85,632 bytes frame，該步花 21.3 秒。切成四或八個 lanes 分攤完整表，再用一致的 subgroup mask 核對每個等價與包含判斷，才降到秒級。 [AIG PR #93](https://github.com/swear01/AIG/pull/93)

用共同賦值的子集先排除候選時，只把可能命中的根交給完整搜尋。子集上的常數、literal 或兩層式可能是碰撞。逐個重驗所有碰撞會放大 `-N 2` 的配對成本，重搜整個有命中的根可把這份成本限制在一次。抽查 K=9–12、N=0–2 和零增益模式時，逐根對照完整搜尋能檢查篩選有無漏掉候選。驗 CUDA 還要跑 `synccheck` 確認遮罩中各 lane 都到達同一個投票。

在 #93 的第一次精確 K=12 kernel launch，12,944 bytes frame 使 RTX 4090 的 NVML 常駐量上升 948–950 MiB，CUPTI 沒有等大的配置事件。把 64 個真值表 words 分給 16 個 lanes，每個 lane 最多四個 words，frame 降到 7,888 bytes。比對 NVML 與 CUPTI 時也要對齊 `cudaMalloc` 的整個 host 呼叫區間。6s299b685-comb 的短尖峰先出現在 NVML，約 0.1 ms 後才有 CUPTI 配置紀錄，實際來自 396 MiB 的 commit scratch 成長。 [AIG PR #95](https://github.com/swear01/AIG/pull/95)

更動 `resub` 的剪枝或暫存陣列後，重新量暫存器上限、實際常駐 block 數及顯存峰值。slot 數依 CUDA 查到的常駐上限分配，壓低暫存器上限有時同時增加溢出到 local memory 的存取和全域工作區。在 RTX 4090、CUDA 13.5 測試[配對剪枝](https://github.com/swear01/AIG/commit/83ee335a73ec38ae56c3f61c6969284bf79b1f88) 時，每執行緒上限 128 比 80 更快且少用工作區。換裝置或編譯器後應重測。固定相同的中間圖比搜尋，再另測原生 `resyn2rs`，以免上游提交順序改變後續工作的成本。

若 `resub -K 10 -N 2` 在 b19 的第 12 步偶發 GPU 非法存取，檢查追加回合篩選 kernel 的 unate 和 factor 清單。曾在剪枝實驗版重現 stack 陣列經指標傳遞後的錯誤。移到每個常駐 slot 的獨立裝置空間後，以同一份固定輸入重啟程序 100 次，另跑 memcheck 與 synccheck，皆未重現。尚未確認編譯器或驅動是根因。清單需求隨新增閘數上限變化，`-N 0/1/2` 各需 0/1/3 張。只用同一個常駐程序重跑可能漏掉首次啟動的問題。

調整 resub 的 warp 排程時，將同批根拆成窄 cut、寬 cut 初篩、精確驗證分開計時。單換成 warp 自行領取下一批、重用私有工作區，b19 的 K10 N2 曾比固定派工慢。把精確比對從每根四條 lane 換成整個 warp，帶 ODC 的版本用半個 warp，能減少少量重根拖長整批的現象。用 `-K 9/10/11/12`、`-F 0/3`、尾批與重跑一起驗證，並檢查工作游標是否兩個階段都重設。調 lane 數只改驗證分工，工作區可以用初篩的 block 數設上限。更改驗證成本後，也要重新量初篩提早交回的根數，將大清單直接送往驗證有時會增加近十倍待驗根。[AIG 實作與測試](https://github.com/swear01/AIG/commit/0e3b749e64f8fe73d510099639b4e37e57d9016e)

用 Nsight Compute 查寬 cut 初篩時，即使驅動顯示 `RmProfilingAdminOnly: 1`，先實跑 `ncu -k evaluate_resub_roots -c 1 --section SpeedOfLight --section SchedulerStats --section WarpStateStats --section SourceCounters` 確認能否取樣。只看暫存器推得的理論 occupancy 會高估 [0e3b749](https://github.com/swear01/AIG/commit/0e3b749e64f8fe73d510099639b4e37e57d9016e) 的 K12 N2，程式為了減少快取壓力主動少開一個 block。用實際 grid 與每個 SM 的 warp 容量核算。若 long scoreboard 佔比高，另以同旗標加 `-lineinfo` 編譯目標模組，比對 `cuobjdump -sass` 的指令，再從 `ncu -i <report> --page source --print-source cuda,sass --csv` 按指令偏移彙整 `stall_long_sb`，排除原始碼小計列。跨程序比對先把跳躍目標換成相對位址。netcard、leon3 與 6s299b685 的初篩都指向 `Window::probe`，但真值表與 inner_index 的比重差異大。取樣標出等待資料的指令，沿相依關係回查載入點，另量未插樁暖跑確認實際收益。

改動 `Window::add` 或 `mffc()` 時，注意 [ad99cef](https://github.com/swear01/AIG/commit/ad99cef40ef2164605ff5648a7bc3714a9adcc9f) 起 GPU 的 `remaining` 和 `divisor` 共用儲存區。引用計數只在建立 cone 時初始化，側邊節點加入時若順手寫入引用數，可能覆蓋已經列出的 divisor。計算完 MFFC 以後只查移除遮罩，索引大於等於 64 必須先排除再位移。變更這段時跑 `test_resub` 的 64/65 邊界、GPU 測試與 CEC。主機的 FrameStore 兩區分開，單看主機測試可能漏掉 GPU 上的覆寫。

跨 pass 重用 `resub` 搜尋時，若同一快照全圖和縮小清單的候選根偶爾對不上，先固定有序 fanin 與實際 CSR 列序再逐根比較。[5128d92 的 GPU 實作](https://github.com/swear01/AIG/blob/5128d929f8f7de0a446e60cd63bc5b3289c12308/src/gpu/resub.cu#L307-L343) 在 K ≤ 8 用 atomic scatter，寬視窗才排序。b19、leon3_opt 的 K6/8 重播曾在兩組都評估的根出現差異，還原該快照的 CSR 順序後消失。快照須在裝置評估時擷取，AIGER 匯出會排 fanin。把固定 CSR 的正確性對照與正常建表的計時分開。跳過率本身不能推估加速，另量重建視窗、取側邊 divisor 和建立清單的成本，並確認被略過的根在完整搜尋中確實沒有候選。

判讀短清單的 evaluate_resub_roots 時，先看初篩的 shift 與 grid。單根單執行緒的初篩若每 8 個實體 lane 只派 1 個根，warp 最多只有 4 個 lane 在搜尋。比較活躍 lane 時必須同時看實際 occupancy、eligible warps 與未插樁時間。RTX 4090 的 b17 第 16 步初篩曾在活躍 lane 下降的同時增加 occupancy 並縮短耗時。精確驗證仍是另一套分工。變更派工時用混合表寬、追加回合、保層及 ODC 案例做等價檢查。[實作與測試](https://github.com/swear01/AIG/commit/35c62a4f032e80072c73a24ec79d525d54bd19f7)

Window::build 依加入順序分配遞增索引，所以按低位到高位掃描葉子遮罩可保留平手順序和真值表的變數排列。若日後重用索引或改變節點上限，要重驗這個前提。48 個 AND 加 12 個葉子仍放得進 64 位元，旁支節點不可放進這個遮罩。另一個 occupied 遮罩依 ID 雜湊，只排除肯定不存在的節點，必須由所有新增節點的路徑更新。用 check_deep_cut_order、check_window_collisions 與固定 CSR 逐根差分驗證。

再做寬視窗跨版本重用前，先用同一程序交替量完整鏈與連跑相同 `resub -K 12 -N 2`，區分清單離線產生、kernel 內查表、整張快照版本未變三種情形。[PR #152](https://github.com/swear01/AIG/pull/152) 的前置實驗在 5128d92 將兩閘搜尋的未命中表放進 sampled kernel，分別測配對前比對完整視窗、收集 divisor 後比對較短的局部槽。兩者對 b19、netcard、oski、6s299b685 的 K10/K12 重播都能保住候選根，合計兩輪 resyn2rs 卻都變慢。即使快取命中也可能已做完大半的視窗工作，剩餘少數慢根仍會拖長 warp。先查未插樁時間和 ptxas spill，再決定是否值得保留裝置表。只有完整搜尋無候選且快照版本、有效深度和所有選項都未變時，才考慮整次省下搜尋。AND 數沒變不能替代這項判斷，窄視窗另有上段的 CSR 順序問題。

變更 resub 的 WarpStore 雜湊槽布局時，清零與讀寫必須依完全相同的邏輯 lane 分區。每個 lane 用 64 位元清掉八個槽時，存取單一槽要先找該 lane 的 64 位元字再取其中位元組。若只改成按位元組交錯，清零會越過 lane 的邊界。短清單拉開實體 warp 後，實驗版在 b17 的 resyn2rs 曾產生異常小的電路。這種寫入仍在已配置陣列內，須另外檢查輸出統計和 CEC，不能用計時判斷正確性。

要在 collect_sides 略過只有一條 AND 邊的列，先記錄進入函式時的 divisor 數。只有這個前綴的節點確定已經有使用者在 cone 裡。後來從旁支加入的節點即使只有一條邊，仍要往下找。用 check_side_indices 驗證單邊串接的旁支，成對讀取展開葉子時另用 check_odd_cut_order 保證奇數尾項能勝出。[實作與測試](https://github.com/swear01/AIG/commit/8f75854cc0d4c3e5330955a87e27d5e33c98206e)
