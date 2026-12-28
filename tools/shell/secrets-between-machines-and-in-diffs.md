---
title: 跨機器交接短效權杖或密鑰，以及比對檔案時不把密碼印進 agent 紀錄
scope: tools/shell
status: active
created: 2026-12-28
updated: 2026-12-28
tags: [openssl, oauth, access-token, secrets, diff, agent]
---

# 跨機器交接

要用的授權只在另一台機器上，兩台之間又只有會留紀錄的管道（agent 訊息、聊天、工單）時，只傳用公鑰加密過的短效權杖，不搬 refresh token 或整份設定。

1. 接收端在權限 700 的暫存資料夾產生一次性金鑰，傳出公鑰和它的指紋：
   ```bash
   umask 077
   openssl genpkey -algorithm RSA -pkeyopt rsa_keygen_bits:4096 -out k.pem
   openssl pkey -in k.pem -pubout -out p.pem
   openssl pkey -pubin -in p.pem -outform DER | sha256sum
   ```
2. 持有端核對指紋，先做一次唯讀操作讓工具更新過期的權杖，再從 stdin 加密，不加換行：
   ```bash
   printf %s "$TOKEN" | openssl pkeyutl -encrypt -pubin -inkey p.pem \
     -pkeyopt rsa_padding_mode:oaep -pkeyopt rsa_oaep_md:sha256 | openssl base64 -A
   ```
   RSA-4096 搭配 OAEP-SHA256 一次最多 446 bytes，密文 base64 是 684 字元。更長的內容要改用混合加密。
3. 接收端用 `base64 -d` 還原，以同樣的 `-pkeyopt` 執行 `pkeyutl -decrypt -inkey k.pem`，寫進檔案而不是印出來。
4. 寫入前先用這個權杖查帳號身分和目標的擁有者。用完刪掉權杖和私鑰。

Google 的 access token 刪檔、等它過期就好，不要呼叫 revoke：依 Google 文件，對應的 refresh token 會一起失效，持有端就得重新登入。

# 比對可能含密碼的檔案

- 症狀：拿舊的本機副本和已清理過的線上版跑 `diff`，被刪掉的密碼會整行印進工具輸出，留在對話紀錄。
- 先用 `diff -q` 看有沒有差異，再用 `grep -ciE 'psk|password|密碼|secret|token'` 數兩邊的敏感行（只印數量）。有的話，只印要改的那幾行，或先遮住值再比。關鍵字會漏掉沒有標示的密碼，所以不要因為數到 0 就印出整份差異。
- 已經印出來時，告訴使用者哪一個密鑰外露、是不是還在用，由他決定要不要更換；不要重複寫出值。
