---
title: "LEOBOG HI75C Z01 A2 的 Mac 鍵位、Fn 與復原"
scope: "tools/macos"
status: active
updated: 2026-12-02
---

# LEOBOG HI75C Z01 A2 的 Mac 鍵位、Fn 與復原

這把有線 HI75C Z01 的 USB ID 是 `258A:010C`，原廠硬體識別為 `03 00 00 00 00 A2`。原廠工具寫入 Fn＋F4 後雖可讀回設定，實際 HID 仍和普通 Command＋E 相同。[hi75c-smk Vial v0.6.1](https://github.com/mugi995/hi75c-smk) 以標準 HID Consumer AC Search（`0x0C/0x0221`）實測開啟 Mac 的 Spotlight。A2 整合版接回 Mac 後，也讀回確認 Fn＋F4 保留相同設定。

鍵位與 Fn 層保存在鍵盤。單按 F1–F12 是標準 F 鍵，左 WIN 與右側 0 分別是左右 Command，兩側 ALT 是 Option，右 Fn 啟用第二層。整合版補上獨立旋鈕燈控制，預設關閉，右 Fn＋退格切換。刷寫後應冷拔插並實測快捷鍵與實體燈。Vial 顯示 RGB 已關只能證明按鍵背光設定，尤其原始 SMK v0.6.1 的旋鈕及鎖定指示燈是另外的控制路徑。

復原材料在原 Codex 工作區 `2026-12-02-leo-book-hi75c-z01-mac-win`。整合版是 `hi75c-a2-firmware/HI75C-Z01-A2-SMK.hex`，同目錄有原始碼差異。刷回原廠時用本機讀回兩次、雜湊一致的 `hi75c-backup/HI75C-Z01-A2-stock-app.bin`。完整 flash 的 `HI75C-Z01-A2-stock-full.bin` 單獨保留作備份。公開的 9B 原廠映像是其他硬體版本，復原前要先確認 A2。兩份鍵位備份也在同一目錄。

## 2026-12-02 按鍵測試

- 修復前，使用者實測確認 F、J、K、連字號（`-`）和左中括號（`[`）不會觸發。直接讀取 USB 矩陣時，第一輪收到 F3–F8、F10–F12；F1、F2、F9 兩輪都未收到。
- 使用者後續回報已完成重測，鍵盤已修好。修復方式與逐鍵結果未記錄。日後重測功能鍵時，先單按 F3 確認校正測試頁能收到訊號，再單按 F1、F2、F9，各按住約一秒。
- 這版 SMK 韌體保留 USB 回應的第 2 個索引作為起始列，矩陣資料從索引 3 開始。Vial Web 的 Matrix Tester 從索引 2 讀，會把實體按鍵標到錯的位置。用原始 USB 矩陣報告或解碼已校正的本機測試頁。測試頁在 Codex 工作區 `2026-12-02/new-chat-2` 的 `outputs/hi75c-key-tester.html`，支援 82 個開關（含 Fn 與旋鈕按壓），旋鈕轉動要分開測。測試前先關閉 Vial 分頁。
- [SMK 回應格式](https://github.com/mugi995/smk/blob/master/src/smk/via.c#L80-L89) · [Vial Web 解碼](https://github.com/vial-kb/vial-gui/blob/e42622c352b69eff523a467718db487ab9c9cbf2/src/main/python/editor/matrix_test.py#L113-L127)

## Q&A

**Caps Lock 切換中英文時，大小寫沒變、燈也沒亮，正常嗎？** 正常。輸入來源切換的實測標準是中文和英文能互換。只有在 Caps Lock 用於大小寫鎖定時，才用英文字母的大小寫與指示燈變化驗證。
