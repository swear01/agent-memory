---
title: AIG 深窄圖先拆 kernel 時間與 launch 次數
scope: projects/aig-gpu
status: active
updated: 2026-12-18
tags: [AIG, CUDA, EPFL, Nsight]
---

看到 EPFL hyp 的 GPU cut 列舉慢，先用圖的 AND 層數、各層寬度與 Nsight 的分 kernel 時間定位。PR #30 的 hyp 有 24,801 個 AND 層，627 是一輪分析與 cut 的 launch 總量，其中 cut 242 次。當時已把連續窄層放進同一個 block，Nsight 量到窄層 cut kernel 自己耗掉約 937 ms，寬層 cut kernel 約 14 ms。只減 launch 數無法處理窄層內的相依合併。

做排程變更時，用 `nsys profile --trace=cuda --sample=none --cpuctxsw=none --cuda-memory-usage=true --export=sqlite` 擷取，依 kernel 名稱統計 `CUPTI_ACTIVITY_KIND_KERNEL` 的次數與 `end - start`，另量暖跑 wall time、搬運和顯存。同時放一張寬圖做對照，例如 multiplier ×16，避免把窄圖改快時拖慢寬圖。PR #35 在 RTX 4090 上比較過單 block 融合、平行合併 cut 配對及 CPU 列舉後上傳。CPU 混合路徑在 hyp 勝出，以至少 1,024 個 AND 層、平均每層不超過 16 個 AND 作保守判斷，寬圖沿用 GPU。 [原始 profile 與寬圖生成](https://github.com/swear01/AIG/pull/30) · [混合路徑與實測](https://github.com/swear01/AIG/pull/35)

檢查深窄圖的門檻時也放 hyp ×2。複製後仍有 24,801 層，428,670 個 AND 使平均層寬升到 17.28，剛好跨過 #35 的門檻。#38 將門檻調為 32，讓 CPU 分析和 cut 一起上傳，省掉原本重複計算的裝置分析。共享主機滿載時清楚標明 wall time 的波動，並同時列出 CUDA event 或 Nsight 時間。hyp ×2 在 GPU 上以 warp 平行合併 cut 後約 455 ms，是否快過 CPU 混合路徑取決於主機可用的 CPU。

寬圖 cut kernel 的時間也可能在每個根內部的 cut 合併。#38 在至少 1,024 個 AND 的層以每個 warp 處理一個根，平行合併 fanin cut 對，再由單 lane 做支配過濾。multiplier ×16 的暖跑 cut 從 41.6 降到 17.1 ms，每輪都是 143 次 cut launch。 [#38 profile](https://github.com/swear01/AIG/pull/38)

量暖跑時，用同一個程序先執行一次相同改寫暖機。每個樣本重新讀入同一張圖，從送出改寫指令到收到完成標記計時。讀圖、`stats`、寫檔移到計時區間外，並分開記錄冷跑和暖跑。跨程序扣掉 read-only 時間仍會把第一次 CUDA 初始化與配置攤進暖跑。共享主機記錄負載和多次樣本的最小值，GPU 與 gpuls 都逐圖取同一把鎖。


