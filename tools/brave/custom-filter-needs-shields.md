---
title: Brave 開 Framegen 補幀後，動畫瘋彈幕消失：用自訂過濾器調 z-index
scope: tools/brave
status: active
updated: 2026-12-28
tags: [brave, shields, custom-filter, framegen, z-index, danmu]
---

Framegen 1.5.6 的補幀畫布放在播放器裡，`z-index` 是 2；彈幕層 `.vjs-danmu` 沒有設，所以被蓋住。不用改或重裝擴充，在 `brave://settings/shields/filters` 加一條規則（該站的 Shields 要開著才會套用；影響播放時，同時允許該站執行指令碼）：

```text
ani.gamer.com.tw##.vjs-danmu:style(z-index: 3 !important)
```

已在實頁確認彈幕層套用了新規則；補幀與彈幕同時實播未驗證。
