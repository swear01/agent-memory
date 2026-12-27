---
title: "LEOBOG HI75C Z01 A2 的 Mac 鍵位、SMK／Vial 韌體與按鍵測試"
scope: "tools/macos"
status: active
updated: 2026-12-28
---

# LEOBOG HI75C Z01 A2 的 Mac 鍵位、Fn 與復原

適用於 USB ID `258A:010C`、原廠硬體識別 `03 00 00 00 00 A2` 的有線 HI75C Z01。

- **原廠工具改了 Fn 組合卻沒有效果。** 寫入 Fn＋F4 後可讀回設定，實際 HID 仍和普通 Command＋E 相同。改刷 [hi75c-smk Vial v0.6.1](https://github.com/mugi995/hi75c-smk)，用標準 HID Consumer AC Search（`0x0C/0x0221`）可開啟 Mac 的 Spotlight。
- **LEOBOG ONE 點不到 F1–F12。** 介面限制來自 `Dev/kb/2/KB.ini` 的 `KeyNotToSet=1,2,…,12`，在工具副本移除就能選取並寫入，但 Fn＋F4 實按仍無效，不必走這條路。
- **Karabiner 不能只改這個組合。** Fn＋F4 和左 Command＋E 送出的訊號相同；硬體 Fn 單獨按下時 Mac 收不到。測試板載改鍵前先移除對應的 Karabiner 規則，否則分不出是哪一層生效。
- 鍵位與 Fn 層保存在鍵盤，換電腦仍有效。
- **Vial 顯示 RGB 已關，旋鈕燈仍亮。** 那只代表按鍵背光設定。原始 SMK v0.6.1 的旋鈕燈與鎖定指示燈是另外的控制路徑，要改韌體才能關。Caps、Scroll、Win 三顆指示燈共用 P6.4，分別對應 PWM00–PWM02；原廠多掃描三條 LED 線路，SMK v0.6.1 只掃描背光的 15 條。
- 刷寫後先冷拔插再實測。
- Caps Lock 設為切換中英文時，大小寫不變、燈不亮是正常的。

## 刷回原廠

- 刷寫前先從自己的鍵盤讀回兩次韌體，雜湊一致才當備份。
- 網路上公開的 9B 原廠映像是其他硬體版本，不能直接刷進 A2。

## 按鍵測試

- Vial Web 的 Matrix Tester 會把實體按鍵標到錯的位置。這版 SMK 的 USB 回應第 2 個索引是起始列，矩陣資料從索引 3 開始，而 Vial Web 從索引 2 讀。改看原始 USB 矩陣報告，或自己寫校正過的測試頁。測試前先關閉 Vial 分頁。
- [SMK 回應格式](https://github.com/mugi995/smk/blob/master/src/smk/via.c#L80-L89) · [Vial 解碼](https://github.com/vial-kb/vial-gui/blob/e42622c352b69eff523a467718db487ab9c9cbf2/src/main/python/editor/matrix_test.py#L113-L127)

私人細節：用 qmd.sh --private 搜尋「HI75C」
