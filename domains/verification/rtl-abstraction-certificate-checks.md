---
title: "檢查 RTL 抽象證書時容易誤判的地方"
scope: domains/verification
status: active
updated: 2026-12-28
---

# 檢查 RTL 抽象證書時容易誤判的地方

- **clock 名稱或邊沿不同仍被接受。** 前端要保留 clock name／edge，並與固定的 contract 精確比對。
- **各義務用了不同的 witness。** 抽象的自由輸入 `z` 在 step map 與 observation map 必須是同一個。用「一個要 z=0、另一個要 z=1」的 Mealy 控制例測試。另檢查初始集合非空，避免空泛通過。
- **replay 找到的 concrete trace 可能是另一條**，不能說成是原抽象 trace 的對應。
- **Yosys witness 重建後不對。** `bits` 字串的順序與 LSB-first 的 signal ID 相反；缺少的 input bit 要明記補零並重新驗證。SMTBMC 的 `requested_depth` 是請求上限，不是失敗步數。
- **初始記憶體。** 不能把未初始化的 memory 補零。支援範圍外的 cell（如 `$memwr_v2`）應回 unsupported。原本的 `anyconst` 要共享，抽象的新輸入每拍自由，不能加額外 assumptions。
- **前端接通，上游測試條件卻被改寫。** 把從不發生的請求改成自由 input，已是另一個題目。沒編 `FORMAL` 的衍生 property 也不是完整的上游套件。
- **只報 property 時間。** 證書可能重證了原來的難題。加速要用配對的總時間，把證書、轉換和生成都算進去。

私人細節：用 `qmd.sh --private` 搜尋「certificate checker」。
