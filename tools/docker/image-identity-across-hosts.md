---
title: 跨主機確認是同一個 Docker 映像：.Id 不同、docker load 缺 manifest.json
scope: tools/docker
status: active
updated: 2026-12-28
tags: [docker, containerd, buildx, OCI, image-id, config-digest, docker-load]
---

# 跨主機確認是同一個 Docker 映像

## 同一個映像，兩台的 `.Id` 不同

- containerd store 的 `.Id` 是 index／manifest digest，傳統 store 是 config digest。身分比對 config digest 和完整的 RootFS `diff_ids`；各主機的 `.Id` 登記成允許清單，啟動前核對。
- 不必為了讓 ID 一致而切換 Docker 的儲存後端，那會影響同機其他人。
- 要從 containerd store 取得 config digest 可以匯出映像再讀。10.7 GB 約花 1 分 40 秒，占用 daemon 的 CPU 與 I/O，不要在量測中做。

## archive 在某一台載不進去

- **症狀：** 同一份 tar 在 containerd store 的主機可以載入，在傳統 store 的主機 `docker load` 報 `does not contain a manifest.json`。
- **做法：** tar 是純 OCI layout。在同一個 tar 補上 Docker 格式的 `manifest.json`（`Config` 指向 config blob，`Layers` 依 manifest 順序列出）。兩種 store 都載入成功，ID 不變，不必重建。
## 換成 buildx 後，自己的檢查程式全部報不符

從 daemon 建出的紀錄有單一 `id`；從 archive 建出的可能只有一組 ID 清單，檢查程式只讀 `id` 就在每一批開始時判定 `image mismatch`。換建置方式時，用新舊兩種真實紀錄各跑一次開跑前檢查，單元測試的假資料抓不到。
