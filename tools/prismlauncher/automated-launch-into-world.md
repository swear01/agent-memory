---
title: "用腳本或 agent 操作 Prism：直接進世界、停在標題畫面、Required libraries are missing、找不到 primary monitor、Prism 崩潰"
scope: tools/prismlauncher
status: active
updated: 2026-12-28
tags: [prismlauncher, minecraft, neoforge, quickplay, offline, glfw, macos, automation]
---

以 Prism 11.0.3、Minecraft 1.21.1、NeoForge、macOS 驗證。

## 可行的做法

先由人開好平常的 Prism 主視窗，等帳號初始化完，保持開著。腳本把啟動請求送給這個已在執行的程序：

```bash
"/Applications/Prism Launcher.app/Contents/MacOS/prismlauncher" \
  -l <instance> -w <world> -o <offline-name>
```

- Prism 沒開時，腳本應在改動世界之前就停下。清理舊的 Minecraft 時不要關掉 Prism。
- READY 後再觀察一段時間才回報成功，曾在進世界幾秒後 JVM 正常結束。

## 行不通的做法

- `-o` 只讓遊戲用離線名稱，**不會跳過 Prism 冷啟動時的帳號更新**。log 出現 `AuthFlow:` 代表撞上它，關掉後用同一指令再試。
- `-d <新資料夾>` 等於全新安裝：沒有帳號，也開不起遊戲；只放離線帳號會進 Demo。
- `open -n` 開第二個 Prism 同樣是冷啟動；`open -a ... --args` 在 Prism 已執行時可能只切到舊視窗。確認有沒有新的 Java 子程序。

## 看似遊戲壞掉的情況

- **`Failed to locate a primary monitor`／`glfwGetPrimaryMonitor failed`。** 螢幕睡著或鎖定。`caffeinate -u` 只叫醒螢幕，鎖定時要由人解鎖。
- **靜默停在標題畫面。** 新 instance 的首次啟動引導擋住（在 `options.txt` 補上已略過的欄位，從玩過的 instance 比對），或世界是複製來的、`level.dat` 的 `fml` 模組清單不符（在副本上移除該 tag）。
- **之後都是 `Required libraries are missing`。** 比對 `mmc-pack.json` 與 `libraries/`，曾是 ForgeWrapper 的 jar 不見；補上並核對 SHA-1。
- **停在 `EnsureAvailableMemory`。** Prism 跳出記憶體不足的對話框在等人按。逾時時查 Prism 自己的 log。
- **離線啟動仍有 401。** 那是 authlib 查 profile properties，不是登入。Prism 開著 `ShowConsoleOnError` 會因此彈出 console。只放行這一段。
- **遊戲執行中替換了 jar，之後出現 `NoClassDefFoundError`。** 先關遊戲再換 jar。

## 用 agent 操作 Prism 介面與匯入

- **Prism 一直崩潰，視窗工具回報 `noWindowsAvailable`。** 崩潰指向讀取視窗時觸發的 Qt 輔助使用介面錯誤。只看截圖、不讀介面樹後就沒有再崩潰。
- **改了記憶體，遊戲仍用 4 GB。** 值被放進 `instance.cfg` 的介面設定區。要放在實例設定區，再用 `ps` 看 Java 的 `-Xmx`。
- **匯入後圖示變成預設。** 打包時一併處理圖示檔與 `iconKey`，放到 Prism 匯入時會找的位置。

更新整合包後丟失模組見 [復原 SOP](curseforge-update-mod-loss-recovery.md)。進入世界後的操作與關閉見 [GUI 測試自動化](../games/minecraft-macos-gui-test-automation.md)。
