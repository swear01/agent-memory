---
title: 免重開機切換 NFS 版本：systemd 顯示的狀態會誤導，snap 留住舊掛載
scope: tools/systemd
status: active
updated: 2026-12-28
tags: [nfs, fstab, automount, snap, mount-namespace]
---

要正常卸載再掛載，不能用 remount 或 lazy unmount。容易誤判的地方：

- `daemon-reload` 後掛載還在使用時，`systemctl show -p Options` 可能仍顯示核心現役的版本。用 `systemctl cat <掛載>.mount` 檢查產生的設定。
- 用 `findmnt -rn -t nfs4 -M <掛載點> -o SOURCE,OPTIONS` 看實際版本。有 systemd automount 時同一路徑還有一筆 autofs，`-t nfs4` 可以排除它。
- 手動 `mount` 之後，`.mount` 是 active 而 `.automount` 是 inactive，不代表 fstab 沒產生 automount unit。
- 「目前沒人寫入」不足以判定可以切換：唯讀檔案、工作目錄和記憶體映射也會占用掛載。
- Snap 的持久 namespace 會留住舊的 `/home`，例如 `snapd-desktop-integration`。先暫停使用它的服務，執行 `snap-discard-ns snapd-desktop-integration`，再恢復服務。查到舊視圖（`/proc/<pid>/mountinfo` 還有舊的 MAJ:MIN）才需要這樣做。

NAS 重開可能較慢時，非 home 的掛載可用 `nofail,x-systemd.automount`；`/home` 不要這樣做，見 [NFS home automount 卡開機](nfs-home-automount-boot-hang.md)。

私人細節：用 `qmd.sh --private` 搜尋「共用工具目錄 NFS 掛載」
