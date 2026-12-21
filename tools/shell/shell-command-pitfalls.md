---
title: Shell 指令的常見陷阱：rc 載入、管線退出碼、rg 搜尋範圍、多 PID
scope: tools/shell
status: active
updated: 2026-12-22
tags: [shell, zsh, bash, rg, pipeline, pid]
---

# Shell 指令的常見陷阱

## Source shell rc 仍可能被非互動 early return 擋住

- 症狀：batch 啟動前 source shell rc，但位於後段的 key 設定沒有執行。原因是 rc 前段遇到非互動 shell 就 return。
- 先確認真正的啟動模式與 rc 的控制流程。
- 批次需要的設定應透過既有安全機制明確提供，不要假設 source 會載入所有內容。
- 檢查時只確認存在性，不印出密鑰。
- 只在互動 shell 內 source 不是所有自動化的通用修法。此修法未驗證。

## 管線末端成功不能代表被測程式成功

- 症狀：Strict 測試已出現 401 traceback，畫面卻顯示 rc=0。該 rc 來自管線末端的 tail，不是被測程式。
- 驗證 CLI 的失敗契約時，記錄目標程序本身的退出狀態與產物狀態。
- 若保留管線，使用該 shell 正確的各段狀態或失敗傳遞機制。不要把最後一段成功當成前段成功。
- Bash 的 `PIPESTATUS` 必須在管線結束後立即存入已準備好的變數。先執行 `local` 或 logging 會改寫狀態。
- 曾發生 BenchExec 跑完全部案例，收尾卻因此報 `pipeline_status` unbound。
- 用「前段失敗、尾段成功」的 fixture 驗證。

## SSH 非互動搜尋要明確指定 rg 的檔案範圍

- 症狀：在 SSH、pipe 或 `python3 -` 傳入腳本的環境中，rg 省略路徑時，搜尋來源可能是 stdin。空結果無法證明目錄中沒有既有規則。
- 先確認目錄存在，再傳入已知檔案路徑或 `rg pattern .`。
- 不要猜子目錄後忽略錯誤。exit 1 是無匹配，exit 2 是輸入錯誤，要檢查 stderr。
- 去重結論要建立在 fresh canonical 的完整適用範圍搜尋與全文比較上。工具成功或空 stdout 不是語意無重複的證據。
- 找出同主因規則，不代表可以合併相鄰工具輸出中的其他獨立事件。

## 多個 PID 不要依賴 zsh 字串自動分詞

- 症狀：把兩個 PID 放在同一個含空格的字串中傳給終止命令，zsh 不會自動拆成兩個參數。舊 client 因此仍開著測試世界，之後出現存檔錯誤，該次實驗被中止。
- 使用陣列，或逐項明確傳遞已確認歸屬的 PID。
- 確認程序確實退出，才再開啟同一測試資源。
- 受污染的實驗結果不能當成有效實驗。
