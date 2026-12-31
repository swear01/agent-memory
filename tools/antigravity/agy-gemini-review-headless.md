---
title: "用 agy -p 做無人看管的 Gemini 諮詢與審稿"
scope: tools/antigravity
status: active
updated: 2026-12-31
tags: [antigravity, agy, headless, review, truncation]
---

`gemini` 指令不存在時，用已登入的 Antigravity CLI：`agy --model <model> -p "$(cat prompt.txt)"`。模型 id 用 `agy --output-format=json models` 查；登入問題見 [agy 登入排查](agy-consumer-oauth-login.md)。內容會送給外部服務，只送需要的部分。

遇到 `print timeout ... with the turn still in progress` 或 `print_timeout`，先查 `agy usage` 的模型群組、五小時和每週剩餘量。這條訊息只表示 CLI 等到上限，不能據此宣稱額度耗盡。長任務可用 `--print-timeout 0` 持續等候，讓外層定期查看同一程序，避免重複送件。切換模型前確認授權和 `agy models` 的可用清單。

## 給它資料

- **短內容直接放進 prompt**，並寫明不要呼叫任何工具。
- **大內容不要全部內嵌。** 約 180 KB 之後就曾被截掉，回答看起來仍完整，其實只讀到前段。限制與已知死路放在 prompt 最前面；在最後放一個標記要它先複述，並看回答有沒有 `input truncation`、`the inlined prompt was truncated`。
- 大內容改給絕對路徑，請它自己讀，並要求每個主張附 `檔名:行號`。headless 模式會拒絕沒放行的工具（它常用 shell 跑 `grep`），所以用 `--settings <file>` 只放行要讀的目錄，加上 `grep`、`rg`、`ls`、`cat`、`head`、`tail`、`wc`。`sed` 和 `find` 能改檔，不放行；不必開 `--dangerously-skip-permissions`。
## 沒有答案，程序卻正常結束

| 看到的情形 | 處理 |
| --- | --- |
| 答案檔 0 byte，log 寫 `no output produced — a tool required the "read_file" permission`，或 `permission check failed for read_file` | 權限被擋。照上面放行，或把內容放進 prompt。只在 prompt 說「可以讀檔」無效 |
| 最後一則只有「我會先查……」「接著看……」 | 拿掉 `/plan`，寫「一次做完、直接印出結果，不要先提計畫」（一次有效）；仍不完整就續問 |

## 審稿的問法

- 只叫它審措辭，它就不會看數學。要審內容就另開一次，附上原題，請它逐題回 OK 或缺什麼理由。
- 回 `PASS` 不代表沒問題。曾有稿子把一方的下界和另一方的精確值放在一起比，它仍回 PASS，改用同一判準後輸贏反過來。提示要明列檢查項，例如「比較的兩邊是否用同一判準」「這個數是界限還是精確值」。
私人細節：私人庫 `tools/antigravity/fleet-and-preferences.md`
