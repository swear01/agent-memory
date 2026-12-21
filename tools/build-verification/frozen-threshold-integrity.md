---
title: "產物超限不能靠放寬既定 gate 過關"
scope: tools/build-verification
status: active
updated: 2026-12-22
---

# 產物超限不能靠放寬既定 gate 過關

症狀：產物超過既定大小限制（例如固定 9 MiB gate），有人想把門檻調高（例如 10 MiB）讓它過關。

已凍結的大小限制是驗收條件。超限時調查並縮減產物，或如實保留未通過狀態；不能為了讓本次產物過關而自行提高門檻。未驗證。
