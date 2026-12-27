---
title: "ABC 的陷阱：安靜失敗、alias 不見、指令語意、重載順序與 C++ 擴充"
scope: domains/eda
status: verified
updated: 2026-12-28
tags: [ABC, AIGER, strash, rewrite, satoko, fraig, miter, abc.history]
---

## 安靜失敗

- `abc -q` 和 `abc -s` 都不載入 abc.rc，`resyn2`、`compress2rs`、`b`、`rw`、`rf`、`rs`、`rwz` 等 alias 會變成 unknown command 且不產生輸出。寫完整命令名，如 `balance`、`rewrite -z`、`resub -K 8`。會載入時，ABC 也只在家目錄和目前目錄找啟動檔，容器裡常兩處都沒有。
- 失敗時結束碼仍可能是 0，要檢查輸出文字或 `print_stats`。
- `read_aiger` 只讀 binary `.aig`，ASCII `.aag` 要先轉檔。
- `&nf` 和讀 mapped netlist 的 `read_verilog -m` 都要先載入 cell library（新版用 `read_lib`）。漏了的話，前者失敗，後者在 CEC 時 cell 變 black box。

## 指令語意

- **`-l` 是切換，不是「保深度」。** `rewrite` 和 `&drw` 預設就保深度，加 `-l` 反而關掉；`drw` 預設不保，加 `-l` 才打開。比較前逐條看 `-h`。
- `&simrsb` 只報告數量，不改圖。`&bidec` 要先有 LUT mapping。
- `&rewire` 在輸入數較多的電路可能讓 truth table 爆掉；不同版本的 binary 會產生不同 gate 數，必要時先轉 BLIF。

## 比較與驗證

- Yosys `write_aiger` 的 binary AIG 讀進 ABC 時可能合併同構 AND，header 的 AND 數和 ABC 的不同。比較大小一律用 `abc -q "read_aiger <aig>; print_stats"` 的 `and` 與 `lev`。
- AIGER roundtrip 可能遺失 PI 名稱，改依位置和已驗證的 AIG 比對。CEC 見 [大型 AIG 的 CEC](abc-cec-large-aig.md)。
- **ABC 讀檔時會合併重複 AND，所以經過 ABC 的基準電路測不到重複節點的 bug。** 某最佳化器的 refactor 因此長期藏著算錯的情形。測試集要另加未經 strash 的隨機電路，以及輸出全為常數或直接接輸入的電路；輸入限制在 10 個以內，就能窮舉比對，不必靠 CEC。

## 殘留檔

- 家目錄或 repo 頂層出現 `abc.history`：ABC 寫在啟動目錄。同樣原因的 `parser.out`、`parsetab.py` 來自 Pyverilog，它的 `VerilogParser` 預設 `outputdir="."`；建立 parser 時指定 `outputdir`，或從專案目錄執行。先查啟動工具的 session 當時的工作目錄，再決定去哪裡改。

## AIGER 重載順序會改變 rewrite 的結果

比對 ABC `resyn2` 的單步結果或互換各步的 AIGER 快照時，記錄快照是否重載，以及是否在重載後再跑 `strash`。ABC 對已 strashed 的圖再跑 `strash` 時，會沿 DFS 重建物件 ID，後續 `rewrite` 按 ID 順序讀取每次替換後的圖。整鏈基準同一程序跑原腳本。對照單步時，兩個系統讀同一份雜湊已核對的 AIGER，並記下各自完整的前處理指令。 [ABC restrash 實作](https://github.com/berkeley-abc/abc/blob/4669be7aff551411bb05fe724389300818625205/src/base/abci/abcStrash.c) · [ABC rewrite 實作](https://github.com/berkeley-abc/abc/blob/4669be7aff551411bb05fe724389300818625205/src/base/abci/abcRewrite.c)

用 `print_stats` 確認每步輸入及輸出的 AND 數與深度。ABC 1.01 重讀同一份 6s163 的 balance AIGER 後，`read; rewrite` 輸出 862,343 AND，`read; strash; rewrite` 輸出 851,713 AND，兩者都是 871 層。原圖在同一 ABC 程序 `read; strash; balance; rewrite` 也是 862,343 AND。

## 查電路結構

- `cone -N 2,5` 抽出輸出錐時**會取代目前的網路**，要在副本上做。
- 同一個 ABC frame 不能並行，部分舊指令還有共享狀態。並行先用獨立程序，量到轉檔是瓶頸再考慮嵌入 `libabc`。
- ABC 不是只有單核：`&eslim2` 可以平行處理局部視窗。不要拿「ABC 只能單核」當研究動機。

## 用 C++ 寫擴充指令

- `Fra_FraigCec` 可能回「不確定」，也不能中途停止。明確處理第三種回傳值，不要併進「不等價」。需要限時就放進 `fork` 的子程序，或自己寫有限輪數的 fraig。
- satoko 解一次性的小 miter 比 `dsat` 快約一倍；放進反覆加子句、rollback 的增量 sweep 則慢到逾時。兩種用途分開選 solver。
- satoko 讀 model 時崩潰：不在 cone 裡的 PI 沒有配置變數。建立後先呼叫 `satoko_setnvars(s, cnf->nVars)`。
- 變數名 `a1` 會和 CUDD 標頭的巨集撞名，錯誤訊息看起來和該行無關。短名稱編不過時先懷疑巨集。
- `Abc_NtkMiter`、`Abc_NtkAppend` 會依名稱重排 PI／PO。靠 index 對應時，自己用 `Abc_NtkAlloc` 加 `Abc_AigAnd`／`Abc_AigXor` 建 miter。
- `Abc_NtkDfs`、`Abc_NtkCreateCone`、`Abc_NtkToDar` 會覆寫 traversal ID 與 `pCopy`，新網路的節點 ID 也不同。
