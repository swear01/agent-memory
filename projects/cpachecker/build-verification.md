---
title: CPAchecker build 與 native solver 驗證 gate（ECJ、JDK、MathSAT crash）
project: cpachecker
scope: projects/cpachecker
tags: [ant, ecj, verification, native-solvers, mathsat, jdk, codecvt]
status: active
created: 2026-08-26
updated: 2026-12-22
---

## 乾淨 checkout 在 ECJ 啟動前失敗

- 症狀：strict policy 把 ECJ warning 變成 error，`build-project-ecj` 在啟動前失敗。`.settings/org.eclipse.jdt.core.prefs` 是該 Ant target 的 tracked 輸入。
- 處理：恢復正確的 tracked prefs，再修診斷。完整 gate 是 `ant all-checks`。
- Forbidden APIs 要照跑：與未修改 baseline 比對已正規化的 API／class／source multiset，保留真實失敗狀態。舊工單的 finding 數不可搬用。

## bundled Z3 在 configuration-checks 發生 SIGSEGV（`codecvt<char16_t>`／`libstdc++.so.6`）

- 症狀：`configuration-checks` 在 bundled Z3 的 `codecvt<char16_t>`／`libstdc++.so.6` SIGSEGV。mazu 的 Temurin 21.0.10+7 可重現；換 Z3 或只換 libstdc++ 都沒解。
- 處理：改用 distro OpenJDK 21，設 `JAVA_HOME=/usr/lib/jvm/java-21-openjdk-amd64`，並把其 `bin` 放進 PATH。同一套 solver 在此設定下 configuration 與 unit 階段都能跑通。
- fork launcher 有 distro 預設，但仍尊重明確指定的 `JAVA`。
- 限制：Ubuntu packaged OpenJDK 21 是實測 workaround。JDK vendor／封裝與 patch level 的效果尚未拆開；未證實 Z3 是根因，也未確認 21.0.11 已修復。參考 [JDK-8379560](https://bugs.openjdk.org/browse/JDK-8379560)。
- `VGUIDE_SKIP_BROKEN_NATIVE_SOLVERS=1 ant unit-tests` 只可作已重現案例的 component evidence，不能當 gate 通過。

## MathSAT crash：`msat::hsh::Hashtable<Symbol const*>::find` 經 `msat_make_term`

- 症狀：frozen predicate replay 在 `Hashtable<Symbol const*>::find` 經 `msat_make_term` crash。舊 #174 使用 JavaSMT 6.0.0 加 native MathSAT 5.6.11。
- 可能原因（未確認）：MathSAT 5.6.12 引入 reentrant build；JavaSMT 會在 creator 仍存活時建立與銷毀共享 prover environment。舊的 stack/canary 症狀出現時，stack 幾乎沒用到。
- 判讀：修復是移除 Ivy 5.6.11 override，讓 JavaSMT 解析到 native 5.6.15（需要 glibc ≥ 2.38）。要讀實際載入的 library 版本與 `reentrant` banner，不能只看設定。
- A/B（凍結 #173 runtime，replay 100 次以上）兩臂 verdict 相同，native crash 皆為 0。簡單的 shared-env stress 兩版都通過；舊的間歇失敗在 mazu 上未重現。原始 backtrace 與 upstream reentrant 邊界要分開記錄。

## Newer main 的 replay 失敗或 test JVM 死在 codecvt

- 症狀：`LLM response replay failed without live fallback`，或 test JVM 死在 codecvt。
- 處理：要重播該歷史結果時，用 frozen `6091a95`；後續 commit 改了 prompt bytes。
- Temurin 21.0.10 的 codecvt crash 影響同一組 class，不論 native MathSAT 選哪個選項，也影響 Z3。本地 gate 使用 Ubuntu packaged OpenJDK 21。

## 另一個 SIGSEGV 不能直接沿用 Temurin/JDK 結論

- 症狀：`std::__codecvt_utf8_base<char32_t>::do_unshift` 出現在既有 forked tests 的 libmathsat5j.so；另有 JIT `LinearScan::compute_global_live_sets` 需另外查。
- 例：stock `copysome2-1` 在 Ubuntu OpenJDK 21.0.12+8／MathSAT 5.6.15 以 `msat::HashMultiSet<...>::begin()` crash，零 provider calls。單題重跑為 UNKNOWN/timeout，沒有重現，不能回填原 freeze，也不能歸因於並行度。
- Launcher 或 hash 通過不代表 task gate 通過；保留原 crash 與分母。

## 隔離的 JUnit 與等價驗證

- witness 找不到相對設定，或跑極慢；NFS watcher 卡在 `FileOutputStream.open0`：保留 owner 專屬 class/resource 與 sibling layout，明確給 `-Djava.library.path=<own-worktree>/lib/native/x86_64-linux`。等價做法是用 JUnitCore 跑；`ClassPath.from` 掃 NFS classes 時，可封成私用同 bytes JAR，依序放 `<resource-directory>:<private-classes.jar>:<dependencies>`，優先保留 file URL 和相對 include。JAR-only 曾使 WitnessExporter 失敗；先做 PackageSanity、WitnessExporter 及新增測試。
- JUnitCore 合併 classes 才出現隨機 fixture failures：Ant `batchtest fork=true` 是每類別 fresh JVM。等價重跑也要保留 assertions、heap、完整 class inventory 和 skips。JUnit runCount 包含 assumptions。保留中斷的原 Ant 輸出；等價子階段的 PASS 與 canonical gate 結果分開報。
- 已有 binary 能啟動，不代表這一輪 Java 已編譯：缺 Ant 時沿用舊 classes 只能作基準 smoke，不能驗證新 patch。核對實際建置工具、載入的 class artifact 與工作樹 byte identity；耗時也不能辨別新舊。
- 兩個絕對 `scripts/cpa.sh` 路徑竟跑同一套程式：每個 arm 明確設 `PATH_TO_CPACHECKER=<arm-worktree>`、JAVA/JAVA_HOME/PATH；先清掉 inherited CLASSPATH、JAVA_VM_ARGUMENTS、JAVA_GC、JAVA_ASSERTIONS 和無關 VGUIDE 設定。Bash 用 `"${!VGUIDE_@}"` 列變數名逐一 unset，別用 filename glob。用 stub 和實際 wrapper argv/env/CWD 驗證身份及失敗傳播。
- 600 CPU／900 wall 誤變成 610 wall，或外層提早回收 inner capture：`VGUIDE_TIMEOUT_GRACE=300` 是 CPU 上另加的 wall allowance；outer capture 的 `--termination-grace 15` 用來包住內層預設 10 秒收尾。以實際每台 launcher 做 model-free 檢查，包含 nonzero stage 確實阻止後續階段。

## 乾淨 run 裡出現舊 crash 檔

- 症狀：一個應該乾淨的 run 裡有舊的 `hs_err` 報告。copied runtimes 可能帶著舊檔。
- 處理：逐 run 核對自己的 PID 與 timestamp。修好這個依賴不會重開已停止的 #173 slots。
- 需復原 2026-09-02 已移除的 dirty worktree。先核對原 stash 內容，再在適合的乾淨 checkout 復原；舊清理批次的 7 個 stash SHA、原保留目錄和搬移收據見下方歷史連結（本文件中已無該連結）。
