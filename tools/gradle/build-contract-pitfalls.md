---
title: Gradle build contract：CI 與本機產物 SHA 不同、duplicate dependency、pristine 與 transformed jar 並存、LinkedHashSet.single()
scope: tools/gradle
status: active
updated: 2026-12-28
tags: [gradle, build-contract, descriptor, classpath, moddevgradle]
---

這些來自審查報告與歷史紀錄，修正後的執行結果沒有留下。

- **exact ancestry gate 拒絕，CI 與本機 audit 的產物 SHA 不同。** ModDevGradle 的 CI 模式啟用了 disableRecompilation，本機卻用重編譯產物。把影響產物的模式明確固定，在同一模式下產生 audit 與 contract；不要放寬雜湊 gate。
- **Gradle 因重複 dependency 拒絕生成的 descriptor。** `target.dependency` 又出現在 `runtime_dependencies`，generator 再把 target 前置加入。單一欄位各自合法，schema 檢查攔不住；要驗整份 contract 的跨欄位唯一性，並交給真正的 consumer 驗證。
- **pristine 與 transformed jar 同時在 runtime classpath。** harness 只看直接 `runtimeOnly`，漏掉 `implementation`、繼承的 configuration 與 transitive dependency。檢查解析後的 dependency graph 與實際產物，不要只 grep build.gradle。
- **SHA task 失敗：`LinkedHashSet.single()` 不存在。** 先確認 `artifacts.size()` 為 1，再用 `iterator().next()`。這和 configuration cache 無關。
