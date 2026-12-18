---
title: 大型 AIG 單次 ABC CEC 逾時時用逐替換證明
scope: projects/aig-gpu
status: active
updated: 2026-12-18
tags: [AIG, ABC, CEC, resub, verification]
---

大型 AIG 的 `abc -q 'cec -n INPUT OUTPUT'` 可能卡在 FRAIG 或 SAT，EPFL hyp 和 hyp×2 即使分 PO 或驗證連續的替換前綴也曾逾時。若每個替換對切窗的全部輸入列都等價，可先逐替換做位置 CEC，再獨立重建全圖。只從原圖與同批已提交替換取資料，並把證明綁到實際輸出的 SHA-256。


**`&r IN; &r -s OUT; &cec` 不是 CEC。** 不帶檔名的 `&cec` 拿目前網路與它自己的 `pSpec`（最後一次 `&r` 讀的檔）比，所以這串指令把 OUT 跟 OUT 比，永遠回 equivalent。2026-12-18 用把 div 輸出第 0 個 PO 反相的 AIG 驗證：舊寫法回 equivalent（0.01 s），`&r IN; &cec OUT` 回 NOT EQUIVALENT；真正的等價證明 div 要約 7.7 s。正確寫法是 `&r IN; &cec OUT` 或 `cec -n IN OUT`。CULS-fast [#79](https://github.com/swear01/CULS-fast/pull/79) 的 PR 本文用了舊寫法，用它得到的等價結論不算數。CEC 腳本先用一組刻意不等價的檔案自我測試；大電路秒回 equivalent 時要起疑。

整圖 `&cec` 逾時時，先用 `abc -q '&cec -h'` 確認這版有 `-x`，再用 `abc -q "&cec -x INPUT.aig OUTPUT.aig"` 對相同兩個檔案換求解器，核對 `Networks are equivalent`。驗證 [resub 窄 cut 排序](https://github.com/swear01/AIG/commit/35c52f78518d64b26e2617f96bbec58883724436) 的 buggy_ridecore-comb 完整 resyn2rs 輸出時，預設 `&r INPUT.aig; &cec OUTPUT.aig` 逾時，換用上述指令後完成等價證明。兩個指令的讀檔方式也不同，無法只憑這次結果推論求解器的速度。

netcard 的 resyn2 驗收若卡在未分區 CEC，可直接跑 `abc -q "cec -n -p INPUT OUTPUT"` 對原始輸入與量測輸出做分區 CEC。PR #81 的未分區比較超過 20 分鐘仍在跑，分區版完成 2923 個分區並回報等價。保留 `-n` 以固定 PI／PO 順序，結論要核對最後的 `Networks are equivalent`。對分區比較也逾時的電路再使用下面的逐替換證明。 [AIG PR #81](https://github.com/swear01/AIG/pull/81)

1. 用原始 AIGER 和規範化後的快照做 `cec -n`，固定 PI／PO 順序，保存兩個雜湊。
2. 取得真正提交的替換集合，扣除因衝突、成環或深度被丟棄的根。對每個根從快照 fanin 重建原函數，再從替換描述建新函數。兩者使用同一組獨立的 cut PI。某個引用走出 cut 而找不到對應 PI 時，該證明失敗。把多個無共享 PI 的切窗放進一對 AIGER，一次位置 CEC 可證一批。
3. 另用無環的 alias DAG 展開同一批已證替換，照原順序接回全部 PO。用 `cec -n` 比對這個獨立產生的全圖與量測輸出。CPU 和 GPU 若選到不同替換，可用已完成上述證明的 CPU 輸出作為另一份全圖 CEC 的對照。
4. 保存原圖、快照、各組切窗、獨立重建圖和最終輸出的雜湊與正向 CEC 日誌。ABC 分割模式的進度有時以 CR 分隔，可先把 CR 轉成換行，再檢查有整行以 `Networks are equivalent` 開頭。逾時或未判定的比較不能當證明。

在 AIG 的 B2 resub 驗收用這個方法證明 hyp／hyp×2 的 CPU 輸出，分別覆蓋 5,915／11,830 個提交替換。GPU 的輸出再對已證 CPU 錨點做 CEC，ABC 以結構雜湊直接通過。 [AIG CPU resub PR #51](https://github.com/swear01/AIG/pull/51)

### SOP balance 的新舊版本比較

在 [AIG 的寬 cut 儲存改動](https://github.com/swear01/AIG/commit/f1cf129b108d6543b26dc0957c28f11ae923b963) 上，sixteen 整圖輸入對最佳化結果的 ABC `&cec` 長時間沒有結論。先用 `abc -q "&r OLD.aig; &cec NEW.aig"` 比同一輸入、相同參數的新舊輸出，三組都通過。這一步只證明新版沿用基準版的功能。要把證明接回原圖，可依下列方式檢查一輪 `rewrite -d -K 5/6`。

1. 在診斷建置從 `emit` 完成後、進入提交前取出整批 ReplacementRecord 與該輪輸入快照。核對每個根只出現一次，所有外部引用的節點 ID 小於根，局部 AND 只讀先前的指令。若有前向引用、丟棄替換或多輪，不能直接套用這份單輪證明。
2. 以替換程式讀取的舊節點為獨立變數，用一個 64 位元字窮舉至多六個變數。對原根沿舊 fanin 遞迴到相同邊界，並對新程式算出真值表。兩邊要含常數和反相。若原 cone 走到未列入的 PI，這個局部證明沒有結論，不能把它當常數。sixteen 的三組實測每筆都能直接證明。
3. 在獨立檢查程式按舊拓撲順序重播替換，結構雜湊遇碰撞要比對完整 fanin 對，並處理常數、重複及互補 literal。先比原始 AIGER 與快照的全部 PO，再逐一比重建圖與診斷版、未插樁版的全部 PO，PI 和 PO 均按位置配對。每次比較的兩張圖必須共用同一張結構雜湊表。結構不同時另做 CEC。保留輸入、記錄及輸出雜湊。

若超深原圖做整圖 CEC 逾時，且第一個 pass 是 `balance`，可用平衡後的 AIG 作為等價橋接。先把兩圖相同位置的 PI 指定相同 ID，依拓撲次序處理 AND。把正向 AND 展成排序、去重的因子集合，反相子式保留為原子，套用常數與互補律。兩圖共用以完整集合為鍵的字典，按位置逐一比較全部 PO 的帶相位 ID。同 ID 是等價的充分條件，不同 ID 不能判定不等價。另將一個 PO 反相，確認檢查器拒絕反例。這一步只證明原圖與橋接圖相同，下一步仍須以 ABC `&cec` 比橋接圖和真正量測的輸出。保存三份雜湊，不能只比另一次重跑的終圖。集合展開對長 AND 鏈可能需要大量空間。

在[精簡流程](https://github.com/swear01/AIG/commit/410f5f46fe632fdde60487345bbb522de7f20a98) 的 oski15a08b00s-comb 上，原圖深度 15,063。先平衡到 1,221 層後，16,358 個 PO 的結構證明全部通過，翻轉第 0 個 PO 則恰好該項不通過。平衡圖對實測終圖的 `&cec -x` 完成等價證明。

### CULS-fast `sopb`：CEC 鏈逾時後改驗 cut 真值表

hyp 的 `sopb` 輸出無法完成整圖 CEC，`&cec -x` 跑了約 2.4 h 仍是 UNDECIDED。改用 `CULS_SOPB_CKPT_DIR` 每 1500 次替換存一個檢查點，再逐段 CEC，多數段在幾秒內證明等價；但到了第 2 輪，十幾段在 4 h 後仍未判定，256 段只證到約 170 段。dsdb 鏈 20 段中 16 段卡住。排檢查點順序時不要用 `sort -V`，它會把 `iterK_post_clean` 排在 `iterK_s000` 前面，使某些段變成跨整輪的比較。

改用局部證據，並檢查輸出 md5 和正式版相同：
1. 開 `CULS_SOPB_VERIFY_CUTS=1`，確認每輪 `rejected=0`。這只證明產生的子圖實作 `c.tt`。
2. `c.tt` 是逐 fanin 合併 cut 得到的。在每個真實輸入下，`root = c.tt(leaf 值)` 都成立；以「leaf 互相獨立」重算 cone 得到的函數則可能不同。差異只出現在不可能發生的 leaf 組合，例如某 leaf 在另一 leaf 的 fanin cone 裡：hyp 有 198 筆，leaf 311 = 130 & 137，而 130 也是 leaf。所以 `nonLocal` 不是 bug。用「leaf 互相獨立、其餘 PI 隨機」去檢查，也會誤報。
3. 正確的獨立檢查是全圖隨機模擬：對原圖做 2048 組 PI 模擬，逐 pick 比對 `root` 是否等於 `c.tt` 在 leaf 模擬值上的結果。hyp 三個腳本共 1.38M picks 全部通過。負對照：把每個 `c.tt` 翻轉 minterm 0，ctrl 的每個 pick 都失敗。

這仍不是形式化證明，回報時要寫明。 [CULS-fast #85](https://github.com/swear01/CULS-fast/pull/85)
