---
title: Mac 還原時不搬 SSH 私鑰、瀏覽器登入與 Keychain
scope: global/migrations
status: active
created: 2026-08-18
updated: 2026-12-28
tags: [migrations, macos, secrets, restore, verification]
---

- **整份 profile 或備份看起來可移植。** 只恢復核准的 scripts、templates 和非機密偏好；不搬 SSH 私鑰、OAuth/browser cache、Keychain 或登入狀態。曾進入明文備份的秘密依曝露處理，輪替或撤銷；`0600` 只用來保護新值。
- 目的端原來的檔案、目錄及 symlink 要保留，只複製允許清單。
- Homebrew 一次只跑一波，結束再並行獨立的非 Homebrew 任務。安裝器的 nonzero 要保留；實際操作安裝後的應用程式才算可用。
