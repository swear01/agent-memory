---
title: "CUDA：warp 內自旋卡死、device malloc heap 造成 launch 失敗，以及隨剩餘顯存改變的結果"
scope: domains/gpu
status: active
updated: 2026-12-28
tags: [CUDA, hang, OOM, device-malloc, determinism]
---

## 卡死

- **warp 內自旋。** 部分 lane 等另一部分還沒過同步點的 lane，就永遠出不來。在 SASS 裡看等待迴圈是否包在 BSSY／BSYNC 之間，而寫出結果的指令在 BSYNC 之後。改法：每輪所有 lane 各查一次再由整個 warp 投票；或一個 warp 一次只領同一相依層、互不依賴的工作。
- 等其他執行緒寫旗標的迴圈，讀取要用 `volatile`；`__ldcg` 曾被提到迴圈外，讀到舊值而算錯。

## Launch 失敗

- 0-grid launch 可能延遲到下一個呼叫才拋錯（例如下一個 thrust 呼叫報 `invalid device ordinal`）。用 compute-sanitizer 找第一個 API 失敗，空輸入要 early return。
- **`too many resources requested for launch`，但 block 和暫存器都不大。** device 端 `malloc` 的 heap（例如 2 GB）在剩餘顯存裡配不出來也會報這個。先釋放前一階段的緩衝區，並把 heap 設定延到第一個需要它的 kernel 前。
- heap 用過之後不能再改大小，所以只設一次，按需求最大的 pass 決定。
- 不能用「試跑一次 kernel」判斷正式 launch 會不會失敗：試跑本身就會讓 driver 配置 heap。改在 launch 前檢查剩餘顯存。

## 剩餘顯存不同，輸出就不同

配置失敗後改走另一套演算法，結果就會隨剩餘顯存改變。改成先釋放無用緩衝區重試，再用 managed memory 跑同一套演算法。

同一張卡、同輸入也每次不同，見 [平行插入順序](gpu-hash-insert-order-nondeterminism.md)。量測錯誤見 [量到的不是想量的版本](cuda-benchmark-measured-wrong-thing.md)。
