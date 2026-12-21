---
title: "Magic Storage 建置、測試與部署的陷阱"
scope: projects/magic-storage
status: active
updated: 2026-12-22
---

## 新增 GameTest 類別沒有 template，GameTest 啟動崩潰

Agent 記錄新增測試類因沒有 template 而使 GameTest 啟動崩潰，隨後移到既有 platform 測試類再跑。

- 新增測試時核對 framework template 綁定，優先重用符合情境的既有 template；修改後仍須實際重跑。
- 修正後的重跑結果未驗證。

## 部署失敗仍增加版本，或 backup 已搬走 jar 但 rollback 清單為空

- 將建置前 bump 和產物驗證包在同一部署交易。每次搬移或替換時同步保存可復原資訊，避免 backup helper 返回、rollback list 尚未寫入就遇 BaseException。
- 測 build fail、部分 replace、handoff 與下載前後的故障，檢查版本與完整 active tree 還原及重試不累加，並保留原始例外。回寫前核對並行修改，Python 補償未涵蓋 SIGKILL／斷電。

## 新版 build 綠但未到 READY，舊版卻能跑

- 固定同 instance 和模式比較版本，以正式 runner 啟動到 READY 驗收；focused tests、artifact hash、舊版 READY 都不能代替。
- 關閉 fullscreen 後仍失敗只排除當次顯示模式單因，不足以證實或否定 Mixin 介面可見性。
- 目前只有診斷、RED 或修正計畫，最終新版成功尚未觀察到。

## 改名部署遺留舊名稱 jar，兩份可同時載入

歷史唯讀 review 指出部署器只搜尋新名稱 jar，舊名稱 jar 仍留在 instance；新舊 mod ID 不同，不能依賴重複 ID 檢查阻止兩份同時載入。

- 改名部署要核對實際載入目錄中的新舊產物，測試兩者並存的情況，並依遷移契約處理舊產物。只檢查新檔名或編譯成功不足以驗收。
- 持久化 key 與 namespace 測試是另外的遷移問題；本筆不提供全面替換舊字串的規則。

## Fixture 不應任意重複觸發 BlockEntity 生命週期

保存的 read-only review 指出 rollback fixture 在 `Level#setBlockEntity` 後手動呼叫 `onLoad` 並再次 rebuild network，與既有延遲驗證模式不同，可能重複 repository／network 活動。

- 按實際遊戲生命週期安排 fixture，等排程 callback 後再斷言，避免測試手動補呼叫掩蓋或製造問題。
- 此為審查指出的風險，尚未重現為故障；同份報告的 Oritech eligibility／catalog reload Major 是另一個未解機制，不能由此 fixture 建議宣稱整體通過。

## 第一個 TDD slice 不能變成未經同意的產品限制

單輸入到單輸出的第一個測試切片曾被誤當公開 API 邊界；使用者要求支援 deterministic 行為並明確納入 fluid／chemical，排除 external-machine send-and-wait。

- 先保留需求允許的能力範圍，再按可驗證切片實作，不因起步測試小就縮小產品。
- 來源的廣義 transaction API 與 issue 都尚未完成；不能把較早的純 item 提案寫成使用者最後決定。

## Resource 測試要對齊實際部署的 Fusion schema

歷史只讀審查回報七項 unit tests 全綠，卻要求釘選 Fusion 舊版不支援的 blocks 與 false predicate；臨時來源及範例 checkout 已是新版。

- 以實際 resolved artifact 的 parser、生成 metadata 與 client resource reload 核對相容性，不讓測試鎖住錯誤新版假設。
- build dry-run、JSON 外形及下載 hash 各有不同責任；此來源沒有啟動 client，視覺、classpath 與 rollback 完整性不能一併稱通過。
