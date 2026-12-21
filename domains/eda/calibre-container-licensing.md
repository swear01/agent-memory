---
title: Calibre v2lvs 容器 PID 1 授權失敗診斷
scope: domains/eda
status: converter-verified-signoff-pending
updated: 2026-12-22
---

Mazu 的 Calibre 2026.3_27.19 在既有 Rocky 8 image 中實測：授權 server 與 vendor daemons 正常，`calibrelvs` 有有效且可 checkout 的項目，實際 v2lvs 成功 log 顯示 `calibrelvs license acquired.`。不要猜 feature 名稱 `calibre_v2lvs`；查無該名稱不代表沒有 converter 授權。

症狀是 v2lvs 授權失敗、exit 134。研究 wrapper 的內層 `bash -lc 'source ...; exec v2lvs "$@"'` 使 v2lvs 成為容器 PID 1。若其餘條件（image、主機、UID/GID、network、授權 pointer、input、mounts）相同，只改成 `bash -lc 'source ...; v2lvs "$@"'`，即由 exit 134 改為 exit 0，實際工具 PID 為 44。這是此版本與環境的實測，不能外推為所有 EDA 工具的通則；更底層的 vendor bug 尚未定位。

- 先比對既有 `/apps/eda/docker-shell`：它保留 caller 身分，並讓 shell 作為 PID 1。外層 `exec docker run` 可保留，要避免的是內層把 v2lvs 直接變成 PID 1。
- 只補容器使用者資料或改 HOME 沒有修好。原 wrapper 的使用者名稱警告在移除內層 exec 後仍存在，但 checkout 已成功，因此該警告不是此失敗的根因。
- 單獨補 `MGLS_LICENSE_FILE` 不是必要修正：既有 pointer 下不補該變數也能成功。
- 修正只套用於 SRAM compiler 隔離研究 wrapper，不變更共用 `/apps`、授權環境、TSRI IP 登錄或服務。

TSRI 官方 EDA 須知要求登錄實驗室實體 IP 與學術網域。TSRI IP 登錄不是此 v2lvs 失敗的原因。Mazu 的公開 DNS 與 HTTPS 對外 IP 相同，且已在啟用的 IP 表內，不需靠修改 IP 登錄解決。IP 匯入頁會全量覆蓋既有資料，不能當成增量更新。同次下載清單的 `2026.3_27.19` 與共用 `/apps/eda/siemens/calibre/2026.3_27.19` 一致，不需重新下載安裝包。

OpenFinRAM 512×8 生成 exit 0，輸出 SPICE/GDS/LEF/estimated Liberty；35 個 GDS/LEF pins 的同層金屬 audit 通過、0 fallback rectangles。完整 LVS 因 native 環境缺 tcsh 被跳過。此輸出不是已通過 signoff 的 macro，DRC/LVS/PEX/characterization 與專案整合仍待驗證。
