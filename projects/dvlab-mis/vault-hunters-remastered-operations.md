---
title: Vault Hunters Remastered small-server operations
scope: projects/dvlab-mis
status: game server stopped 2026-11-19; notes kept for a possible restart
updated: 2026-12-21
---

# Vault Hunters Remastered small-server operations

> **遊戲伺服器已停用**：`vault-hunters.service` 於 2026-11-19 依使用者要求 `disable --now`；2026-12-21 使用者再次確認已停止，兩個公開入口的 TCP 25565 皆連不上。以下「執行中」的描述是停用前的狀態，規劃 utux 資源時不必替它保留。備份計時器於 2026-12-21 依使用者要求 `disable --now`，舊備份已清除，只留 Gaia 上 swear02 家目錄 `backups/utux-vault-hunters/daily-20261221T052441Z.tar.gz`（與伺服器目錄逐檔比對一致）。重啟伺服器時要一併 `enable --now vault-hunters-backup.timer`。
>
> 2026-12-21 另做了清理版世界（614 MB → 98 MB），成品在 swear01 家目錄 `playground/vault-hunters-s3/`：可放進 `saves/` 的世界 zip，以及整合包（見下）。清理不能只看 `InhabitedTime`：End 有命名寵物所在 chunk 為 0，要再保留玩家方塊實體、開過的箱子、傳送門、命名／馴服生物，並外擴緩衝。伺服器端已驗證載入，客戶端匯入未測。原世界未改。之後再做精簡版（`slim/`，世界 24.5 MB、整合包 53 MB，去掉可重算的光照，伺服器端驗證光照重算且物品無缺），已放進使用者 Google Drive 的 `minecraft mod instances`。通用裁剪工具在 `playground/mc-world-prune/mcprune.py`（不加 `-o` 只試算；手工地圖不可裁剪，刪掉不會長回來）。整合包最終改用 `slim/Vault Hunters 3rd S3.mrpack`（清單直接寫 forgecdn 網址，與使用者既有收藏同格式）；Prism 12 實際匯入尚未驗證。
>
> **不要直接用 Server Pack 附的 `manifest.json` 做客戶端包**：它殘留 2.0.1，160 個編號中有 3 個比伺服器 `mods/` 舊。正確的 CurseForge file ID：the_vault 6872 為 8502584（manifest 寫 8489198＝6864）、buildscape 3.0.8-VH 為 8502717（寫 8390639＝3.0.6）；VaultLootBeams 1.0.2 用 Modrinth `BBHJcFQE/9rv7KDIb`（寫 7919752＝1.0.1）。做法：逐檔下載後拿 sha1 與伺服器 jar 比對，不能只比清單。forgecdn 網址的檔名必須完全正確，錯了回 403/404；`cursemaven.com/curse/maven/x-<project>/<file>/x-<project>-<file>.jar` 只需編號就能下載，可用來辨認某個編號實際是哪一版。

