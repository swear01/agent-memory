---
title: "臺大學生郵件客戶端設定：POP3/SMTPS、寄件身分錯誤與寄出驗證"
scope: domains/ntu
status: active
updated: 2026-12-28
---

# 臺大學生郵件：POP3/SMTPS 與驗收

- 登入名稱用純學號，顯示的郵件地址才含 `@ntu.edu.tw`。POP3 `msa.ntu.edu.tw:995`、SMTPS `smtps.ntu.edu.tw:465`，兩者都用 TLS，SMTP 需驗證。[臺大計資中心郵件設定](https://jsc.cc.ntu.edu.tw/ntucc/email/mailsoftwaresetup.html)
- **帳密驗證成功，寄信卻回 `Client does not have permissions to send as this sender`**：多半走到 Exchange。先查帳號類型和 envelope sender，學生帳號照上面的 SMTPS 設定。
- 設定 POP 時保留伺服器副本，並讀回剛建立的那個帳號的留存設定。腳本不要用 `first pop account` 之類的寫法，會改到既有信箱。
- 轉收信箱可能延遲，沒抓到新信不代表沒寄出。要立刻確認時，用 POP3 做 `STAT`／`TOP` 唯讀查詢，不能用 `DELE`。
- 命令列寄信的設定見 [Himalaya](../../tools/himalaya/himalaya-ortie-setup.md)。

私人細節：用 `qmd.sh --private` 搜尋「學校帳號 信箱」。
