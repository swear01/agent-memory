---
title: DVLab Minecraft Discord Bot 現況與操作
scope: projects/dvlab-mis
status: live
updated: 2026-12-22
---

# 現況

- Discord bot 跑在 zeus，systemd unit `dvlab-mc-discord-bot.service`（enabled + active）。Unit 細節見 `machines/zeus/dvlab-mc-discord-bot-systemd.md`。
- 程式路徑 `<zeus-home>/dvlab-mc-discord-bot`（Node，discord.js + minecraft-server-util + dotenv），process 以 `User=swear01` 執行。
- Bot 身份 `DVLAB Bot#8714`，由 Google 帳號 `dvlabdvlab` 經 Discord Developer Portal 管理。guild `NTU DVLab` `1155808217872466041`（主要頻道 `#⛏⛏⛏`），slash 指令已註冊。
- 狀態欄：activity Watching，名稱 `minecraft N/8 players`。Slash 只有 `/status`、`/players`、`/ip`。
- 輪詢目標 `140.112.171.142:25565`（inari 網站主機的 forward），`140.112.171.143:25565` 也會回應（utux 1:1 NAT）。
- Discord token 存在 zeus home 的 `.env`（mode 600）。不要進 git，不要貼到聊天。
- utux 遊戲已於 2026-11-19 停用；bot 目前狀態未查。
- Box 上的 NTU VPN 連得到校內網站（www、cool），但連 `140.112.171.x` 會逾時；部署與維運透過 Mac 的 SSH（`Host zeus`）進行。

# 操作（zeus）

- 狀態：`systemctl status dvlab-mc-discord-bot`
- 日誌：`journalctl -u dvlab-mc-discord-bot -f`
- 重啟：`sudo systemctl restart dvlab-mc-discord-bot`（需 swear02 或同等 sudo；swear01 在 zeus 沒有 sudo）
- 改程式後：如有新依賴先安裝，再重啟 unit。

# 資料來源

- v1 只用 Minecraft server-list ping 的 sample。玩家名稱缺失時才以 FIFO `list` 作 fallback。
- 監看的是 utux 上的 Vault Hunters Remastered（MOTD `dvlab server`），沒有 RCON；console 用 FIFO `vault-hunters-console`。
- FIFO ProxyJump fallback 只在 ping 不再回傳玩家樣本時再加。

# 範圍外（v1）

- 聊天橋接、帳號綁定、RCON、Paper plugins、LLM 自然語言、MIS/EDA 指令。

# 相關

- Vault Hunters 維運：`projects/dvlab-mis/vault-hunters-remastered-operations.md`
- Bot 品牌與素材：`projects/dvlab-mis/discord-bot-identity-and-assets.md`
