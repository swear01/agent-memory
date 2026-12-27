---
title: "NeoForge 模組的相依下載（CurseMaven 429、EMI jar 截斷）、可選模組與執行環境陷阱"
scope: domains/minecraft-modding
status: active
updated: 2026-12-28
tags: [neoforge, gradle, cursemaven, rundata, patchouli, fusion]
---

- **CI 在編譯前失敗，CurseMaven 回 HTTP 429**，本機卻是 200，重跑多次都一樣。推測是 GitHub Actions 共用 IP 被限流。把 repository 從 `www.cursemaven.com` 換成 `https://curse.cleanroommc.com`，下載到的 jar SHA-256 相同，CI 通過。
- **`runData` 說缺少一個 client-only 相依模組。** datagen 以 client distribution 執行，所以 `side="CLIENT"` 的相依也會被要求。只加進 data run 的額外 runtime classpath 會被當成一般 library。改成 client／data 專用的獨立 runtime，讓 server 和 GameTest 不含它；log 建立了該模組的 mod container 才算成功。
- **照最新 wiki 寫 Fusion 連接材質，測試全綠，實際版本卻不支援。** `blocks` 清單和 `false` predicate 是 1.3 的語法；1.2.12 要用多個單一 `block` predicate 組成 OR。以釘選版本的 parser 核對。
- **Patchouli 書能開，分類卻顯示 `No Entries`**，log 是 `BookContentResourceListenerLoader preloaded 0 jsons`。1.20 以後 `book.json` 留在 `data/<mod>/patchouli_books/<book>/`，`en_us/categories` 和 `entries` 要放 `assets/<mod>/patchouli_books/<book>/`。

## EMI jar 被截斷：`Premature end of chunk coded message body: closing chunk expected`

CI 在需要完整 EMI jar 的步驟（例如 `runData`）失敗，看起來像 datagen 失敗，其實是下載。先用 curl 抓完整檔，也在中途斷掉就不是 Gradle 的問題。

**原因。** TerraformersMC Maven 在 Cloudflare 回源時會截斷大檔（2026-07 實測）：`CF-Cache-Status: MISS` 時約 1.1 MB 的 jar 只收到約 60 KB，強制 HTTP/1.1 或換版本都一樣；變成 `HIT` 後就穩定，所以本機測得過不代表 CI 會過。小的 `:api` jar 可以下載，但該站也對版本查詢回過 `502`。

- 改用 `maven.modrinth:emi:<version id>`，同版完整 jar 逐 byte 相同。version ID 不會變，用 Modrinth Versions API 查。
- 代價：Modrinth 沒有 `:api` classifier（404），`compileOnly` 只能用完整 jar，要自己避免引用 EMI 內部類別；也沒有 transitive dependencies，前置模組要逐一列出。
- Gradle 的 `rename { }` 閉包延後執行，裡面的變數名可能被當成檔案細節的屬性查找而失敗。先存成區域變數再捕捉，並真的跑一次下載。
- 沒有其他來源時，可用 byte range 分段抓，合併後驗大小、ZIP 結構和 hash，再放進本機 Gradle cache。

CI cache 把壞結果留住時，刪掉那份 cache 再重跑。
