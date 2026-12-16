---
title: Mazu 共用 home 的工具輸出位置
scope: machines/mazu
status: active
created: 2026-09-25
updated: 2026-12-16
---


HAPI runner 的 `--workspace-root` 限制可選工作區。工具以 session 的 cwd／命令的 `workdir` 解析相對路徑。排查 home 頂層新產物時先看實際工作目錄。

NeuroAbs 的 Pyverilog `VerilogParser`（含 `src/check.py`）預設 `outputdir="."`，PLY 會留下 `parser.out` 和 `parsetab.py`。指定專案內輸出目錄，或從專案目錄執行。ABC 可在啟動目錄留下 `abc.history`。

清理前檢查文件對產物的引用、工作樹 ownership 和未提交修改。`git status` 成功只證明副本的 `.git` 指標有可用的 Git metadata。用 `git worktree list` 和實際 metadata 路徑辨認已登記工作樹，保護 `~/.agent-worktrees/`。同時查 `~/Documents/archive/research-archives/` 中同前綴的 bundles、tarballs 和校驗檔。保留研究文件仍引用的證據，確認保留理由與授權後才刪除對應副本或備份。

共用 home 的工具與歸檔位置（2026-12-16）：

- rclone 在 `~/.local/bin/rclone`，gcloud 在 `~/.local/opt/google-cloud-sdk/bin/gcloud`。舊 shell 若仍快取舊位置，重新登入或重新載入 PATH 後核對 `command -v`。
- `~/Documents/archive/repos/` 下的 encarsia、sv-benchmarks 和 dvlab-ntu.github.io 均保留原 Git 資料。sv-benchmarks 為淺複製且 HEAD 分離，還原時要保留整份目錄。
- 舊 RIC3 建置文件中的 fork 已搬至 `~/Documents/archive/repos/aic3-ric3-fork/`。保留 `agentic-hook` 上的本機 commit `eb1354b` 和三個子模組。快取在 `~/Documents/archive/aic3-ric3-fork-cargo-home/`，重用時把 `CARGO_HOME` 指到該處，避免在 home 頂層重建。
- AIG 舊測試資料在 `~/Documents/archive/aig-bench-real/`。照舊範例執行時，把 `--graph` 或 `--inputs` 的路徑改到新目錄的 `in/` 下。用 `provenance/normalized-inputs.tsv` 的 SHA-256 核對輸入。IWLS 腳本仍讀取 `~/aig-explore/` 與 `~/blindtt-solo/`，搬前先查引用。
- 舊 HW2 和 PA2 資料在 `~/Documents/archive/IEDA/` 和 `~/Documents/archive/LSV-PA-pa2/`，已歸檔的 CVSD 作業在 `~/Documents/archive/CVSD/`。
- 看活動時間須核對內部寫入和服務引用。NVIDIA 的 `.nv` 外層日期可早於 ComputeCache 寫入數月，Zeus 的 Discord bot 與 mazu 的 dgxvpn 也會依賴共用 home 的固定路徑。

[原始驗證紀錄](https://github.com/swear01/agent-memory/blob/f4e2dfbea776667f5b468d76c07353fb4e0977a4/machines/mazu/home-output-artifacts.md)
