---
title: "程序消失調查要分開直接證據與無法排除項"
scope: tools/observability
status: active
updated: 2026-12-22
---

# 程序消失調查要分開直接證據與無法排除項

使用者已找到另一 session 送出 signal 的直接證據，並要求停止廣泛搜尋。先處理這些已知的直接線索，再明確標註各項反證的覆蓋範圍。

- 可檢查的來源包括 boot 資料與可讀的 cgroup OOM 計數。kernel log 無權讀取，應標為未檢查的範圍。
- 特定 cgroup 沒有 OOM 計數，不能排除所有全域機制。
- service result 為 resources，不能直接當成主機資源耗盡。
