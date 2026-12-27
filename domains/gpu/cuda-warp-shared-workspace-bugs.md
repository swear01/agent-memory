---
title: CUDA warp 共用工作區：sanitizer 全過但結果錯
scope: domains/gpu
status: active
updated: 2026-12-28
tags: [CUDA, warp, memory-layout, sanitizer, hash]
---

輸出偶爾異常，memcheck、synccheck 和 initcheck 卻都通過時，查多個 warp 或 lane 是否寫到配置範圍內的同一地址。

- 多個邏輯 lane 共用一組資料列，且列寬可變時，讓 lane 成為最內層索引。先加 lane 再乘目前列寬，不同 warp 用不同列寬時就會撞在一起。
- 清零和讀寫必須用完全相同的 lane 分區。每個 lane 用 64-bit 寫入清八個 byte 槽時，存取單一槽也要先找該 lane 的 64-bit 字，再取 byte。只把讀寫改成按 byte 交錯，清零就會越界到別的 lane。
- 兩個欄位共用儲存區時，後寫的那個會蓋掉前一個。主機版若把兩區分開，只跑主機測試抓不到。
- 雜湊快取的熱路徑不要等別的 lane 發布，直接自己算。

結果每次不同，見 [平行插入順序](gpu-hash-insert-order-nondeterminism.md)。索引正確但很慢，見 [工作區排法](cuda-lanes-per-small-task.md)。

私人細節：用 qmd.sh --private 搜尋「AIG resub 真值表」