- 非正式、無獨顯主機上的朋友服使用官方 Server Pack 2.0.4（CurseForge file 8502840），客戶端對應 CurseForge 2.0.3（file 8502758）；兩者底層核心模組皆為 `the_vault-1.18.2-20.0.3-remastered.6872.jar`（SHA256: fc6adfeb... 一致）、Minecraft 1.18.2、Forge 40.3.11、Java 17，官方 ZIP 的 manifest 殘留 2.0.1 字樣。官方 Server Pack 的 `config/bcc-common.toml` 殘留 `modpackVersion = "2.0.2"`，導致 Better Compatibility Checker 判斷版本不合報紅叉，已手動修正為 `2.0.3` 與主流客戶端一致。升級前重新核對官方版本與 client/server 相容性；不要把舊版 Third Edition 當作同一模組包。
- 伺服器說明（MOTD）設為 `dvlab server`；伺服器圖示 `server-icon.png` 採用 DVLab 官方 Logo（64x64 RGBA）。
- 公開入口共用既有網站主機的公開位址，只轉發 Minecraft TCP 埠；沒有配置 Minecraft proxy，也沒有為新主機新增整機 1:1 NAT。域名、位址與路由規則的精確值以受限網路手冊為準，外網狀態查詢不等於真人登入驗證。
- 約四位朋友、不固定同時上線；槽位上限八人。保持正版驗證與白名單。Vault 戰鬥 Normal、死亡模式 NORMAL、研究隊伍加價啟用；關閉 PvP、一人睡覺可跳夜晚。不要自動由白名單建立研究隊伍。
- 戰利品目標約 1.25 倍：內建 `vaultLoot` 沒有此倍率，保持 NORMAL；16 份一般 wooden/gilded/living/ornate 數字等級寶箱 loot table，uniform roll 由 12–15 改成 15–19，平均為 34/27 ≈ 1.2593。這不是精確 1.25 或每箱固定增加 25%。Raw、Strongbox、Treasure、礦石、金幣堆與完成獎勵未改，物品權重與每次數量也未改。
- 對應路徑在遊戲目錄的 `config/the_vault/gen/1.0/loot_tables/`；改前保留原檔，驗證只有預期 roll 改變。升級可能覆蓋設定，不能對已修改值重複乘倍率。
- `the_vault reloadcfg gen` 可載入此設定；實測約 11 秒主執行緒停頓，安排無在線玩家時操作。日誌讀取 loot_tables 並成功 reload，只證明載入，不代表已做玩家開箱分布測試。
- 遊戲由 `vault-hunters.service` 執行，僅本機 FIFO 管理控制台，不開 RCON。每日臺灣時間 04:25 開始 5 分鐘、1 分鐘、10 秒遊戲聊天通知，04:30 正常停服備份後重啟；這不是偵測 Vault 後延後維護。
- 控制台管理與權限：utux 無對外 SSH 埠，由公開伺服器（如 zeus）透過 ProxyJump 連線至內網位址；本地端 SSH 設定已配置 ProxyJump。伺服器管理依賴本機 FIFO 控制台指令 `sudo /usr/local/sbin/vault-hunters-console '<command>'`，可熱執行 `list`（查在線玩家）、`whitelist add <ID>`（加白名單）及 `op <ID>`（授予權限）；因指令透過具名管道單向寫入，執行回應需由 `journalctl -u vault-hunters -n <行數>` 或 `logs/latest.log` 查驗。目前伺服器白名單已擴充至多位朋友（含 `Cell_phone_9914` 等），且在線的 `swear01` 與 `Cell_phone_9914` 皆已設為 OP（權限等級 4，持久化於 `ops.json`）。
- 本機與 NAS 各保留 7 份 daily、4 份 weekly。NAS 掛載失敗時仍先產生本機備份，原先有在跑的遊戲會重啟，備份工作回報 NAS 同步失敗。完成真人登入、拒絕非白名單、Vault 體驗與多人負載，仍需另外驗收。
- 主機的共享家目錄正式切換及整機重開機是另一項尚未完成的工作。不能因 Minecraft 或備份成功，就把 NIS/NFS 完整重開機驗證標成完成。
- 正式文件為獨立的 Minecraft 維運 runbook；帳密／硬體回到 Overview、IP/MAC/NAT 回到 network manual、主機 NIS/NFS 實作回到 New Server Setup。
- 2026-09-16 已透過共用網管帳號 Token 與 Docs API 增量寫回 Google Drive 正式文件《utux Minecraft 維運：Vault Hunters Remastered (private)》：包含版本映射、BCC 2.0.3 修正、MOTD (dvlab server)、DVLab 官方圖示與狀態驗收，並完成 text/plain 讀回校驗。

- 公開 join（LAN／Mac 可 ping）：`140.112.171.142:25565`（inari 網站主機 port-forward，建議文件化的共用入口）與 `140.112.171.143:25565`（utux 1:1 NAT）皆回 MOTD `dvlab server`、max 8，且 server-list sample 含玩家名稱時可不靠 FIFO 做 `/players`。
- Discord 狀態 bot（2026-09-29 已上線）：zeus 上 `dvlab-mc-discord-bot.service`（systemd enabled），程式在 swear01 家目錄 `dvlab-mc-discord-bot`，重用 DVLAB Bot；狀態欄活動名稱 `minecraft N/8 players`（Watching）；slash `/status` `/players` `/ip`。細節見 `minecraft-discord-bot-plan.md` 與 `machines/zeus/dvlab-mc-discord-bot-systemd.md`。

## 2026-11-19 utux 備份專用 NAS 掛載

- 暫時的 Gaia NFS 掛載在重開後消失，04:25 排程仍完成本機壓縮檔，但只留下本機副本。為既有 `/mnt/utux-nfs-test` 增加原生 systemd mount，使用原本的 Gaia NFS 匯出。mount 只在需要時啟動，`StopWhenUnneeded=yes` 在備份結束後卸載。本機 `/home` 不承載這個掛載。
- `vault-hunters-backup.service.d/10-nas-mount.conf` 使用 `WantsMountsFor=/mnt/utux-nfs-test`，會先嘗試掛載，掛載失敗時備份服務仍可產生本機副本。計時器仍是台北時間每日 04:25。
- 補傳既有本機備份時，沿用備份鎖、核對檔名及 NAS mount source，以原使用者寫入 NAS 的暫存檔，逐位元組比對後才改成正式檔名。這樣可保留既有備份及正常排程的保留策略。
- 11/19 補傳 `daily-20261118T202501Z.tar.gz`（5,016,376,487 bytes），逐位元組比對通過，掛載也在補傳完成後自動卸載。遊戲服務維持 disabled/inactive。下次自動執行是 11/20 04:25，已核對計時器。
