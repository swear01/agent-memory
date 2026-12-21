---
title: Gradle build contract 常見陷阱
scope: tools/gradle
status: active
updated: 2026-12-22
tags:
  - gradle
  - build-contract
  - descriptor
  - classpath
---

# Gradle build contract 常見陷阱

## CI 與本機的隱含建置模式不同，產物 SHA 對不上

症狀：exact ancestry gate 拒絕，因為 CI 與本機 audit 的產物 SHA 不同。

歷史紀錄指出，ModDevGradle 的 CI 模式啟用了 disableRecompilation，本機 audit 卻使用重編譯產物。

做法：把影響產物的模式明確固定，並在同一模式下產生 audit 與 contract。保留舊產物作為差異證據，不能直接放寬雜湊 gate。來源只有固定旗標、重產與驗證的計畫，沒有完整通過結果，也不把這個歷史預設外推到所有版本。

## Descriptor 生成前要拒絕跨欄位重複 dependency

症狀：Gradle 拒絕生成的 descriptor，因為有重複 dependency。

歷史 review 指出，target.dependency 可再次出現在 runtime_dependencies，generator 又把 target 前置加入，產出重複的 descriptor。原本的 CLI/schema 檢查攔不住這個問題。

做法：在整份 contract 的欄位關係上驗證唯一性，並把通過 schema 的輸入交給真正的 consumer 驗證。單一欄位各自合法，不代表組合後合法。

這與解析後 classpath 的 pristine 污染是不同缺陷。來源只保留審查所述的機制，沒有宣稱修正或 regression test 已完成。

## Transform 隔離要檢查解析後的 runtime classpath

症狀：審查者回報，pristine 與 transformed jar 可同時出現在 runtime classpath。

原因：harness 只看直接 runtimeOnly，漏掉 implementation、其他繼承的 configuration 與 transitive dependency。

做法：檢查 finalized dependency graph 與實際解析產物，確認預期的 transformed jar 數量，並確認 pristine 副本被排除。只 grep build.gradle 或測 helper map 不足以驗證 Gradle runtime wiring。來源是審查報告與測試建議，沒有修後的執行證據。版本綁定與是否需要 transform，仍以專案契約為準。

## 集合取值要符合實際 Gradle DSL 與型別

症狀：SHA task 執行到 build.gradle 時失敗，錯誤為 LinkedHashSet.single() 不存在。

做法：先用 `artifacts.size()` 確認恰為 1，再以 `iterator().next()` 取得 artifact 並讀取內容。不要把其他語言的集合擴充方法搬進目前的 DSL。

回報中說 configuration cache 已能重用。這是集合 API 錯誤，不能因此把快取機制判為失敗。來源沒有修正後 task 通過的證據，也不把 single() 不存在的結論擴張到所有語言或 DSL。
