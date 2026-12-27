---
title: CPAchecker 單獨跑 JUnit 與 A/B 對照時，確認跑的是自己那份程式
scope: tools/cpachecker
status: active
updated: 2026-12-28
tags: [cpachecker, junit, ant, nfs, classpath, benchmark]
---

## A/B 兩邊竟跑同一套程式

用絕對路徑呼叫各自的 `scripts/cpa.sh` 還不夠，環境變數會蓋過它。

- 每一邊明確設 `PATH_TO_CPACHECKER=<該 worktree>`、`JAVA`、`JAVA_HOME`、`PATH`。
- 先清掉繼承來的 `CLASSPATH`、`JAVA_VM_ARGUMENTS`、`JAVA_GC`、`JAVA_ASSERTIONS`，以及自己專案的前綴變數（Bash 用 `"${!PREFIX_@}"` 列出再逐一 `unset`，不要用檔名 glob）。
- 能啟動不代表這次有編譯。缺 Ant 時會沿用舊 classes。
- 預處理過的 `.i` 不能換成同名 `.c`。
- `.spc` 可能從 jar 的位置解析相對路徑。用診斷 jar 時在旁邊保留 `config`（可用 symlink），只切換工作目錄不夠。
- 批次進行中在同一份目錄 `ant jar`，曾讓同一批混了兩個版本，整批作廢；批次用自己的 worktree 或 jar 副本。
- 對照組用同一份設定檔重跑，只關掉要測的功能。拿舊版本、不同設定的歷史結果當 baseline，會大幅高估「變好」的題數。

## 單獨跑 JUnit

- 測試找不到相對設定：保留自己的 class／resource 目錄與它們的相對位置，並給 `-Djava.library.path=<worktree>/lib/native/x86_64-linux`。
- `ClassPath.from` 掃 NFS 上的 classes 極慢時，把同一批 classes 包成私用 JAR，classpath 依序放 `<resource 目錄>:<classes.jar>:<依賴>`。只放 JAR 會讓 `WitnessExporter` 的測試失敗。
- 把所有類別放進同一個 JVM 才出現的隨機失敗：Ant 的 `batchtest fork=true` 是每個類別一個新 JVM。自己重跑也要保留這點，以及 assertions、heap、完整類別清單。
- JUnit 的 runCount 包含 assumption 不成立的測試。

## 時間上限

等 LLM 的 HTTP 回應不耗 CPU，用滿 300 秒 CPU 可能要 330 秒以上的 wall。

- log 寫 `The CPU-time limit of 300s has elapsed` 是自己停的；寫 `JVM is shutting down` 多半是外層 `timeout` 砍的。
