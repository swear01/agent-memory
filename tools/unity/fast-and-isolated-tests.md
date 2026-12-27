---
title: Unity 測試很慢或只在某台 Editor 失敗：逐像素斷言、GameCI 固定開銷、PlayerPrefs 污染、audio listener 殘留
scope: tools/unity
status: active
updated: 2026-12-28
tags: [unity, nunit, test-framework, playerprefs, ci]
---

## 變慢

一個專案的預設 Edit Mode 測試從約 126 秒降到 10 秒以內：

- **逐像素斷言。** 一組畫面測試花 35 秒，是因為對每個像素各呼叫一次 NUnit 斷言。先用普通迴圈比對、最後只斷言一次，降到約 1 秒。
- **合併呼叫。** 每個類別各跑一次 `run_tests` 很慢；改成少數幾次批次呼叫，再逐個 fixture 核對通過數，免得有測試沒跑到。
- **真的慢的測試移到慢組，不要刪。** 標 `[Explicit, Category("Slow")]`，由發布腳本執行。`Explicit` 在一般 CI 會被跳過，`dotnet test` 要另加一步帶 `NUnit.RunExplicit=true`，並確認它真的有跑。

## GameCI PlayMode：時間多半花在固定開銷

在 GitHub hosted 2 核 runner 上，只有 5 個測試也要約 7 分鐘：清磁碟 94 秒、還原 1.5 GB 的 Library cache 25 秒、拉 `linux-il2cpp` image 約 134 秒、Unity 啟動與編譯約 160 秒，測試本身 3.8 秒。

- Library cache 有效：Unity 步驟沒命中時 661 秒，命中時 306 秒。
- 不要拆成很多平行 job，每個都要重付約 5 分鐘固定開銷。
- 未驗證：用 `customImage` 指定較小的 `base` image（PlayMode 不需要 IL2CPP）；沒上傳報告時關掉 coverage；換較快的清磁碟 action；失敗的 run 也存 cache。

授權設定見 [Personal 授權給 GameCI](personal-license-ci-ulf.md)。

## `There are N audio listeners in the scene`，N 隨反覆 Play 增加

執行期物件用了 `HideFlags.HideAndDontSave`，不會隨 Play 結束回收。改用 `HideFlags.HideInHierarchy`，重開 Editor 清掉既有殘留，再重複 Play 驗證。

## 每次都失敗，但程式沒問題

- 症狀：跳躍鍵在實機輸入測試都沒反應，重跑仍失敗；或單獨跑會過，並行時失敗。
- 原因：PlayerPrefs 留著改過的按鍵設定。它由同一專案的所有 Editor 共用，不分 worktree。
- 做法：讀使用者設定的測試，在 SetUp 固定預設值，TearDown 還原。SetUp 若把值存進磁碟，只還原記憶體中的值仍會蓋掉開發者自己的設定。
