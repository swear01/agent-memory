---
title: riscv-formal 巨集的 token 級改名陷阱
scope: tools/yosys; riscv-formal（`rvfi_macros.vh`、nerv）
status: active
created: 2026-10-27
updated: 2026-12-22
tags: [riscv-formal, verilog, macro, rename, rvfi]
---

# riscv-formal 巨集的 token 級改名陷阱

對 riscv-formal（`rvfi_macros.vh`、nerv）做 token 級改名時：(1) 很多 `` `define `` 以空行結尾，刪空行會讓後面的 `` `else``/`` `endif`` 被吞進 macro；(2) `` `` `` token pasting（`rvfi_``name`、`rvfi_csr_``NAME``_rmask`）會在展開時拼出原名，被拼出的名字和 macro 引數都不能改。
