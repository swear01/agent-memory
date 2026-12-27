---
title: 平行 SAT 等價檢查程式：測試沒走到 SAT 路徑、參數調校假象與孤兒 worker
scope: domains/verification
status: active
updated: 2026-12-28
tags: [AIG, SAT, sweeping, miter, ABC, testing]
---

自己寫程式，對同一個大電路平行跑很多 SAT 查詢時容易漏掉的地方。逐點 sweeping 的一般原則見 [SAT sweeping 的 CPU SAT 階段](sat-sweeping-cpu-stage.md)。

- **小型隨機電路的反例都被模擬抓走，SAT 路徑沒被測到。** 另編一版關掉模擬，再和暴力解比對，並強制走一次保底路徑。
- **只用一組參數調校，會以為全部都快。** 一開始就掃全部組合；參數較小的也可能逾時。
- 同時賽跑的求解子程序放在自己的 process group 並設 `PDEATHSIG`，否則逾時後會留下孤兒。
- ABC 的 `Fra_FraigCec` 回 `-1` 是未決，不能和「否」混在一起。
