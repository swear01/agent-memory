---
title: Vault Hunters Remastered 小服務器運維（utux）
scope: projects/dvlab-mis
status: game server stopped 2026-11-19; notes kept for a possible restart
updated: 2026-12-22
---

# 狀態

- `vault-hunters.service` 於 2026-11-19 已 `disable --now`，開機不會啟動。規劃 utux 資源時不必替它保留。
- 備份計時器於 2026-12-21 已 `disable --now`，舊備份已清除。保留的唯一副本是 Gaia 上 swear02 家目錄 `backups/utux-vault-hunters/daily-20261221T052441Z.tar.gz`（已與伺服器目錄逐檔比對）。
- 重啟伺服器時要一併 `enable --now vault-hunters-backup.timer`。
- 不能因 Minecraft 或備份成功就把 NIS/NFS 完整重開機驗證標成完成；共享家目錄切換與整機重開機仍未完成。

# 清理版世界與整合包

- 清理版世界在 swear01 家目錄 `playground/vault-hunters-s3/`：可放進 `saves/` 的世界 zip，以及整合包。伺服器端已驗證載入，客戶端匯入未測。原世界未改。
- 精簡版在 `slim/`（世界 24.5 MB、整合包 53 MB，去掉可重算的光照）。伺服器端驗證光照重算且物品無缺，已放進使用者 Google Drive 的 `minecraft mod instances`。
- 整合包最終用 `slim/Vault Hunters 3rd S3.mrpack`（清單直接寫 forgecdn 網址，與使用者既有收藏同格式）。Prism 12 實際匯入尚未驗證。

# 控制台與管理

- 只開本機 FIFO 控制台，不開 RCON。指令：`sudo /usr/local/sbin/vault-hunters-console '<command>'`，可用 `list`（在線玩家）、`whitelist add <ID>`、`op <ID>`。
- FIFO 是單向寫入，沒有回應；用 `journalctl -u vault-hunters -n <行數>` 或 `logs/latest.log` 驗證。
- utux 沒有對外 SSH 埠，從公開伺服器（如 zeus）以 ProxyJump 連到內網位址；本地 SSH 設定已配置 ProxyJump。
- OP 權限等級 4，持久化於 `ops.json`；目前 `swear01` 與 `Cell_phone_9914` 為 OP。
- 每日臺灣時間 04:25 開始 5 分鐘、1 分鐘、10 秒的遊戲聊天通知，04:30 正常停服備份後重啟。這不是偵測 Vault 後延後維護。

# 入口與設定

- 公開入口共用既有網站主機的公開位址，只轉發 Minecraft TCP 埠；沒有配置 Minecraft proxy，也沒有為新主機新增整機 1:1 NAT。
- 公開入口：`140.112.171.142:25565`（inari 網站主機 port-forward，建議共用入口）與 `140.112.171.143:25565`（utux 1:1 NAT）。兩者都回 MOTD `dvlab server`、max 8；server-list sample 含玩家名稱時，可不靠 FIFO 做 `/players`。域名、位址與路由規則的精確值以受限網路手冊為準；外網查詢不等於真人登入驗證。
- `server-icon.png` 採 DVLab 官方 Logo（64x64 RGBA）。
- 約四位朋友、槽位 8 人，不固定同時上線。保持正版驗證與白名單；關閉 PvP，一人睡覺可跳夜晚；Vault 戰鬥 Normal、死亡模式 NORMAL、研究隊伍加價啟用。不要自動由白名單建立研究隊伍。
- Loot 倍率：內建 `vaultLoot` 沒有 1.25 倍率，保持 NORMAL。改的是 16 份一般 wooden/gilded/living/ornate 數字等級寶箱 loot table，uniform roll 由 12–15 改為 15–19，平均 34/27 ≈ 1.2593。這不是精確 1.25，也不是每箱固定 +25%。Raw、Strongbox、Treasure、礦石、金幣堆與完成獎勵未改。路徑 `config/the_vault/gen/1.0/loot_tables/`；改前保留原檔，驗證只有預期 roll 改變。升級可能覆蓋，不能對已修改的值重複乘倍率。
- `the_vault reloadcfg gen` 可載入此設定；實測約 11 秒主執行緒停頓，安排在無在線玩家時操作。

