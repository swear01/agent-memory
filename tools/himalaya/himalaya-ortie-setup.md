---
title: "Himalaya 2.x + ortie：命令列寄信（Gmail、只有 SMTP 的信箱、M365）"
scope: tools/himalaya
status: active
updated: 2026-12-28
---

# Himalaya 2.x + ortie：命令列寄信（Gmail、只有 SMTP 的信箱、M365）

## 安裝與使用

- `brew install himalaya`（2.2.1 已含 imap／smtp／gmail／msgraph backend）。2.x 不再內建 OAuth，交給 `ortie`：`cargo install --locked --root ~/.local ortie`。
- 設定在 `~/.config/himalaya/config.toml`、`~/.config/ortie/config.toml`。token 與密碼用 `storage.read.command`／`storage.write.command` 存 OS keychain。
- 搜尋：`himalaya envelope search -a <acct> -m inbox --sort newest-first 'subject:關鍵字 date:2026-09..'`。`envelope list` 不收查詢字串，會報 `unexpected argument`。
- 寄附件：`himalaya -a <acct> message compose -t … -s … --body … --attach <file> --send`，不需要 `mml`。用 `envelope list -m sent` 與 `attachment list -m sent <id>` 驗證。
- 3.0.0 可用 `himalaya message compose -a <acct> --to <addr> --subject <text> --body-file <path> --send`；多行內文用 `--body-file` 最穩。Gmail 會自動存寄件備份，不用加 `--save`。
- 密件副本不露出：用 `himalaya smtp send`，Bcc 地址只當作 envelope 收件人傳入，不寫進信件標頭。成功時印出 `Message successfully sent to <收件人>, <密件副本>`；這只證明伺服器收下了信。
- 讓 agent 使用時，把寄信設成每次確認，例如 Claude Code 的 `permissions.ask: ["Bash(himalaya *send*)"]`，並實際確認會跳出詢問。

## 陷阱

- **ortie redirect 用 `http://localhost` 報 `Permission denied (os error 13)`**：等於 port 80。Gmail 改 `endpoints.redirection = "http://localhost:8765"`。
- **`-m sent` 找不到資料夾**：Gmail IMAP 資料夾名稱跟著介面語言，中文帳號是 `[Gmail]/寄件備份`、`[Gmail]/草稿`、`[Gmail]/垃圾桶`，要設 `mailbox.alias.*`。
- **M365 出現 `Need admin approval`**：租戶擋第三方 OAuth，自建 Azure app 也一樣。請租戶管理員核准，不要借用 Microsoft 第一方 client ID 繞過。
- himalaya 沒有 POP3 backend；只支援 POP3 收信的信箱只能設成寄信帳號。

## 只有 SMTP 的信箱：寄出與核對

- **Gmail API 不會改走外部 SMTP。** 它會忽略 send-as 的 `smtpMsa`，由 `gmailapi.google.com` 寄出，Message-ID 網域是 `mail.gmail.com`。只有 Gmail 網頁或官方 App 會用 `smtpMsa`。
- 用 `himalaya -a <smtp-acct>`（SMTP over TLS，port 465），明確指定 `--from`，並加 `--no-save`，因為無法寫回寄件備份。
- 不要等 Gmail 用 POP3 拉回密件副本，可能延遲數小時。改用 `POP3_SSL`（port 995）直接連該信箱，只做 `STAT` 與 `TOP`，不要 `DELE`；Message-ID 網域是該郵件伺服器而不是 `mail.gmail.com`，才證明真的走它的 SMTP。

相關：[applescript draft attachments](../apple-mail/applescript-draft-attachments.md)、[gmail attachment raw extract](../mcp/gmail-attachment-raw-extract.md)

私人細節：用 `qmd.sh --private` 搜尋「himalaya」。
