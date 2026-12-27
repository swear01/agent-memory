---
title: DriveFS 同步資料夾的 on-demand 讀取死鎖與覆蓋後同步驗證
scope: tools/docx
status: active
updated: 2026-12-28
tags:
  - drivefs
  - google-drive
  - resource-deadlock
  - on-demand-files
---

## 讀取失敗：`Resource deadlock avoided`

Drive for desktop 尚未下載的檔案，用 `open().read()`、`cat`、`cp`、`ditto`、`dd` 讀取時可能回 `OSError: [Errno 11] Resource deadlock avoided`，即使 `stat` 顯示完整大小。這是檔案沒下載，不是壞掉，也跟網路無關。

原因：背景服務啟動的程序預設不能觸發雲端檔下載。所以同一台機器上，有的程式讀得到、有的讀不到。

1. **在讀取的 Python 程序最前面開啟下載**，只影響該程序：

   ```python
   import ctypes; ctypes.CDLL(None).setiopolicy_np(3, 0, 2)  # 允許下載 dataless 檔案
   ```

   再用同一個程序的 `shutil.copyfile` 把整個檔案複製到本機。這樣讀完過數十個大檔，最大約 900 MB。
2. 備案：`open -a Preview <檔案>` 觸發下載，約 20–30 秒後就能正常讀。
3. 不要靠重啟 Google Drive：file provider 要重新註冊，之後大檔可能更卡。

後續操作都對本地副本做。**不要直接在同步資料夾裡隨機讀大型 zip**：部分下載曾回傳一段全是 0 的資料，看起來像壓縮檔損壞；整包複製後 `testzip` 通過。

## 覆蓋或新增後的同步

- `fileproviderctl evaluate "<檔案>"` 顯示 `isUploaded = 1`、`isUploading = 0`，代表已上傳。
- 覆蓋後 item-id extended attribute 可能短暫消失。先比對來源與目的檔 SHA-256，再輪詢 `/usr/bin/xattr -p com.google.drivefs.item-id#S <file>` 是否恢復（部分 bundled Python 沒有 `os.getxattr`）。不要輸出實際 ID。
- attribute 存在不等於遠端新內容已讀回；遠端確認仍需另做。

## 移除

macOS 的 `trash` 對同步資料夾裡的檔案可能因權限失敗，連接器也可能沒有刪除權限。用搬移檔案的方式移進 Drive 垃圾桶成功，雲端也會同步。