# 模組包

- 非正式、無獨顯主機上的朋友服使用官方 Server Pack 2.0.4（CurseForge file 8502840），客戶端對應 2.0.3（file 8502758）。兩者核心模組皆為 `the_vault-1.18.2-20.0.3-remastered.6872.jar`（SHA256 fc6adfeb… 一致），Minecraft 1.18.2、Forge 40.3.11、Java 17。
- 官方 Server Pack 的 `config/bcc-common.toml` 殘留 `modpackVersion = "2.0.2"`，Better Compatibility Checker 會報紅叉；已手動改為 `2.0.3`，與主流客戶端一致。
- 不要直接用 Server Pack 附的 `manifest.json` 做客戶端包：它殘留 2.0.1，160 個編號中有 3 個比伺服器 `mods/` 舊。正確 CurseForge file ID：the_vault 6872 為 8502584（manifest 寫 8489198）、buildscape 3.0.8-VH 為 8502717（寫 8390639）；VaultLootBeams 1.0.2 用 Modrinth `BBHJcFQE/9rv7KDIb`（寫 7919752）。做法是逐檔下載後以 sha1 與伺服器 jar 比對，不能只比清單。
- forgecdn 網址的檔名必須完全正確，錯了回 403/404。`cursemaven.com/curse/maven/x-<project>/<file>/x-<project>-<file>.jar` 只需編號即可下載，可用來辨認某編號實際是哪一版。
- 升級前重新核對官方版本與 client/server 相容性；不要把舊版 Third Edition 當作同一模組包。
- 世界精簡工具：`playground/mc-world-prune/mcprune.py`，不加 `-o` 只試算；手工地圖不可裁剪，刪掉不會長回來。清理不能只看 `InhabitedTime`：End 中命名寵物所在 chunk 為 0，還要保留玩家方塊實體、開過的箱子、傳送門、命名／馴服生物，並外擴緩衝。客戶端匯入與 Prism 12 實際匯入尚未驗證。

# 備份與 NAS

- 本機與 NAS 各保留 7 份 daily、4 份 weekly。NAS 掛載失敗時仍先產生本機備份；原先在跑的遊戲會重啟，備份工作回報 NAS 同步失敗。
- 暫時的 Gaia NFS 掛載在重開後會消失。04:25 排程仍完成本機壓縮檔，但只留下本機副本。為既有 `/mnt/utux-nfs-test` 增加原生 systemd mount，只在需要時啟動，`StopWhenUnneeded=yes` 讓備份結束後卸載。本機 `/home` 不承載這個掛載。
- `vault-hunters-backup.service.d/10-nas-mount.conf` 使用 `WantsMountsFor=/mnt/utux-nfs-test`，掛載失敗時備份服務仍會產生本機副本。
- 補傳既有本機備份時，沿用備份鎖、核對檔名與 NAS mount source，以原使用者寫入 NAS 暫存檔，逐位元組比對後才改為正式檔名，保留既有備份與保留策略。
- 完成真人登入、拒絕非白名單、Vault 體驗與多人負載等驗收，仍需另外進行。

# 相關

- 正式 Minecraft 維運 runbook 獨立；帳密／硬體回 Overview，IP/MAC/NAT 回 network manual，主機 NIS/NFS 實作回 New Server Setup。
- Discord 狀態 bot：zeus 上 `dvlab-mc-discord-bot.service`（systemd enabled），程式在 swear01 家目錄 `dvlab-mc-discord-bot`，重用 DVLAB Bot；狀態欄活動名稱 `minecraft N/8 players`（Watching）；slash `/status` `/players` `/ip`。細節見 `minecraft-discord-bot-plan.md` 與 `machines/zeus/dvlab-mc-discord-bot-systemd.md`。
