---
title: CVSD 期末專題（SCE）獨立 repo
scope: projects/ntu-cvsd-adfp
status: verified
updated: 2026-12-22
---

- **舊腳本仍找 CVSD2026 的 `final/`。** 期末 SCE 在獨立 private repo `swear01/cvsd-final-sce` 的 `main`；新 checkout 的專題直接在根目錄。同步 gups／cthulhu、consult 或重跑前更新舊路徑，勿在 `cvsd-final.migrated-backup` 上工作。遷移改了 Git SHA，對照兩邊 source 而不是假設 SHA 可重用。
- **協作者需要 SCE。** 只分享期末專用 repo，避免把含個人 HW/lab 的 CVSD2026 一併分享。
- **公開 testbench 全過，獨立稽核仍抓到握手錯誤。** 改 reset 或輸入交握後，另跑「放開 reset 立刻送資料、ready 低時保持 valid」的測試（reset 2／3／5 拍 × valid 延後 0／1／2 拍或提早拉高），RTL、gate、post 三層都要過。公開 testbench 放開 reset 後會多等兩拍，測不到這類錯誤。腳本：分支 `v5-handshake` 的 `flow/v5/early_nl.sh`。
- **已收斂的佈局遇到小幅 RTL 修改，別先重抽 placement。** DC 對任何小改都會產生 retiming 不同的網表；v5 約 20 次重新擺放，在 1.600 ns 都有 180 條以上違例路徑。改在最終 Innovus DB 用 ECO 指令加入同一個邏輯差異，不碰時脈，一輪約 10 分鐘就收回原面積與週期（`flow/v5/eco9_v5.tcl`）。代價是 `03_GATE` 的網表和佈局不再逐暫存器等價，報告必須寫明，也要先確認助教裁定（#999360、#989675）。
- **功能性 ECO 的等價檢查要換參考網表。** 以「舊合成網表 + 完全相同的邏輯修改」對佈局做 Formality，必須 0 fail。RTL 對 retimed 網表本來就會 fail，改比對修改前後的 failing 清單，兩者必須完全相同。這個檢查抓過真錯：在共用根節點加閘，會連帶擋住 RTL 沒有要改的另一條路徑。
- **從交件包重跑 RTL 模擬時報 `$fsdbDumpfile` 未定義。** 該主機沒有 Verdi PLI。只在本機副本註解 `+define+FSDB` 和 `+fsdbon`，不要改包內檔案。沒印出 PASS 不等於通過。
