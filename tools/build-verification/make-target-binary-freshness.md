---
title: "make 的陷阱：`make pono` 不更新執行檔、.d 檔從 Mac 帶到 Linux、make clean 刪掉 tracked 檔"
scope: tools/build-verification
status: active
updated: 2026-12-28
tags: [make, stale-binary, rsync, benchmark, abi]
---

# make 的陷阱

- **Pono 的 `make pono` 沒有報錯，但不會更新執行檔。** 實際 target 是 `pono-bin`。
- **編譯失敗被 `make … | tail` 吃掉，benchmark 照跑舊 binary**，新版「沒有變快」。同一個工作裡發生三次以上。改用 `make … > build.log 2>&1 && 跑測試`。
- Pono 在共用標頭的 class 加欄位後一啟動就 `malloc(): invalid size`：只重建了 `.so`。執行 `touch ../pono.cpp && make pono-bin`。
- 從 Mac 同步到 Linux 編譯時，把 `.d` 相依檔一起傳過去，make 會停在 `No rule to make target '/Library/Developer/CommandLineTools/SDKs/…'`。同步加 `--exclude '*.o' --exclude '*.d'`，已傳過去的在遠端刪掉。
- `make clean` 曾刪掉 `include/` 下被 Git 追蹤的 `.cpp` 和資料檔，install rule 只會複製標頭回去。清理前用 `git ls-files <dir>` 核對。
