---
title: HAPI 在 macOS 的簽章、TCC 權限提示與 exit 126
scope: tools/hapi
status: active
created: 2026-08-18
updated: 2026-12-28
tags:
  - hapi
  - mac
  - codesign
  - tcc
---

## 每次重建測試 App 都再跳「文件」權限提示

- 原因：ad-hoc 簽章以 cdhash 識別，每次重建都算不同程式。用固定的簽署身分。CI 能簽 CLI，不代表本機有可用私鑰或 Catalyst 所需權限。
- 用 tccd 的 `AUTHREQ_PROMPTING` 核對 service、程式路徑與請求 ID，再判斷是否涉及正式 runner。

## 更新後舊 session 報 exit 126

- 症狀：`Process exited unexpectedly: Claude Code process exited with code 126` 與 `Dropping the queued message`，發生在仍使用舊 inode 的 session。
- 用 `/usr/bin/log show` 看 tccd 的 `Failed to fetch responsible file descriptor`，核對 launcher 是否經 symlink 指到 Documents。已驗證的預防是把 launcher 複製為實體檔；其餘受保護路徑仍要重驗。
- 等舊 session inactive 後，用新版恢復並重新投遞被丟掉的訊息。0.35 的 `ping-peer` 需 `--wake` 才會恢復 inactive session；看到新版程序與 agent 輸出才算成功。

## 自用的命令列 binary 每次更新都要重新授權

- 只給自己的 Mac 用時，不需要付費的 Developer ID：固定的自簽憑證加同一個 `--identifier`，憑證放進 GitHub Secrets，由 macOS runner 在發版時簽。自簽憑證不能做 notarization。
- 換憑證後預期還要再授權一次；跨版本是否真的不再詢問，未驗證。

## 「沒有跳出權限提示」不等於權限齊全

只重啟 runner、驗簽章，不會碰到受保護的資料夾，所以不會有提示。要由 runner 自己的檔案存取路徑逐一讀取，從終端機讀得到不算數：

- Desktop、Downloads 請求逾時：權限對話框可能正在等人按。
- Mail、Messages、Safari、AddressBook 回 `EPERM`：需要「完全取用磁碟」。這要使用者本人用 Touch ID 或密碼開啟，再重新載入 LaunchAgent；實測之後全部可讀。

私人細節：用 `qmd.sh --private` 搜尋「HAPI Runner 各機特例」。
