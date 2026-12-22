---
title: AIG Lab 雲端 VM：專案、地區與 Spot 選擇
scope: projects/aig-lab
status: active
created: 2026-12-23
updated: 2026-12-23
tags: [AIG Lab, gcp, spot, compute-engine]
---

# AIG Lab 雲端 VM：專案、地區與 Spot 選擇

- CPU 實驗主力是 GUPS 第二台（ieda2，24 實體核心、250 GB），GCP 只在它忙碌或停機時補位。使用者同意在該機用 root 執行 podman 來限制每題資源，但要等 CVSD 跑完並經他確認才設定。該機是 cgroup v1，rootless 容器設不了 CPU 和 RAM 上限。訂閱用量由使用者自己控管，不要另設停止線。
- 雲端 CPU 實驗只用獨立專案「AIG Lab VM」（`aig-lab-vm-1223367`），不要開在 Workspace Login、GitHub Code Review 等其他專案。負載仍由使用者設計中；使用者說開跑前，不上傳映像、不開 VM。
- 成本要留在免費額度內。支出上限不支援 Compute Engine，預算只會通知。每台 VM 都設 `--max-run-duration` 和 `--instance-termination-action=DELETE`，並用 Spot。
- 比每塊錢的運算量（CoreMark ÷ 時價），不要只比每核價格。2026-12-23 首選 `us-west3` 的 `c2d-standard-32`（只在 `us-west3-c`；AMD Milan），同價位運算量約為 `us-west4` E2 的 1.8 倍。收回率資料只有一天，可取得性查不到，要實際開機才知道。備選 `northamerica-northeast2` 的 `n2-standard-32`。Spot 會調價，開機前重查。
- 先查三層 CPU 上限再報規格：全球 `CPUS_ALL_REGIONS` 32、該區 `CPUS`、該機型（E2、T2D、C3D 各 24，N2D 16，C2D、N2 至少 100）。`machine-types describe` 成功只代表規格存在，不代表開得了；E2 32 核就因機型上限 24 而不能用。
- 使用者要每次開機前動態選機型：查各區時價與收回率 → 排除超過 CPU 上限的 → 依每塊錢運算量排序 → 逐一嘗試開機。腳本尚未寫。同一組對照固定用同一機型，只有出題、驗收等工作可換。硬碟綁機房，映像與結果放雲端儲存空間。試跑後改用實際工作的速度排序，不再用 CoreMark。
- `us-west8` 有列在價目表，但專案看不到該區（`was not found`），不要再試。
- 解題容器要 4 核、16 GiB，主機另留 8 GiB 和 4 核，所以 32 核、128 GB 最多同時跑 7 題。E2 的 CPU 型號不固定，不要拿來比較執行時間。雲端 CPU 組不能併入 Astra 的共享 GPU 批次。
- 選機型前查收回率與可取得性。GA 指令曾回 `The service is not available for this project`，改用 beta；較舊的專案兩種資料都可能查不到。收回率是當天停止的 Spot VM 中被收回的比例，不是每小時機率，資料天數少時只作參考。

```bash
gcloud beta compute advice capacity-history --project=aig-lab-vm-1223367 --region=us-west3 --machine-type=c2d-standard-32 --provisioning-model=SPOT --types=PREEMPTION,PRICE
gcloud beta compute advice capacity --project=aig-lab-vm-1223367 --region=us-west3 --provisioning-model=SPOT --size=1 --instance-selection-machine-types=c2d-standard-32 --target-distribution-shape=any
```

- 被收回的解題要整題重跑，並重耗訂閱額度，因為工作區在 tmpfs。不需要模型的工作（出題、驗收、搜尋）優先放 Spot，每完成一份就把結果傳出 VM。
