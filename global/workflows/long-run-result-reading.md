---
title: "長時間 agent／RTL 實驗的結果判讀：退步最多的一題、TIMEOUT 與重複次數"
scope: global/workflows
status: active
updated: 2026-12-29
tags: [experiment, timeout, mutation-testing, testbench, seeds, regression]
---

# 長時間 agent／RTL 實驗的結果判讀

- **從很多題裡挑出退步最多的一題時，先換新種子重驗，再找原因。** 一次最差的題五個種子全部退步，也找得到合理解釋；換五個種子後方向相反。篩選和確認用不同種子，並加入設計時沒看過的題目。修正程式後用同一組種子補跑，不算獨立重驗。
- agent 產生 RTL 這類實驗，同一套設定的分數會大幅跳動。每版跑 3 到 5 次再比；只跑一次時，差一兩分不能當成版本差異。
- **TIMEOUT 不是「功能正確只是太慢」。** 放寬時限後可能才跑到真正的錯誤。
- **mutant 的 TIMEOUT 要看 log 是誰停的。** testbench 自己等不到訊號而報 `UVM_FATAL [TIMEOUT]` 是抓到 bug；模擬器被外部時限砍掉則不算。分開計數並寫明算法。
- AI 寫的 testbench 不能用通過率排名：分母是各自寫的測試點數，而且在正確 RTL 上失敗多半是誤判。改用同一組 mutant 比抓 bug 的能力，只計在正確 RTL 上通過的測試。
- 每組都抓到幾乎全部 mutant 時，這批 mutant 已經分不出高下。換更難、分散在不同模組的，不要拿差一兩個來排名。
- 想比「誰能發現規格問題」時，通過率和 mutant 都量不到。先列一份固定的規格漏洞清單，逐項記：主動問出來、只有測試失敗才露出、完全沒發現。清單和給分方式要在看各組結果前定好。

開跑前檢查見 [長時間實驗](long-run-preflight.md)。
