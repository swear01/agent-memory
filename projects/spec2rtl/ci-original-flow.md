---
title: Spec2RTL CI must preserve the original project flow
scope: projects/spec2rtl
status: active
updated: 2026-12-22
---

# CI 的流程邊界

使用者明確要求：CI 必須先完整執行原本 Spec2RTL 的 orchestrator、skills 與工具流程，之後才檢查生成 RTL 的正確性與 PPA。被評估的就是原本流程，CI 不得自行改造它。

- 保留原本的步驟順序、必要產物、驗證、除錯與失敗處理規則；原本流程允許的並行仍可使用。
- 外部正確性檢查與 PPA 是流程完成後的驗收。不得為縮短時間而提前插入中途檢查、把結果回饋成新的 agent 修復流程，或取代原本的 testbench、assertions 與 alignment。
- 不得藉 CI 優化擅自修改 skills、提前 alignment/assertions、刪減必要步驟或增加原本沒有的設計任務。若要改變原本流程，必須作為獨立提案，並取得使用者明確授權。
- 縮時應在保留原本流程的前提下評估資源、SDK 開銷、已授權的固定 baseline 快取與 benchmark 大小。不能只為達到時間目標而改變評估內容。
- 先前提出的「在 RTL/lint 後提前執行獨立 VCS 檢查」方案已被使用者否決，不得當作待執行計畫。
- CI-only 維護的使用者工作流為隔離驗證後整合 develop；skills 用獨立 PR。
- 使用者已停止該輪 CI 研究與排程，保留正常 GitHub CI、已部署版本、固定參照與失敗證據。重新啟動研究、模型實驗或重建排程需使用者新指示。

## 診斷提示

- 缺 lint summary 時，先查工具原始證據。SpyGlass 跑過但模型未交摘要，仍是交付缺口。
- 生成的定向測試與獨立 functional gate 要分開看。alignment pass 仍可能漏掉架構承諾沒有落實。
- PPA 的 AT 使用 mapped area × cycles × 通過 STA 的週期。比較時重點是同一固定參照及實際關鍵路徑。
