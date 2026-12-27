---
title: Homebrew cask 升級失敗：App 已自行更新，uninstall script does not exist
scope: tools/macos
status: active
updated: 2026-12-28
tags: [homebrew, cask, karabiner, upgrade]
---

# App 自行更新後，brew upgrade 會失敗並可能刪掉檔案

**症狀：** `brew upgrade --cask --greedy karabiner-elements` 報

```
Error: karabiner-elements: uninstall script /Library/Application Support/org.pqrs/Karabiner-Elements/uninstall_core.sh does not exist.
```

**原因：** App 已自己更新到新版，Homebrew 仍用舊版紀錄的移除步驟。新版沒有那支腳本，流程中斷；但前面的步驟已執行，可能已刪掉驅動目錄（Karabiner 是 `Karabiner-DriverKit-VirtualHIDDevice`）。程式還在記憶體裡跑，看似正常，重開機後可能失效。

**修復：** 重開機前執行，需要管理員密碼（安裝階段可能再問一次）：

```bash
brew uninstall --cask --force karabiner-elements && brew install --cask karabiner-elements
```

`--force` 會略過不存在的移除腳本。

**檢查：** `pkgutil --pkgs | grep pqrs` 有輸出，且 `/Applications/Karabiner-Elements.app` 存在。只看 `brew list --cask --versions` 不夠，安裝還沒完成時它就會列出新版本。

**預防：** 升級前比對 App 的 `CFBundleShortVersionString` 與 `brew list --cask --versions`；App 已是最新就不要用 `--greedy` 升級它。

## 紀錄還在，App 已被刪

`It seems the App source '/Applications/<App>.app' is not there`：App 早已手動刪除。不再使用就 `brew uninstall --cask --force <cask>` 清掉紀錄。
