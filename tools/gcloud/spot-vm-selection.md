---
title: GCP Spot VM：查收回率回 service is not available、CPU 配額與地區
scope: tools/gcloud
status: active
updated: 2026-12-28
tags: [gcp, spot, compute-engine, quota, preemption]
---

# GCP Spot VM：查收回率、CPU 配額與地區

- **規格存在不代表開得了。** 先查三層 CPU 上限：全球 `CPUS_ALL_REGIONS`、該區 `CPUS`、該機型系列（例如 E2、N2D、C2D 各自計算）。`machine-types describe` 成功只證明規格存在；曾有專案的 E2 上限是 24 核，32 核機型就開不起來。
- **價目表有列的地區，專案不一定看得到。** 指令回 `was not found` 就換一區，不要重試。
- E2 的 CPU 型號不固定，不要拿來比較執行時間。同一組對照固定用同一機型。

## 查收回率與可取得性

GA 指令曾回 `The service is not available for this project`，改用 beta。有些專案兩種資料都查不到，只能實際開機才知道。

```bash
gcloud beta compute advice capacity-history --project=<project-id> --region=<region> --machine-type=c2d-standard-32 --provisioning-model=SPOT --types=PREEMPTION,PRICE
gcloud beta compute advice capacity --project=<project-id> --region=<region> --provisioning-model=SPOT --size=1 --instance-selection-machine-types=c2d-standard-32 --target-distribution-shape=any
```

收回率是當天停止的 Spot VM 中被收回的比例，不是每小時機率。資料天數少時只作參考。

私人細節：用 qmd.sh --private 搜尋「雲端 VM Spot 專案選擇」
