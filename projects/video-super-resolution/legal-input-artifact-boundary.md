---
title: "RPR 比較錨點不自動成為合法推論輸入"
scope: projects/video-super-resolution
status: active
updated: 2026-12-22
---

# RPR 比較錨點不自動成為合法推論輸入

依正式輸入契約追溯每個 tensor 的取得路徑，再計算整條管線的成本。RPR anchor 不因比較用途而成為可用輸入，但也不能把某一個 anchor 不合法擴張成所有升頻都禁止。要分開判斷依賴 bitstream 的 decoder 產物與題目允許的 BL／EL。插值、補幀或 refine 提案不等於已達品質及 MAC 預算；來源的文件修改與後續模型成效是不同證據。
