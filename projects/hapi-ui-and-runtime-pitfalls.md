---
title: HAPI 的 UI、runtime 與 provider 實作陷阱
scope: projects/hapi-ui-and-runtime-pitfalls
project: hapi
status: active
confidence: high
created: 2026-08-18
updated: 2026-12-22
tags: [hapi, fork, upstream, release, rollout]
---

# UI、runtime 與 provider 實作陷阱

## Session 切換與捲動

- **Windows 切 session 時聊天欄左右抖。** 只在佔寬的傳統捲軸上出現（Windows，或 Linux Chromium 啟動時拿掉 `--hide-scrollbars`）；Mac 和手機用浮動捲軸，看不到。
- 原因是 upstream #2461 把 `cancelResidualScrollMomentum` 放進 `scrollToBottomInstant()`，會把 viewport 設成 `overflow:hidden` 一格畫面：捲軸消失、寬度變，觸發 ResizeObserver，又捲到底，無限循環，閒置時也一直跑。
- fork 曾 carry 它（`2e290f329`），之後依使用者決定 drop，[原因已留言給上游](https://github.com/tiann/hapi/pull/2461#issuecomment-7677521446)。
- 要再 carry，得先在傳統捲軸上量到 viewport 的 inline style 不會一直變。凡是會改 `overflow` 或捲軸的 carry，都要在傳統捲軸下量過，因為 bot review 和手機測試都抓不到這類問題。
- iOS 回收 fixture 要用實際回收／重建訊號，保留高度與閱讀 anchor assertions。
- iOS 15 起 prepared-cell cache 會讓 `cellForItem(at:)` 回傳非顯示 cell。應只在測試停 prefetch，模擬拖曳通知 renderer，等待實際 cell 寬度與置中。
- Preferred-height invalidation 用 `prepare()` 後的 indexed frames 做 anchor compensation，避免使用舊 `originalAttributes.frame`。只延長 sleep 或放寬誤差會掩蓋錯誤。

## Grok 與 peer 的 follow-up

- **Grok Build 自動喚醒那一輪看不到，使用者看起來像是卡住。** 某版只帶了 tiann/hapi#2932（Hub follow-up receipt）；CLI 側 #2933 修了四輪仍有 1 Major（Cursor wakeup 要逐次獨立追蹤 structural error），使用者決定不帶。
- 因此自動喚醒那一輪仍沒有 `ready`，且只帶 #2932 時不會觸發 follow-up。#2933 的 worktree `~/.agent-worktrees/hapi-pr2933-majors` 保留待續；要再 carry 兩個就得一起帶。出版前照常核對 live head 與 bot review。
- 驗證方式：讓 Grok session 跑背景工作，確認它自己醒來的那一輪顯示 thinking、送出 `ready`，回覆即時寫進 Hub。症狀與證據見 `grok-auto-wake-receipt-gap`。
- Peer send 的 intentional sends 各用新 UUID `localId`，同一 intent 的 native mirror 共用 ID；內容 hash 會吞掉合法重複訊息。
- Completion 要以消費該 localId 及對應 ready event 配合判斷；單靠 thinking 或短時間 idle，會誤把 queued、慢啟動、被打斷或後續回合判為完成。
- 任務離開最新頁時查 queued-state；取消會刪掉該列。分頁用 `invokedAt ?? createdAt`，注意同 timestamp，以及 steer 無獨立標記的情況。
- Pi 歷史版本不提供 ready，不能為它推論同樣的 completion。重疊工具 PR 與現行 contract 要先對上游核對。
- ACP advertised effort 可在 startup 被 provider 拒絕。要報錯、發布 discovered effort，再繼續 prompt；startup 與 queued send 分開測。
- Cursor Auto toolbar 與 picker 需共享 flavor-aware normalization。切換模型時內部的 `/auto-review` 只應帶 permission intent，避免舊 model snapshot 在 backend restart 後覆寫 Auto。測實際 dispatch 與最終 model，不只測 enqueue。

## Composer 與 React 狀態

- Composer 的語音 send 將 live 空 draft 與 unmounted composer 分開。清掉又打相同文字屬新 draft，靠 session revision 與文字比對；drop 後需要新的全域 revision，避免舊 token 再匹配。
- Delayed transcript delivery 前要查最新 session 及 permissionMode；離線才走現有 resume，失敗保留 recovery。
- `useScribe` 某些版本會自行在 unmount 時關連線，需讓 Scribe finalization 有明確擁有者與 timeout。
- 對 capture stale deps 的測試，用穩定的 assistant-ui API identity，以 production 的 `onSend()` 形式呼叫，並測 attachment hydration 前後。
- Wide primary 與 compact toolbar 都要接 direct-send；drag handler 留在 `RichComposerInput`。
- assistant-ui 0.15.21 的 `addAttachment()` resolve 時，底層 composer runtime 已更新，但 `useAui` 的 TAP snapshot 仍可能是 `running`。上傳成功後若要立即改草稿，從同一 composer runtime 核對 `File`、狀態與非空 `path`。空的 `flushTapSync` 無法刷新先前排入的更新。
- 瀏覽器測試用暫停的上傳回應，分別驗證回應前的原文、成功後的轉換與拒絕後的草稿。
- React 比對 `getSnapshot` 需要參考穩定。曾出現 `Maximum update depth exceeded`，原因是 `@assistant-ui/tap` lock drift 讓舊 core 訂閱錯 `_core` 而非 `_stateBinding`，未連線狀態反覆配置新物件。先核對 lockfile 與 audited patch，再測真實快速 scroll。

## Project、transcript 與 Plan

- Project Delete Group 的 Bun SQLite `changes` 包含 cascade，會誤觸 direct row 數量檢查。改用 `DELETE … RETURNING id` 數 direct sessions。
- transaction 前同時檢查 DB archive／namespace 與 live SessionCache，因為重連狀態可能已更新在 cache，DB 尚未知。任一不符即整筆拒絕。
- Sidebar 搜尋、pinned/hidden rows 不能截斷群組成員。header keyboard handler 只處理自己，避免吞掉 Copy Path／New Session。
- Codex 一則輸入在 Hub 顯示兩列：舊 `webapp` row 的 `localId` 為 null，接著相同文字出現帶 UUID 的 `cli` mirror，只有一個 `turn_complete`，是重複持久化。首次 storage 前要為同一 intent 固定 `localId`，Codex mirror 沿用；獨立發送同一文字須有不同 ID。[Hub #2069](https://github.com/tiann/hapi/pull/2069) 與 [Web #1436](https://github.com/tiann/hapi/pull/1436) 都已合併 upstream；判斷某機是否含修復，仍須看該實例的 runtime 版本與真實發送。
- Codex duration 用獨立 `turn_duration` metadata，重送 token_count 會重算用量。用 live start／matching completed turn 計算；local 用 record timestamp，remote/shared 在 async queue 前取 receipt time。
- 持久化的尾頁可缺起始 user row。關聯 native turn ID，涵蓋 Code Mode hook、late token_count 與既有無標記資料；避免舊 turn 覆寫較新 usage。
- Live Plan call/result IDs 要在同 turn 內穩定、跨 turn distinct，否則會重用舊 Plan 卡片並清掉摘要。

## Runtime 與 path

- Bun compiled child 的 `process.cwd()` 會解析 symlink。目錄 guard 仍需區分 logical path；編譯分支有明確 cwd 時用既有 `HAPI_INVOKED_CWD`，不要放寬 Hub 匹配。
- Pi RPC delta 已排進 promise chain 時，rejection／cleanup flush 需要進同一 queue 並 await，避免掉最後一段。純 CPU 的圖片註冊保持同步，可去掉這個排序依賴。
- 讀本地檔要在同一 FD 做 fstat 與有界讀取，檢查增長、保證 close、避免 FIFO 阻塞。保留完整 PNG magic、error status 與 nested image payload。
- Pi execute signature 以 pinned tag 為準。驗證要用實際 RPC、原 extension 與隔離的 model endpoint。