重複 `read` 只暖檔案讀取，`refactor` 和 `refactor -z` 的 learned capacity 必須各實際執行一次才能暖起來。AIG 的 GPU `reset()` 只清除快照，保留 evaluator 的兩個密度紀錄。在 `dbdf73d` 的 twenty 雙鏈 Nsight 中，首鏈每個模式各啟動兩次 `evaluate_refactor_roots`，重讀後每個模式各一次。優化首次容量時分別報首鏈、第二鏈與 kernel 次數。 [learned capacity](https://github.com/swear01/AIG/pull/76)

Nsight Compute 回報 `ERR_NVGPUCTRPERM` 時，可用原版 Nsight Systems 定位暖鏈最慢 launch，再用另外建置的診斷版針對該層取樣。AIG 5d3e40c 的 `enumerate_wide<16>` 每 257 個 block 取第一個 warp，用 `clock64()` 拆階段週期，以軟體計數判斷各 lane 是否真的合併或比對 subset。拿未插樁版量實際效能，因為取樣會改 register 數。這方法能定位程式路徑，L1／L2 hit rate 與實際 occupancy 仍要用硬體計數器。twenty 最慢四層的樣本中，合併約佔 44%，平行 subset 檢查約 19%，lane 0 重播約 6%。支配幾乎沒有刪掉候選，signature 已擋掉 77%，優先按實際配對形狀看合併熱點。細節見 athena `~/Documents/archive/aig-archive/aig-round4/enum-ncu/REPORT.md`。

共用 GPU 上把 timeout 放在 flock 內，讓配額從取得鎖才開始計算。AIG 一般量測使用 `flock /tmp/aig-ge-gpu.lock timeout --kill-after=15s 180s COMMAND`，sanitizer 依預期時間延長。

常駐提交出現只有深圖變慢時，先看裝置時間，並分開量 cut 和提交的依賴重建。#40 的 sqrt ×8 頂向 cut 約 0.6 ms，兩次提交的串行解依賴各逾 500 ms；將尚未解析的節點依連通分量分組後，暖跑單輪由約 1,109 ms 降到約 199 ms。更動 CUDA 共用類別或 `.cuh` 後，若增量建置出現 CPU 路徑崩潰或舊 kernel 行為，先確認每個引用它的 `.cu` 確實重編，再以乾淨建置驗證。 [AIG PR #40](https://github.com/swear01/AIG/pull/40)

#42 之後，深圖提交的 Nsight 核心項目是 `rebuild`、`finish_ready` 與 `assign_budget`。尚未重接的 DAG 用 fanin 計數排就緒節點，佇列排空後仍受成環阻塞的部分才走分組 DFS。若活節點標記成為瓶頸，可保護所有 PO，從零 fanout 的節點剝除死 cone，省掉沿深圖活路徑的反向同步。比較 #40 的深度重試數時，舊 `depth_fallback` 只代表該輪曾經重試。Nsight 的提交 `initialize` 次數扣掉改寫輪數是額外重建數，再扣 `filter_depth` 次數才是最後整批回退。比較 multiplier×16 的 `-z` 耗時時同時記輪數，並交錯量固定輪數，因為收斂輪數的變異會蓋過每輪成本。 [AIG PR #42](https://github.com/swear01/AIG/pull/42)

窄圖的提交時間若仍沿深度增加，即使就緒佇列已省掉重試掃描，也要看每個 AND 是否仍要等前一節點完成配置與 strash。#43 將非規範批次實體化、固定點 strash 和精確拓撲分開，並重用排序後的 host 快照做下一輪分析。量測同時看每輪提交、收斂輪數及五圖 AND 品質。div 的品質差距先用交叉 cut 來源定位。固定選擇與提交時，GPU 的 top-down cut 會壓縮後續可發現的正增益候選。只比較 CPU／GPU 評分容易把 cut 與選擇的影響混在一起。 [AIG PR #43](https://github.com/swear01/AIG/pull/43)

CUDA 共用類別佈局改變後，若增量建置回報 `GPU cuts require analysis of the current graph`，可用 `ninja -C <build> -t deps src/gpu/CMakeFiles/aig_gpu.dir/cuts.cu.o` 檢查該物件是否登記 header 相依性。#43 的增量目錄回報 `#deps 0`，乾淨目錄重編全部 CUDA 物件後通過 CTest。保留乾淨建置作為量測基準。

窄深圖的品質差距先固定輸入快照，再交換兩個工具的中間圖續跑一輪。#44 的 hyp 單輪差距來自子圖庫內的 XOR 形狀。收斂差距則出在前兩輪的零增益選擇。AIG 能在 CULS 第二輪快照找到第三輪的大幅縮減，直接提高 cut 搜尋預算或等待更多停滯輪都沒有找回這些候選。比較 hyp ×2 的速度時，要在同一把 GPU 鎖內交錯暖跑並記深度重建數。窄深大圖篩掉提高根層數的零增益候選後，重建由三次降到零次。小型 div 用同一政策會輸 ABC 的 AND 數，因此保留深度餘裕內的零增益候選。 [AIG PR #44](https://github.com/swear01/AIG/pull/44)

當交換快照後兩個後端都找到同一批 NPN 收益，先追那些根的實際 fanin 配對，再做單一類別的 DAG 順序 ablation。#45 的 hyp 在 `0x0007`、`0x001f` 出現的收益，源於前兩輪對四輸入 AND（`0x0001`）的平手順序。兩套庫都有相同的三種平衡配對。只輪替這三個 DAG 就重現 CULS-fast 的配對，且會使 div 的收斂 AND 變多。可直接檢查兩個單一引用的乘積是否共享一對 signed literals，並用快照雜湊確認共同乘積和剩餘項的 OR 都可重用。這個候選只新建一個 AND。用含前向引用的 fixture 及五圖同鎖矩陣檢查 gain、CEC、深度和耗時。 [AIG PR #45](https://github.com/swear01/AIG/pull/45)

量小圖的 `rewrite` 固定成本時，用 `RewriteStats` 分開算 CPU 的 cut、評估與提交，再用零 AND 輸入量 CLI pipe 的往返成本。共享主機上這段往返可占掉大部分 10× ABC 的毫秒預算，不能從 CLI wall time 推定引擎初始化是瓶頸。GPU `-z` 則同時看每階段耗時和輪數，切換 cut 分派要重複比較 AND 與時間的範圍。小而淺的 bar 適用分層 cut，中型窄圖 sin 的相依列舉可用現有每四層種子縮短。直接把同一門檻擴到 square 會增加 AND，即使 CEC、深度與 canon 都通過。 [AIG PR #46](https://github.com/swear01/AIG/pull/46)

把週期性播種擴到中型圖時，將播種間隔和分派門檻分開試。#48 的 square 在一組四層播種暖跑由約 16,573 增到約 16,603 AND。每 16 層播種保留更多由葉向根的 cut，六次成品暖跑全部低於 95.4 ms，B2 與成品 AND 範圍重疊。用同一 GPU 鎖交錯重測，並以同步 profile 確認是 cut 耗時改變。將原走 CPU 的窄圖單輪改走裝置時，另量第一次 CUDA 初始化，並驗證同程序緊接的 `-z` 分派。若一輪完成後回讀主機，下一條指令即可用原本的 CPU 後備。 [AIG PR #48](https://github.com/swear01/AIG/pull/48)

把多字真值表的遞迴分解搬進 CUDA kernel 後若出現 `illegal memory access`，先用 Compute Sanitizer memcheck 跑能強制走裝置的最大葉數 fixture。AIG refactor 在 RTX 4090、CUDA 13.5 上的錯誤是 `isop_word` 堆疊溢位。提高 CUDA stack limit 可用來驗證診斷，有界的顯式工作堆疊則能保持預設 runtime 設定。完成後重跑最大 cut、run 後換指令與回讀的測例，並在量測使用的 Release 組態再跑 memcheck。

中型圖若只有後段的 `rewrite -z` 突然變慢，先用逐 pass 暖跑與 Nsight 核對 `finish_unresolved`。Valkyrie 的 mem_ctrl 在相同 D 下，第二次 `rewrite -z` 的時間主要耗在兩次分組 DFS。擴大就緒佇列的適用範圍後，受回接循環阻塞的分量仍會留給 DFS。沿用平行 strash 與主機線性拓撲後，整鏈交錯複測從 101 ms 降到 46 ms，且通過 CEC、深度與 canon。比較品質時保存每個時間樣本對應的 AND，並並列多個樣本的 AND 範圍。 [AIG PR #58](https://github.com/swear01/AIG/pull/58)

調整零增益排序時，同時跑固定的 resyn2 十步與 B2 的 `rewrite -z --rounds 0`。新排序可能讓後續輪多找到正增益，讓固定腳本與收斂指令的速度取捨不同。#57 的無限制原型改善 max 的整鏈 AND，但 CPU16 的 log2 和 mem_ctrl 收斂暖跑增加約 58% 和 83%。規則限於 4,096 AND 後，兩個大圖的 AND 和暖跑回到基準範圍。跨機共用 NFS 工作樹時，若量測仍出現改動前的特徵，從要測的提交用 `git archive` 建置到量測機本地的新目錄，記錄提交與執行檔 SHA-256，再用能區分舊版的案例驗證。 [AIG PR #57](https://github.com/swear01/AIG/pull/57)

用單一 CUDA 物件重連 AIG 效能原型時，若改過 `CandidateEvaluator` 或其他共用類別的欄位，連結輸入必須整組取自同一個版面。從 `05a8a2a` 移除 `resub_fanouts_` 後，混用先前保存的 GPU 靜態庫與重編過的主程式物件，讀圖成功但第一步 `resub` 回報 `clear candidate marks: invalid argument`。改用同一版標頭、主程式物件與 GPU 庫後通過。切換版面前先保存完整基準執行檔，切換後用整合版重連實驗，先核對指令狀態與 stats 再讀 Nsight 數字。

`evaluate_refactor_roots` 的 Avg. Active Threads Per Warp 偏低時，先分開測圖的規模和同一個 warp 的根是否相似。用互不共用 PI 的同一電路副本，先按副本串接 AND 編號，再按原節點交錯排列 32 份副本，兩種排列保持拓撲順序。反解每個 fanin 和 PO 驗證結構一致。針對 [ad99cef](https://github.com/swear01/AIG/commit/ad99cef40ef2164605ff5648a7bc3714a9adcc9f) 的 b17 和 b19，串接 32 份提高 occupancy，但每條 warp 指令的平均活躍 lane 幾乎不變；交錯後接近 30。用 Nsight Systems 另量首個搜尋 kernel，避開提交順序改變後的追加回合。交錯也改變記憶體區域性，不能把合成對照的加速比套到一般電路。驗證真實派工時要計入分組成本、完整流程和輸出品質。
量真實圖的 refactor 分組時，先把流程進到 refactor 前的 AIG 存一份，兩版都讀回同一份。各自重跑前幾步可能得到不同的圖。用 Nsight Compute 比較第一次搜尋的活躍 lane 和 thread 指令數，再用 Nsight Systems 分別加總排序、第一次搜尋、其餘搜尋。短清單把根分散到更多 warp 時，活躍 lane 可能降低但整批更快。若修改 [2982348](https://github.com/swear01/AIG/commit/29823482b3e83664ca647c0182f40821cc5a9d15) 的區塊排序位元範圍，保留至少一位能區分尾組填充值與最大合法鍵的高位，並測不滿一組且結構鍵全為一的輸入，檢查輸出剛好是原根清單的一個排列。

GPU resub 的 WarpStore 讓多個邏輯 lane 共用一組真值表資料列。若把短清單分給不同實體 warp，表寬可能同時為 1、2 或 4 個 word。索引要讓邏輯 lane 成為最內層，讓它對 32 取餘數永遠等於 lane。若先加 lane 再乘當前表寬，多個 warp 可能同時寫到同一地址。這種衝突在配置範圍內，memcheck、synccheck 和 initcheck 都能通過。改派工或工作區時要跑 [mixed_table_widths](https://github.com/swear01/AIG/blob/161ab2ed4f546380ab720061456df0b2efb03686/tests/gpu/test_gpu_resub.cpp) 和實際流程的 ABC 等價檢查。b17 單步 resub -K 8 -N 2 能快速暴露這個問題。

看 Nsight Compute 時，evaluate_resub_roots 要分別看單執行緒初篩和多 lane 精確驗證。同名不同啟動的活躍 lane 數可能相差一倍以上。rewrite 的裝置追加回合也要看 occupancy，擴大 grid 後每條 warp 指令的活躍 lane 沒變，每個 SM 卻能同時執行更多 warp。用 Nsight Systems 加總整個流程各次啟動的時間，排序成本另外列出。

對四葉 cut 的 [GPU 列舉](https://github.com/swear01/AIG/commit/c13ebc3ae820c8a18eceeee9d28ab7787c90c093) 做效能實驗時，固定索引的合併與子集合檢查要利用「合法葉子是正 ID，空位補零」的約定。每次挑兩列的最小葉子，相等時同時往前移。保留槽位互不支配，所以已知候選被支配時可直接放棄；否則從最低的刪除位元開始，用最後一格覆蓋，連它的刪除位元也一起移。用 cuobjdump 比較暫存器與 stack，用 Nsight Systems 加總同一條指令內所有 enumerate_wide。分支一致率可能下降，但 warp 指令與分歧分支總次數同時大減。用固定圖依節點與槽位順序串接 begin、所有葉子、truth、size、value 比對各個建置的 SHA-256，排除結構 padding。做完整表回讀時留意 count 以外的槽位並未寫過，initcheck 會檢出整段複製未初始化空位。

調整 rebuild_balance 的 grid 時要同時比較單步與完整流程。vga_lcd 和 b19 都少於 262,144 個 AND，前者淺而後者深。擴到 512 個 block 時兩張圖單步都加速，但 vga_lcd 完整 resyn2rs 裡後段重建變慢；b19 仍受益。用固定輸入交錯測 128、256、512 個 block，另外對照每次流程中重建時間的總和。

遇到 AIG 的 reverse_levels、count_and_uses 或 fanout_index 在特定圖耗時偏高，除了看圖大小，還要分開統計 PI 和 AND 的最高引用數，以及同一個 warp 有幾條邊指向同一節點。6s299b685-comb 有一個輸入或常數被 701,028 條 AND 邊引用。每個 warp 對同一目標合併計數或最大值後，圖分析有明顯改善，twenty 和 twentythree 則近乎持平。reverse_levels 的 PI 和常數不需要喚醒上一層工作，只有這兩類能省去 pending 遞減。AND 仍需逐邊計數並保留 release fence 與 acquire 讀取。[實作](https://github.com/swear01/AIG/commit/282fd7e50fafa2db364440489879f40974c90c0d)

resub 的 CSR 列若有超過 32 條 AND 邊，所有讀取點都先檢查列長，建表只留長度和空間，沒有寫邊資料。日後若改 fanout_limit、加入新的 CSR 消費者或允許掃描長列的前綴，須同步檢查填表邏輯。測試含 PO 的同一節點恰好有 32 與 33 條 AND 邊的情形，並覆蓋有無 ODC 的路徑。

延後追加回合的反向層數時，分清兩份扇出數。反向走訪的 pending 只算 AND 引用，否則 PO 沒有工作者會把計數減完。初始使用者索引要含 PO，原地修改後若沿用逐筆更新的扇出數重建索引，空洞計為零，已重導但尚未刪除的 AND 仍占兩個 fanin 槽，須等移除後才扣掉。重編時可從總數扣除每條 PO，取得只算 AND 的引用數，用來初始化反向走訪。用追加回合測試直接對照重編圖每個節點的 AND 引用數，包含刪除全部 AND 的情形。首批有提交但追加回合沒編輯時，必須先補完反向層數才能標記版本可重用。用 [PR #153](https://github.com/swear01/AIG/pull/153) 的 `idle_followup_depth` 在深度修復前檢查下一次搜尋的候選數。故意省掉反向走訪但仍發布分析時，最後的輸出深度可以正確，卻會把過深的替換送入選擇。對重複引用同一節點的 PO，可用 65 個交錯正反相輸出同時測兩個完整 warp、尾批與鏈結池用盡後的重建。

追查 GPU resub 的非法記憶體讀取時，先確認單檔試編用的是 `ninja -t commands aig` 裡 **resub.cu 自己的命令**。不要套 analysis.cu 的旗標。AIG 3420752 的試編漏掉 `--expt-relaxed-constexpr` 和該檔的 register 上限，編譯出現 #20013-D，ethernet 讀入後跑 balance、resub -K 6 時 memcheck 報越界。恢復兩項選項後，同一案例和正式 CMake 建置均通過 memcheck。不同版本的 register 上限會改變，應直接查該版命令。
