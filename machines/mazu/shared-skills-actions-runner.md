---
title: GitHub Actions runners on Mazu
scope: machines/mazu
projects:
  - shared-skills
  - transfer_MAC
  - ICCAD2026B
status: active
confidence: high
created: 2026-08-25
updated: 2026-12-22
tags:
  - github-actions
  - docker
  - rust
  - mazu
---

# GitHub Actions runners on Mazu

## 替換 runner 時出現 session 衝突

- 離線註冊不代表 runner 已持久化重建。
- 替換 reusable runner 時可能短暫出現 `A session for this runner already exists`。等舊 GitHub session 過期，並確認新 listener 的 log 出現 `Listening for Jobs`，再重跑 queued checks。

## shared-skills 與 transfer_MAC 的持久 runner

- `mazu-shared-skills` 是 `swear01/shared-skills` 預定的 reusable runner，label 為 `mazu-ci`。
- 恢復用容器曾使用 `myoung34/github-runner:2.336.0-ubuntu-noble`，但 log 出現 `Runner reusage is disabled` 與 `Ephemeral option is enabled`。每個容器只處理一個 job，移除 runner 設定後以 Docker restart policy `no` 退出。這種容器不能當成持久 runner。
- 持久設定使用 repo runners `mazu-shared-skills` 與 `mazu-transfer_MAC`，image `myoung34/github-runner:2.336.0-ubuntu-noble`，label `mazu-ci`，Docker restart policy `unless-stopped`。`/runner-config` 與 `/_work` 各用獨立的持久 volume，並掛載主機 Docker socket 給 nested gitleaks 使用。
- 設定 `CONFIGURED_ACTIONS_RUNNER_FILES_DIR=/runner-config` 與 `DISABLE_AUTOMATIC_DEREGISTRATION=true`。不要設定 `EPHEMERAL`，這個 image 只要值非空（包括 `false`）就會啟用它。
- 初次註冊後，等 runner 閒置，再重建容器：使用已存的 config，不帶 `RUNNER_TOKEN`。

## ICCAD2026B runner

- `mazu-iccad2026b` 是 `swear01/ICCAD2026B` 的 reusable Docker runner，labels 為 `ubuntu-22.04` 與 `mazu-ci`。
- Image source 是 `$HOME/.local/share/github-actions-runner/iccad2026b/Dockerfile`。Image 必須提供 PyYAML、rustup、stable Rust、rustfmt 與 clippy。Rust 位於 `/opt/rustup` 與 `/opt/cargo`，`/opt/cargo/bin` 要在 `PATH` 上。
- 目前 image tag（2026-08-25）是 `iccad2026b-actions-runner:2.336.0-jammy-rustup`。
- Persistent volumes：`mazu-iccad2026b-config-v2:/runner-config` 與 `mazu-iccad2026b-work:/_work`。
- 一般整合 CI 與正式 release 分開。一般 CI 用 `mazu-ci`；正式 release job 用專用 label `mazu-ci-release`。
- Release runner 提供 rootless Podman，且不能暴露 `/var/run/docker.sock`。Workflow 會在 build 前驗證這兩點。
- Release 專用部署：外層 Docker container `mazu-iccad2026b-release`，image `iccad2026b-actions-runner:2.336.0-jammy-rustup-release`，image source `$HOME/.local/share/github-actions-runner/iccad2026b-release/Dockerfile`。Volumes 為 `mazu-iccad2026b-release-config:/runner-config`、`mazu-iccad2026b-release-work:/_work` 與 `mazu-iccad2026b-release-podman:<runner-home>/.local/share/containers`。
- Release ABI 來自 `manylinux_2_28_x86_64`，不是 Ubuntu 主機 image。

## Nested rootless Podman

- 需要 `slirp4netns`，且 `/etc/subuid` 與 `/etc/subgid` 都要有 `runner:100000:65536`。
- 在這台 Docker 主機上，外層 runner container 需要 `--privileged` 才能建立 Podman namespace，但仍以 UID 1001（`runner`）執行，且不掛 Docker socket。
- 若 image 預設的 `RUN_AS_ROOT=true` 搭配 `--user runner` 覆寫，container 會 restart loop，出現 `ERROR: RUN_AS_ROOT env var is set to true ... UID '1001'`。重用已存的 runner config 時，設定 `RUN_AS_ROOT=false`。
- 持久化的 Podman store 使用 `vfs`，`podman info` 會印出 `User-selected graph driver "overlay" overwritten by graph driver "vfs" from database`。這訊息很吵。不要在 active job 中為了消除它而刪除 libpod state。
