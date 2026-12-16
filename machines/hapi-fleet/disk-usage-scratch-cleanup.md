---
title: Fleet 本機根磁碟主要被 /var/tmp EDA 暫存與 Hub DB 升級備份占滿
scope: machines/hapi-fleet
status: active
updated: 2026-12-16
tags: [hapi, storage, cleanup, var-tmp, hub, sqlite]
---

# Fleet 本機根磁碟主要被 /var/tmp EDA 暫存與 Hub DB 升級備份占滿

## 判斷順序

- mazu、cthulhu、athena、valkyrie 的 `/home` 是 NAS NFS，本機容量看 `/` 的 `/var/tmp`（與 `/opt`）。不要對 `/` 或 `/home` 遞迴 `du`/`find`；用 `du -x -d1 -BM /var/tmp`。zeus 是 98G 小根碟，主占用量在 `/usr`、`/var`。
- mazu 的 Hub 在 `/var/tmp/hapi-hub`：每次 Hub 升級前按 `upgrade.md` 手動以 sqlite backup 產生約 6–7 GB 的 `hapi.db.pre-<tag>-<timestamp>`，舊的沒有自動保留期。成功升級並驗證 Hub、schema 與 `quick_check` 後，只保留最新一份 pre-upgrade backup（及其 `-shm`/`-wal`），刪除其他 `hapi.db.pre-*` 與已不需要的 `hapi.db.bak-*`；`hapi.db` 本身變大先另查，不要在服務中使用中直接 vacuum。備份檔不是問題時再查 `/var/tmp` 與 `/opt`。

## /var/tmp 清理邊界

- 主要來源是 SCE／AIG／`r1540_*` sweep 的 task 目錄（每個數百 MB 到數 GB）。`r1540_w1e_dbt100_score_*`、`*_cts_oc_*` 常有仍在跑的 process 以它們為 cwd，不能只憑目錄名稱刪；動之前掃 `/proc/*/cwd` 與 `/proc/*/fd/*`，保護所有命中的 top-level 目錄。
- 永遠保留：`hapi-*`（各機本機 HAPI_HOME 與 mazu hub）、`qmd-memory-*`、`*-archive-*`（SCE 證據搬移區）、`swear01-codex-sqlite`、`home-cleanup-*`、`systemd-*`、dot 開頭目錄，以及 `~/agent-memory` 內明文引用作為證據的 `/var/tmp/...` 路徑（例如 `xm-duty-gpt`）。SCE 11/30 的 `cthulhu-tmp-archive-20261130`／`valkyrie-tmp-archive-20261130` 是證據位置，不是可刪 scratch。
- 安全批次是「整棵樹 7 天內沒有寫入、且無任何 live process 引用」的舊 top-level 目錄；這仍可能替還在跑的大型 sweep（例如此時另有 <7 天的 r1540 目錄）釋放約 40–75 GB/台。大於 7 天的公告大小是 `du -sx -BM`，用最深 4 層內最大 mtime 算齡。刪完以 `df -h /` 逐台記錄前後，並確認 mazu Hub `/health` 200 與 `hapi-hub`/`hapi-runner`/`hapi-tunnel` 為 active。
- 刪除時可能遇到別人或 root 擁有的子目錄或 Docker／annotations 造成的 `Permission denied`/`Operation not permitted`，只回報殘留大小；不要為此加 sudo 或改權限。
- 剩餘大戶是進行中的 r1540 sweep（三台各約 130–170 GB）、SCE 證據 archive 與 `/opt/valkyrie-infer/models`（34 GB）。要再釋放需先確認 sweep 完成且結果已寫入 repo／NFS 證據，不能當一般舊 scratch 刪。
