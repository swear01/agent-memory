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

## Q&A

**Caps Lock 切換中英文時，大小寫沒變、燈也沒亮，正常嗎？** 正常。輸入來源切換的實測標準是中文和英文能互換。只有在 Caps Lock 用於大小寫鎖定時，才用英文字母的大小寫與指示燈變化驗證。
