---
title: "Hexapharma solver 與機制判斷：必要機制、translate 位移與 direct handoff"
scope: projects/hexapharma
status: active
updated: 2026-12-22
---

判斷關卡是否強制需要某個機制時，不要只看 solver 選了什麼。下面三個問題要各自分開驗證。

## Solver 選到特殊操作，不代表題目強制需要它

BFS 選用 skew 曾被視為跨圖解耦成功，之後發現同長的 forward-only 也能治癒。加重 hazard 的兩種布局讓完整 solver 與 forward-only solver 都無解。

- 分開驗證「完整解存在」與「受限操作真的無解」。
- 不能用 expansion order 或 difficulty bonus 推定必要機制。
- 在相同起點、幾何與一致位移下，該 catalog 的對稱性分析顯示：壁面可造成掃描分歧，但單一 wall 仍不足以強制特定操作。
- gadget 仍在重新設計，尚無成功的 gadget。不要把這個結果外推為所有模型都只能靠牆解耦。

## Translate 的 delta 不等於一路滑到牆前

- push 的目標是起點加 delta：無阻擋時 push 移動一格，push2 移動兩格。
- 遇牆停止與遇 hazard 失敗是不同的情況，不能都簡化成停止移動。
- 由 catalog、目標座標與逐格 sweep 的實際停止條件推算移動，再用真實 solver 驗證產生的關卡。
- 以下結論不可採用：通用難度公式、所有地圖路徑相同、generator 已正確。目前沒有完整的端到端驗證。

## Direct handoff 要核對接收 port 與進入方向

- 把 outExit 直接當成下一台 inApproach 而跳過中間的 belt 會出錯：測量中 default、mixed、dilute-chain 仍 deadlock，單台等其他案例成功。
- 只有輸出相鄰格就是接收 port、且方向符合時，才可以省掉 belt。
- 共享 approach 格仍需可接收的輸送帶。source 與 sink 邊界各自依其契約核對。
- 加入 port／方向檢查與調整模擬步數的後續描述，沒有新的全案例通過結果（此修正未驗證）。
