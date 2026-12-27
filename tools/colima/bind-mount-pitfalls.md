---
title: "Colima：掛進容器的檔案變成目錄（EISDIR）、SQLite WAL 遺失寫入、健康檢查打到主機舊程序"
scope: tools/colima
status: active
updated: 2026-12-28
tags: [colima, docker, macos, bind-mount, sqlite]
---

- **從 macOS `/tmp` 掛進容器的單一檔案變成目錄，讀取時 `EISDIR`；或容器內寫檔成功，主機的 `/tmp/...` 卻是空的。** Colima 沒有把 `/tmp` 分享給 VM，也不報錯。改用家目錄底下的路徑。
- **容器裡的 SQLite 少了最近的寫入。** 資料庫放在 Mac 掛進來的目錄、又用 WAL 模式時發生。單一寫入者改用 `journal_mode=DELETE` 後就保得住；`-wal` 檔遺失是推得的原因。
- **健康檢查通過，容器其實已經當掉。** 回應的是主機上占著同一個埠的舊程序。測試前先確認埠沒人用，並看容器狀態。
- **`error getting credentials … docker-credential-desktop: executable file not found`。** 只拉公開映像時，用 `DOCKER_CONFIG` 指向內容為 `{}` 的暫時設定目錄；這會失去 docker context，要另用 `DOCKER_HOST` 指向 Colima 的 socket。

CPU 偏高見 [分層診斷](host-vm-cpu-triage.md)。
