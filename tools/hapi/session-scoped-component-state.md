---
title: "Route 換 session 時元件狀態不能寫到新 key"
scope: tools/hapi
status: active
updated: 2026-12-22
---

# Route 換 session 時元件狀態不能寫到新 key

DirectoryTree 元件會被重用，但 lazy initializer 只在掛載時讀取 expanded 狀態。切換 session 後可能把舊狀態寫到新 session 的 storage key。

讓狀態生命週期符合 session 身分：採重新掛載，或明確載入新 session 的狀態。並測試跨 session 切換後保存的隔離性。此修法尚未有測試覆蓋。
