---
title: AIG 小圖固定成本與 GPU cut 派工、播種門檻
scope: projects/aig-gpu
status: active
created: 2026-12-21
updated: 2026-12-22
tags: [AIG, CUDA, cut, dispatch, seeding]
---

量小圖或中型窄圖的 `rewrite` 時，先分開量 CPU 段與往返成本，再決定要不要改派工或播種。

## 小圖的固定成本
- 量小圖 `rewrite` 的固定成本時，用 `RewriteStats` 分開算 CPU 的 cut、評估與提交時間。
- 再用零 AND 輸入量 CLI pipe 的往返成本。共享主機上，這段往返可占掉大部分 10× ABC 的毫秒預算。
- 不能從 CLI wall time 推定引擎初始化是瓶頸。
- 小而淺的 bar 適用分層 cut。

## GPU `-z` 的派工
- GPU `-z` 同時看每階段耗時和輪數。
- 切換 cut 分派時，要重複比較 AND 與時間的範圍。
- 將原走 CPU 的窄圖單輪改走裝置時，另量第一次 CUDA 初始化，並驗證同程序緊接的 `-z` 分派。
- 若一輪完成後回讀主機，下一條指令即可用原本的 CPU 後備。

## 中型圖的週期性播種
- 中型窄圖 sin 的相依列舉可用現有的每四層種子縮短。
- 把週期性播種擴到中型圖時，播種間隔和分派門檻要分開試。
- 直接把同一門檻擴到 square 會增加 AND，即使 CEC、深度與 canon 都通過。
- square 用四層播種暖跑時，AND 由約 16,573 增到約 16,603。
- 每 16 層播種會保留更多由葉向根的 cut。
- 用同一 GPU 鎖交錯重測，並以同步 profile 確認變化來自 cut 耗時。
