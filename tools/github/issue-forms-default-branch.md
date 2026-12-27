---
title: "GitHub Issue Forms: gh issue create --web opens a blank issue, and the API omits YAML forms"
scope: tools/github
status: verified
updated: 2026-12-28
---

- 把表單同步到預設分支時，只帶 `.github/ISSUE_TEMPLATE/` 與 CONTRIBUTING，避免夾帶開發分支的其他功能。
- 沒有 triage 權限、想要表單自動加的 label 時，`gh issue create -l` 加不上，`--web` 也沒用，它開的是空白 issue。要用瀏覽器開 `https://github.com/<owner>/<repo>/issues/new?template=<file>.yml&title=<URL 編碼標題>` 送出。
- 給人貼進表單的內文若含三個反引號的程式碼區塊，外層要用四個反引號。每個欄位各一塊，不含欄位標題。
- GraphQL `Repository.issueTemplates` 和 REST community profile 曾漏列 YAML 表單，不能用來驗證。要核對預設分支的實際檔案及登入後的 chooser。
