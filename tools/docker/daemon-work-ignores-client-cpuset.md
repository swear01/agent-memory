---
title: taskset 管不到 docker build／load／save：dockerd 會搶量測用的核心
scope: tools/docker
status: active
updated: 2026-12-28
tags: [docker, dockerd, buildx, taskset, cpuset, benchmark, interference]
---

# taskset 管不到 dockerd

- **症狀：** 量測批次綁在固定核心，`docker build` 也用 `taskset` 綁到別的核心，批次核心上仍出現容器外的 CPU 占用。平常中位數約 0.5%，建置與搬映像期間多組到 4–32%（同時有另一個沒綁核的 CI 容器，份額沒分開）。
- **編譯可以綁：** 用 `docker-container` driver 的 buildx builder，以 driver option 限制 `cpuset-cpus`。
- **匯入匯出綁不住：** 讓該 builder 直接輸出成 archive，不碰 daemon 的映像庫；`load`／`save` 排在兩批之間、下一批啟動之前，串成同一條命令鏈。單純複製 archive 不經過 daemon。
- **偵測：** 每個 run 記錄所屬核心的總 CPU 秒數減去自己容器的 CPU 秒數，連同時間和 load average，事後才能對出哪些組受影響。只問「你有沒有跑沒綁核的東西」不夠，回報常低估。
