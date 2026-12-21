---
title: Issue25 完成後退役：自動啟動鏈與舊索引移除前核對
scope: projects/issue25-memory-promotion
status: active
updated: 2026-12-22
---

# Issue25 退役：systemd 入口與舊產物

## systemd 舊入口

- 工作完成或換流程時，盤點 user service、target、path、timer、enabled 入口和反向相依。留報告及 checkpoint，停用退役入口。
- 舊 PID 結束或 `ConditionPathExists` 跳過單一 unit，仍可能拉起前置工作。讀 `Wants`／`Requires`／`After` 與 pending jobs。
- guard 要能比耗時計算早跑：以 `Before=default.target` 設定，現行 workers 帶 `Requires`／`After`。
- Worker 要符合 guard 的選取範圍（舊 `issue25-v5-g*.service`）。在同一 user manager 核對 effective properties、PID 和 guard log 的 Active Worker。System 範圍 not-found 不表示 user unit 已停。
- 保留 `AllowedCPUs` 和 80% 正常 CPU 配額，動態熱保護及緊急凍結優先。
- 執行 `daemon-reload` 後，查 effective properties 與實際 worker。
- 重開機後先讀前後 boot ID、pending jobs、enabled units、熱保護及現存 PID，再驗證保存的輸出。
- 取消相依 job 可能一併移除其它 ID，重新列出實際狀態再操作。
- stale 進度檔不能證明服務活著。
- 啟動鏈錯序及 worker 選取錯誤各有不同證據。重開機根因未確認。

systemd 官方 unit 語意參考：[systemd.unit.xml](https://github.com/systemd/systemd/blob/main/man/systemd.unit.xml)

## 移除退役索引前核對

- 舊 shard、assembled DB 或 QMD tree 占用大空間時，將原始來源、唯一模型答案、來源綁定和最終帳冊列為保留。按實際用途與相依性辨認可重建的衍生品。
- 核對絕對位置、歸屬與 symlink。查 worker 的 fd／maps／cwd／root／exe、子掛載、systemd unit 和設定引用。相同檔名或大小只作搜尋線索。
- 舊索引可能仍是 rollback。先確認替代檢索已驗證並核對核准範圍，再按唯一路徑移除退役項，讀回確認路徑消失。
- 保留小型 hash manifest、設定及核驗報告；原始來源和正式索引要保全。
