---
title: Netgear R9000 管理面故障、Wi-Fi 瓶頸與韌體更新
scope: tools/network
status: active
updated: 2026-12-27
---

- **R9000 不回 ARP／管理頁，但下接主機仍通。** 真正斷電重開 R9000 才恢復過。不要 factory reset，會改 DHCP。多台設備留有同名 SSID 時，不用的 radio 須維持關閉。復發先保存當前 ARP、logs、診斷包及設定；重開後的 `panic_log.txt` 全 0xFF 代表無有效 panic，有限循環日誌和未啟用的 syslog 不能證明過去沒事。
- **有線正常，手機或 Wi-Fi 卻慢。** 不要信管理頁的速率：曾見實際只關聯 802.11n/40 MHz，管理頁卻顯示 1733 Mbps。從用戶端讀實際協定與 channel width。
- **R9000 韌體 CGI 回錯或永遠等不到 finish.txt。** 有線端只留單一 admin 操作；`multi_login.html` 先依既有管理流程接手。multipart 順序先 `mtenFWUpload` 映像再 `upfile`，預檢看 `UPG_version.htm` 與 `new_version`，不是 finish.txt。確認同型號官方映像與備份後，授權 flash 才送 `upload_firmware`／`upgrade_yes_no=1`；變更後讀回 radio 狀態及有線正常。韌體更新不等於修了 channel width。
