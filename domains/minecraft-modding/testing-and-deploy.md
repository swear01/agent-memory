---
title: "Minecraft 模組（NeoForge）的 GameTest、datagen 與部署陷阱"
scope: domains/minecraft-modding
status: active
updated: 2026-12-28
tags: [minecraft, neoforge, gametest, rundata, moddevgradle, deploy]
---

標「未驗證」的來自程式審查，沒有重現。相容第三方模組見 [相容層測試](compat-layer-gametest.md)，效能量測見 [效能量測](recipe-index-performance.md)。

## GameTest

- **`Couldn't load structure <modid>:<class>.<name>`／`Missing test structure`。** 結構檔要是 gzip 壓縮的二進位 `.nbt`，放 `data/<modid>/structure/<classname>.<template>.nbt`（`structure` 單數）；文字 `.snbt` 載不進來。也可把測試放進已有合適 template 的類別。
- **`session.lock`，兩個 GameTest server 互撞。** 同一個 checkout 共用 `run/world`，要依序跑；撞到的結果作廢重跑。
- **改了測試方法名稱，無關的舊測試開始失敗。** NeoForge 依名稱排列測試位置，超出 template 範圍的測試會碰到鄰居放的方塊。查 template 尺寸與實際用到的範圍。
- **自製的 SelfTest 失敗，Gradle 仍回傳成功。** GameTest server 的結束碼不含它。讓 task 解析本輪的 log，有失敗或總數不符就 fail。
- `Level#setBlockEntity` 後不要再手動呼叫 `onLoad`，可能重複觸發生命週期；等排程的 callback 執行後再斷言。（未驗證）
- **`/item replace entity ... inventory.N` 失敗。** N 只有 0 到 26，另外 9 格是 `hotbar.0` 到 `hotbar.8`。

## datagen、CI 與部署

- `runData` 會覆寫 `run/logs/latest.log`，每一關的輸出各自存檔。資源 drift 檢查比較 `runData` 前後的差異，否則會列出自己還沒 commit 的檔案。
- **本機全綠、乾淨 CI 才在收集平台 jar 時失敗。** 平台 jar 由 ModDev 的 `createMinecraftArtifacts` 產生，不在 `additionalRuntimeClasspath`，本機有舊檔蓋掉缺口。收集 jar 的 task 要讀該 task 的輸出。
- **模組改名後，新舊 jar 同時載入。** mod ID 不同，重複 ID 檢查擋不住。部署腳本要連舊檔名一起找。

## Codegen

- 掃描器認得的 class，產生的 Java 卻無法引用：沿 `InnerClasses` 的完整 owner chain 換成 source 名稱。合法的 top-level 名稱可以含 `$`，不能直接切。chain 中有 anonymous、local 或 synthetic 就排除。改了分類規則也要讓掃描 cache 失效。

私人細節：用 `qmd.sh --private` 搜尋「GameTest」。
