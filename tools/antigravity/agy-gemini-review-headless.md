---
title: gemini 指令不存在時用 agy -p 做 Gemini 審稿
scope: tools/antigravity
status: verified
updated: 2026-12-04
tags:
  - gemini
  - agy
  - wording-review
  - headless
---

# 要「請 Gemini 審」但 `gemini` 不在 PATH

用已登入的 Antigravity CLI：`agy --model gemini-4-neon-high -p "$(cat prompt.txt)"`。模型清單先 `agy --output-format=json models`；登入問題見 [agy 登入排查](agy-consumer-oauth-login.md)。2026-12-04 以此審 ECC 作業英文，回得很快。prompt 開頭寫明只審措辭、不改數學、不要用工具；回傳逐條「原文 -> 改文」，由我決定採納與否，不整份採用。使用者說「叫 Gemini 審」時，措辭和數學要分兩次問：只叫它審措辭，它就不會看數學，事後使用者還會追問。審數學的 prompt 要附原題，請它逐題回 OK 或缺什麼理由。內容會送給外部服務，只送使用者要審的文字。

2026-12-07 ECC 1207：措辭和數學各跑一次 `agy -p`（兩個 prompt 並行，數學那份附原題），約半分鐘回覆。數學審查抓到真漏洞（構造 Q 時翻轉哪個觀測、genie bit 未解遮罩），措辭審查多為符號下標與定義建議；兩者都逐條判斷，只採有道理的。
