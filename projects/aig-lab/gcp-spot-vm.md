---
title: AIG Lab 雲端 VM：專案、地區與 Spot 選擇
scope: projects/aig-lab
status: active
created: 2026-12-23
updated: 2026-12-23
tags: [AIG Lab, gcp, spot, compute-engine]
---

# AIG Lab 雲端 VM：專案、地區與 Spot 選擇

- 雲端 CPU 實驗只用獨立專案「AIG Lab VM」（`aig-lab-vm-1223367`），不要開在 Workspace Login、GitHub Code Review 等其他專案。負載仍由使用者設計中；使用者說開跑前，不上傳映像、不開 VM。
- 成本要留在免費額度內。支出上限不支援 Compute Engine，預算只會通知。每台 VM 都設 `--max-run-duration` 和 `--instance-termination-action=DELETE`，並用 Spot。
- 地區先用 `us-west4`：可用地區中 E2 Spot 最便宜。`us-west8` 有列在價目表，但專案看不到該區（`was not found`），不要再試。
- 解題容器要 4 核、16 GiB，主機另留 8 GiB。`e2-standard-16` 記憶體夠同時跑三題。E2 的 CPU 型號不固定，要比較執行時間時改用 C3D 或 C4D。雲端 CPU 組不能併入 Astra 的共享 GPU 批次。
- 選機型前查收回率與可取得性。GA 指令曾回 `The service is not available for this project`，改用 beta；較舊的專案兩種資料都可能查不到。收回率是當天停止的 Spot VM 中被收回的比例，不是每小時機率，資料天數少時只作參考。

```bash
gcloud beta compute advice capacity-history --project=aig-lab-vm-1223367 --region=us-west4 --machine-type=e2-standard-16 --provisioning-model=SPOT --types=PREEMPTION,PRICE
gcloud beta compute advice capacity --project=aig-lab-vm-1223367 --region=us-west4 --provisioning-model=SPOT --size=1 --instance-selection-machine-types=e2-standard-16 --target-distribution-shape=any
```

- 被收回的解題要整題重跑，並重耗訂閱額度，因為工作區在 tmpfs。不需要模型的工作（出題、驗收、搜尋）優先放 Spot，每完成一份就把結果傳出 VM。
