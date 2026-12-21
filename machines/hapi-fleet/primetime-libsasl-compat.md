---
title: PrimeTime 2026.03 native libsasl2.so.3 缺漏與 compat 目錄
scope: machines/hapi-fleet
project: dvlab-mis
status: active
confidence: high
created: 2026-09-11
updated: 2026-12-22
tags:
  - eda
  - synopsys
  - primetime
  - libsasl
  - ubuntu
---

# PrimeTime 2026.03：native `libsasl2.so.3` 缺漏

- 用真正的 launcher 環境查 `pt_shell_exec`；工具自帶 `shlib2` 與 Qt5，裸 `ldd` 顯示缺少內附項目時不能直接當作系統缺件。Ubuntu/glibc 2.43 上的外部缺件是 `libsasl2.so.3`。
- 從已核對 SHA 的 Rocky Linux 8 官方 `cyrus-sasl-lib-2.1.27-6.el8_5.x86_64.rpm` 抽 library、SONAME symlink 和 COPYING，放 `/apps/eda/synopsys/primetime/2026.03/lib/compat-rocky8`，只讓 `/apps/eda/env.sh` 的 `synopsys/primetime` 2026.03 分支設定 `libs=lib/compat-rocky8`。
- 不要裝 Rocky RPM 到宿主、改 vendor binary 或用 `.so.2` 代 `.so.3`。核對重複 source、不合法版本、DC 不載該目錄。
- 共享 `/apps` 只變更一次。以一般帳號、新的 `env -i` Bash 走正式 `source /apps/eda/synopsys/primetime.sh 2026.03`，核對相符 DB、mapped netlist/SDF/VCD、真正的 link 與 timing/power 完成 marker，再查 Error。
- PT 的 Tcl error 可能仍 exit 0；漏傳 smoke harness `PT_CHECK_*` 不能算通過。
- 四台原生 VCD、Mazu 原生 FSDB／Rocky 容器的驗證分開；未驗 GUI、分散式或大型 signoff。
- VCS＋Verdi 2026.03 走 `-debug_access+all`、`VERDI_HOME` 自動 PLI；舊 `-P novas.tab pli.a` 已拒絕。FSDB 用絕對路徑 `read_fsdb`，time_based 讀 header 不等同讀完整 events。再跑 `update_power` 和 `report_power`，核對是否落回 regular power analysis，保留 PTE-066/PTE-003 警告。

## 回復

- 用 `<pt-root>/.dvlab-backups/20261112-pt-libsasl/` 中 `ROLLBACK.md`、manifest 和原檔。
- 先查沒有 job 使用 compat lib 且核對 live env SHA；只有完全符合當時修補版才整檔原子回復。
- 若另有修改，只撤該分支的 `libs=lib/compat-rocky8`，再移走 compat 目錄並用新 Bash 驗。
- 恢復原生缺 libsasl 時用已驗的 Rocky 容器。

相關：[[eda-install-inventory]]
