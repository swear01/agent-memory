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
- `~/.local/state/r1540x` 的 harness 以 `mktemp -d /var/tmp/r1540_*` 建每個 job 的工作目錄，EXIT trap 只寫 `times`／`exit`，不刪目錄；2026-12-16 仍在跑的 r1540 在 cthulhu／athena／valkyrie 已累積約 132／169／169 GB（上千個目錄，3–5 天前的舊批次佔多數），且 NFS state 可能有 `location`／symlink／後續 scoring 讀取這些路徑。不要只憑「無 live cwd」整批刪；需先確認 campaign 結束、結果已匯出或逐一核對 state 引用，再依授權清。
- 以檔案擁有者看本機用量可用 root bind mount：`sudo mount --bind / /run/rootcheck` 後 `find /run/rootcheck -xdev -type f -printf '%U %s\n' | awk ...` 加總（swear01 的 uid 1058）；這樣可把使用者的暫存與 root 的 Docker system 分開。
- 剩餘大戶是進行中的 r1540 sweep（三台各約 130–170 GB）、SCE 證據 archive 與 `/opt/valkyrie-infer/models`（34 GB）。要再釋放需先確認 sweep 完成且結果已寫入 repo／NFS 證據，不能當一般舊 scratch 刪。

## Docker／containerd（要 sudo 才看得到）

- 一般帳號的 `du /var` 會漏掉 root-owned 的 `/var/lib/docker`、`/var/lib/containerd`。曾見 cthulhu 83 GB、valkyrie 122 GB、athena 60 GB、mazu 22 GB；用 `ssh su_<host>` 的 `sudo -n docker system df` 與 `docker ps -a` 盤點，或以 `sudo mount --bind / /run/rootcheck` 後 `du -x`。mazu、athena 是 containerd image store（`docker info` 的 Driver `overlayfs`，實際內容在 `/var/lib/containerd`），`/var/lib/docker` 很小；不要把 containerd 與 docker 目錄大小重複相加。
- 安全可先做：`sudo docker container prune -f`（只刪 stopped/created/dead，valkyrie 曾一次釋放 75 GB 的 exited container writable layer）、`sudo docker builder prune -af`、`sudo docker image prune -f`（只刪 dangling `<none>`，cthulhu 曾釋放 15.6 GB）。`docker system df` 的 Build Cache 與 Images 大小可能共用 blob，df 不一定等量下降。
- 仍佔空間但需先確認的：未使用但有 tag 的 images（`docker system df` reclaimable 可能達 20–65 GB／台，含學生或舊專案的本機自建 image 如 gqsat、cada*、opentitan、resynp3d、dvlab-eda 舊版）。刪前列出 repository:tag、建立時間、是否有 stopped container 引用，保留現役／近期／無來源可重建的 image；不要未經確認直接 `docker image prune -a`，也不要手刪 overlay2 或 volume。
- 保持 running container 不動（例：athena `aig-gpu`、valkyrie `ot_howardcho_lab_142`）。刪完以 `docker ps` 與 `df -h /` 核對。
