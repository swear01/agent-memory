---
title: 用 Docker 跑持久的 GitHub Actions self-hosted runner（myoung34 映像）
scope: tools/github
status: active
updated: 2026-12-28
tags: [github-actions, docker, podman, self-hosted-runner]
---

以 `myoung34/github-runner:2.336.0-ubuntu-noble` 實測。

## 只跑一個 job 就消失

log 出現 `Runner reusage is disabled` 與 `Ephemeral option is enabled` 時，容器每次只處理一個 job，之後移除 runner 設定並退出。

- 不要設定 `EPHEMERAL`。這個映像只要值非空就啟用，寫 `false` 也一樣。
- 設 `CONFIGURED_ACTIONS_RUNNER_FILES_DIR=/runner-config`、`DISABLE_AUTOMATIC_DEREGISTRATION=true`，`/runner-config` 與 `/_work` 各用獨立的持久 volume，restart policy 用 `unless-stopped`。
- 首次註冊後，等 runner 閒置，再用已存的設定重建容器，不帶 `RUNNER_TOKEN`。

## `A session for this runner already exists`

替換 runner 後的短暫現象。等舊 session 在 GitHub 端過期，確認新 log 出現 `Listening for Jobs`，再重跑排隊中的檢查。GitHub 上顯示離線，不代表 runner 已能持久重建。

## 容器內跑 rootless Podman

- 需要 `slirp4netns`，且 `/etc/subuid`、`/etc/subgid` 都有 `runner:100000:65536`。
- 用 `--user runner` 時一直重啟並報 `ERROR: RUN_AS_ROOT env var is set to true ... UID '1001'`：設 `RUN_AS_ROOT=false`。
- 訊息 `User-selected graph driver "overlay" overwritten by graph driver "vfs" from database` 只是持久化的 store 用了 `vfs`。有 job 在跑時，不要為了消除它而刪 libpod 狀態。
