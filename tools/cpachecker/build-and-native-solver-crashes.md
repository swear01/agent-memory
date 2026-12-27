---
title: CPAchecker 建置失敗、Z3／MathSAT native crash 與 Temurin 21
scope: tools/cpachecker
status: active
updated: 2026-12-28
tags: [cpachecker, ant, ecj, z3, mathsat, javasmt, jdk, sigsegv]
---

## 乾淨 checkout 的 `build-project-ecj` 一開始就失敗

strict policy 把 ECJ 警告當成錯誤，而 `.settings/org.eclipse.jdt.core.prefs` 是這個 Ant target 的必要輸入。檔案缺了或被改過，就先還原 repo 追蹤的版本，再修程式的診斷。完整檢查是 `ant all-checks`。Forbidden APIs 的結果要和未修改的 baseline 比對，不要沿用舊的 finding 數。

## bundled Z3 在 `configuration-checks` SIGSEGV（`codecvt<char16_t>`、`libstdc++.so.6`）

- Temurin 21.0.10+7 可重現，換 Z3 或只換 libstdc++ 都沒解決。同一 JDK 也會讓載入 MathSAT 的 test JVM 死在 codecvt。
- 改用發行版的 OpenJDK 21：`JAVA_HOME=/usr/lib/jvm/java-21-openjdk-amd64`，並把它的 `bin` 放進 PATH。同一套 solver 就能跑完 configuration 與 unit 階段。
- 沒有證實是 JDK 廠商、封裝還是 patch level 造成。參考 [JDK-8379560](https://bugs.openjdk.org/browse/JDK-8379560)。

## MathSAT crash：`msat::hsh::Hashtable<Symbol const*>::find` 經 `msat_make_term`

- 出現在 JavaSMT 6.0.0 加 native MathSAT 5.6.11。可能原因是 5.6.12 才有 reentrant build，而 JavaSMT 會在 creator 還活著時建立與銷毀共享的 prover environment；未確認。
- 移除 Ivy 對 5.6.11 的 override，讓 JavaSMT 解析到 5.6.15（需要 glibc ≥ 2.38）。
- 檢查實際載入的 library 版本與 `reentrant` 字樣，不要只看設定。這個 crash 是間歇的，新舊版各重播 100 多次都沒重現，不能當成修好的證明。

## `ant tests` 的其他失敗

- **`NegativeArraySizeException`，堆疊在 `net.sf.javabdd.JFactory.initialize`**：大記憶體主機上 forked JVM 的預設 heap 太大，JavaBDD 算初始表格大小時整數溢位。給 configuration-checks 的 JVM 設 `-Xmx4g`。
- **`a symbol for  already exists, but it has the wrong type: T(`，在 `msat_make_int_number`**：同一個 JVM 先跑 OpenSMT 再跑 MathSAT5 才會發生，單獨重跑一個 solver 看不出來。
- **`libz3.so: version GLIBC_2.38 not found`**：用 `ldd` 看 runtime 目錄裡實際的檔案，比對主機的 glibc。
- **configuration-checks 說自訂設定的選項沒有使用**：只供 include 的片段不能當獨立設定執行。把它們明確列出、只做解析檢查，不要全域忽略該前綴。
- 未修改的 baseline 若被既有警告的 `-Werror` 擋住，可用 `-Dcompile.warn=true`。

## 不要把所有 native crash 歸成同一個

- `libmathsat5j.so` 的插值路徑仍會 SIGSEGV；`init-3-u` 這題在兩次獨立批次都 crash，適合做最小重現。當時載入的版本推測是 5.6.15（未驗證）。

- `std::__codecvt_utf8_base<char32_t>::do_unshift`、JIT 的 `LinearScan::compute_global_live_sets`、`msat::HashMultiSet<...>::begin()` 在 Ubuntu OpenJDK 21 加 MathSAT 5.6.15 上也出現過，各自要另查。

測試與對照執行的環境隔離見 [隔離執行](isolated-test-and-ab-runs.md)。
