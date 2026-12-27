---
title: "macOS LaunchAgent 換 ad-hoc binary 後 Launch Constraint Violation：kickstart 不夠，要 bootout 再 bootstrap"
scope: tools/macos
tags: [macOS, launchd, AMFI, code-signing, Swift]
status: active
updated: 2026-12-28
---

在 macOS 27.2.1（Darwin 27.2）上，`launchd` 會在 `bootstrap` 時把 ad-hoc binary 的 `cdhash` 鎖進該 job 的 `LWCR`（Launch Constraint）。就算已用 `mv` 建立新 inode，單純執行 `launchctl kickstart -k gui/$UID/<label>` 仍會因新舊 `cdhash` 不符，以 `OS_REASON_CODESIGNING | Launch Constraint Violation`（`Constraint not matched`）被 AMFI 擋掉。

換上新 binary（新 inode，不要 `cp` 覆蓋）後，一定要 `launchctl bootout gui/$UID/<label>` 再 `launchctl bootstrap gui/$UID <plist>`，讓 `launchd` 重新計算 `LWCR`，不能只用 `kickstart`。最後確認 `launchctl print` 顯示 `state = running`。

若是 `cp` 原地覆蓋造成的 `Code Signature Invalid`，log 會有 `cs_mtime=... != mtime=...` 與 `CODE SIGNING: rejecting invalid page`，而 `codesign --verify` 仍可能顯示 valid。
