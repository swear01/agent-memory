---
title: "建置找不到 Java 時先查已安裝 JDK"
scope: tools/java
status: active
updated: 2026-12-22
---

# 建置找不到 Java 時先查已安裝 JDK

症狀：建置找不到 Java。本機可能已有 Homebrew keg-only JDK，只是沒有進入 shell 的 `JAVA_HOME`／`PATH`。先不要另裝 Java。使用者要求直接完成設定。

- 先核對已安裝的工具鏈、專案要求與實際 shell 環境，再決定安裝或更換。
- keg-only 不等於未安裝。
- JRE 不等於可用於建置的 JDK。

## 刪除重複 JDK 前

「不是目前預設的 Java」不足以證明某套 JDK 可以刪除。

- 查套件、實際 `java`／`javac` 路徑、`JAVA_HOME`、腳本與符號連結。
- NFS home 還要查共用該目錄的其他主機（mazu、athena），避免只看本機就刪掉共用工具鏈。
- 查程序的 executable、cwd、memory maps 與 Java 環境。部分 systemd、PAM、SSH 程序的 environment 無法讀取，所以這不是完整稽核。
- 系統已安裝的版本、shell 預設與 alternatives 預設要分開查。例：mazu 的互動 `java`／`javac` 指向 `<remote-home>/.local/jdk-21`（Temurin 21.0.10），`/usr/bin/java` 則指向系統 OpenJDK 25.0.4。
- 系統 OpenJDK 21 位於 `/usr/lib/jvm/java-21-openjdk-amd64`，用 `java -version` 與 `javac -version` 確認可用。
- 若腳本或設定寫死 `<remote-home>/jdk21` 這類舊安裝路徑，刪除前要改掉引用。

## 舊腳本寫死 JDK 路徑

- CPAchecker 的 `scripts/vguided-cegar/launch_isolated_run.sh` build fallback 曾寫死 `$HOME/jdk21`。刪 JDK 前要 grep 腳本與 checkout（含 `docs/notes.md`）找寫死路徑。
- 改成系統路徑時要保留顯式 `JAVA_HOME` override。
- 改完後分別在 `JAVA_HOME` 未設定、空值、指定另一套 JDK 三種情況執行腳本的實際 build command，確認 Ant 編譯與 Java 21 測試程式都能完成。
- 另跑 `bash -n` 與 `git diff --check`。這不代表全套測試或正式實驗已通過。
- 修正在本機分支 `chore/local-jdk21-cleanup-20260920`（commit `f75119cfe0`），未推送。遠端主線早在 `8ce4edd683` 已刪除該腳本，因此沒有為此重加腳本或建立 PR。回放舊 commit 前要確認 JDK 路徑，不能假設歷史 commit 已包含本機修正。
