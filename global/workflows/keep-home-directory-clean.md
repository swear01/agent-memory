---
title: 家目錄、Documents 與雲端資料夾的工作檔邊界
scope: global/workflows
status: active
updated: 2026-12-16
tags: [home-directory, documents, cloud-drive, cwd, scratch, cleanup, eda]
---

- Session 從家目錄啟動時，先確認 cwd，再把 review、渲染草稿、測試 log 放到任務的 scratch 或 `/var/tmp`。Task worktree 用既有 `<remote-home>/.agent-worktrees/`。Documents 頂層和課程雲端資料夾是使用者整理好的空間；交付物先找既有子資料夾，沒有適合位置才確認。
- 一次性 preview 用任務範圍內的程序，完成後查 PID 和 port 已停止。若接手已登錄的舊服務，先確認服務與本次任務相符，再從原 supervisor 停止。別留下 preview plist 或明文憑證備份。
- 清理前查 PATH、dotfiles、agent-memory 與 repo 歸屬，搬 repo 前看 dirty 和遠端分支。備份或同名不等於內容相同，用 `cmp` 驗證；獨有檔歸位，已確認可清理的檔案移到垃圾桶。永久清空由使用者決定。
- 2026-12 mazu 的 `~` 又累積約 70 個頂層雜物，來源有三種：dc_shell、innovus、pt_shell 以 `~` 為 cwd 時自動寫的 `command.log`、`filenames.log`、`default.svf`、`innovus.*`、`*.logv`、`Report/`；每次實驗開一個頂層資料夾（`cvsd_pat7_*`、`cvsd_r25xx_*`、`aig-round*`）；以及參數展開錯誤留下的空資料夾（`1.78`、`zeus_20p25`、`SCE_lwt.v`）。EDA 工具先 cd 到任務目錄再跑；實驗放專案目錄或 `/var/tmp/<task>/`。全域規則見 transfer_MAC `stow/agents/.agents/AGENTS.md`。清理後的位置：CVSD 實驗在 `~/cvsd_final/scratch-2026-11/`，不活躍的 AIG/CULS 實驗在 `~/Documents/archive/aig-archive/`。
- 本機出現名為 `host:` 的資料夾（例如 `cthulhu:`），表示本來要送到遠端的副本落在本機，可能是唯一一份。這次裡面是 CVSD final 的 submission tarball，遠端已經沒有了，所以要先比對 hash 再歸位，不能直接丟掉。
- mazu 的 `~` 在 NFS 上，`gio trash` 只是搬到 `~/.local/share/Trash`，不會釋放空間；對整個 `~` 跑 `du`/`find` 會跑好幾分鐘，請一次只看一個資料夾。

[原始清理與課程檔案案例](https://github.com/swear01/agent-memory/blob/9b2d556e370f3a71736d5dc0a63f3b1e1c8c3a0e/global/workflows/keep-home-directory-clean.md)
