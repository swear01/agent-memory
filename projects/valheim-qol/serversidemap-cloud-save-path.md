---
title: ServerSideMap 1.3.14 Steam Cloud world save path failure
scope: projects/valheim-qol
status: verified-with-limits
updated: 2026-12-22
---

# 雲端世界的共用地圖附檔寫入失敗

症狀：SWOP／Valheim 1.0.17／ServerSideMap 1.3.14，Steam Cloud 世界。遊戲主體顯示 `World save (5/5) done` 後，`ServerSideMap.SaveWorld+ZnetPatchSaveWorldThread.Postfix` 拋出 DirectoryNotFoundException，試圖寫入 `E:\worlds\CLITest1010.mod.serversidemap.explored`。

原因：雲端的 GetDBPath 回傳 `/worlds/CLITest1010`，模組把它當成本機檔案路徑使用，附檔目錄不存在。主體存檔完成，不代表共用地圖附檔成功。

已驗證的處理：登出 → Manage saves → Worlds → 只選該世界 → Move to local → 重新載入再存檔。之後 `%USERPROFILE%\AppData\LocalLow\IronGate\Valheim\worlds_local\CLITest1010.mod.serversidemap.explored` 會被寫入並更新，新日誌沒有新例外。未修改模組 DLL。

限制：這只證明此版本與環境的雲端路徑問題，以及本機存檔處理有效。沒有第二玩家，不能判定先前隊友地圖同步問題是同一原因，也未證明多人同步成功。下次先核對服主存檔位置與相同例外，再決定是否搬移正式世界；搬移前要保留備份。
