---
title: "手機切回網頁後一直顯示 Reconnecting，但操作都正常"
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, web, mobile, sse, eventsource, reconnect]
---

**原因（讀原始碼推得）。** 提示條只反映 SSE，一般操作走 REST。切回來時，新的 `EventSource` 可能卡在 CONNECTING，不再觸發 `onopen` 或 `onerror`。HAPI 的每條連線又只准主動重連一次，就沒有人會放棄這條死連線。

**修法。**

- 回到前景時，超過一個心跳間隔（45 秒）沒收到資料就換新連線。
- 新連線 10 秒沒有 open 就放棄重建。這條路要能繞過「已要求重連」的旗標。
- 延遲幾秒再顯示提示條只能減少閃爍，治不了卡住。

用假的 EventSource 和假計時器測過，沒有真機休眠的驗證。上游 issue #1559、PR [#1562](https://github.com/tiann/hapi/pull/1562)；先查目前版本是否已包含。
