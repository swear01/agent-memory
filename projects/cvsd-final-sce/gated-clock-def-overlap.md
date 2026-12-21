---
title: Overlapping centerline in a complete defIn -nets replacement
scope: project/cvsd-final-sce
status: active
created: 2026-12-22
updated: 2026-12-22
tags: [cts, def, via, metal]
---

# Overlapping centerline in a complete defIn -nets replacement

SCE-147 hit an overlapping centerline in a complete `defIn -nets` replacement. The new CTS736 branch overlapped the last 2.300 µm of an existing M3 segment. The fresh native DEF dropped the extension, leaving two connectivity opens, a dangling wire, and one minimum-area marker at the orphaned via. Splitting at the original VIA34 junction and emitting only the non-overlapping extension preserved the signed metal and via union exactly. Compare signed vs. exported DEF and via-expanded GDS before RC, even when the pre-import geometry has no spacing errors.

Evidence: SCE-147 in the MAIN ledger.
