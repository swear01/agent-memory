---
title: Ubuntu 上升級 NVIDIA 驅動與 CUDA：套件來源、dkms status 是空的、沙箱裡 nvidia-smi 失敗
scope: domains/gpu
status: active
updated: 2026-12-28
tags: [nvidia, cuda, driver, dkms, ubuntu]
---

- 只要新 Toolkit、不動驅動：用 NVIDIA repo 裝 `cuda-toolkit-<ver>` 並加 `--no-install-recommends`。CUDA 13.5 的 PTX 若要在執行期 JIT，仍需較新的驅動；已編好的 cubin 不受影響。
- 2026-12 時 Canonical 的驅動到 615，620 只有 NVIDIA repo 的 `nvidia-open`（DKMS）。
- 用 Canonical 預編的 `linux-modules-nvidia-*` 時，`dkms status` 是空的屬正常；重開前改查要開的 kernel 是否已有模組。
- 受限沙箱沒有 `/dev/nvidia*` 時，`nvidia-smi` 會說無法與驅動通訊，不代表主機驅動壞了。看 `/proc/driver/nvidia/gpus/*/information` 和 `lspci`，或在沙箱外查。

自動化重開見 [無人值守重開腳本](../../tools/ubuntu/unattended-reboot-script-guards.md)。

私人細節：用 `qmd.sh --private` 搜尋「GPU 維護 驅動」。
