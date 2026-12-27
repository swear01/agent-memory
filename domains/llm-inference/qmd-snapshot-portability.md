---
title: "QMD vectors can be distributed as quiescent local snapshots"
scope: domains/llm-inference
status: active
updated: 2026-12-28
---

# QMD vectors can be distributed as quiescent local snapshots

Use this when some machines have a GPU and others would embed too slowly on CPU. Checked with QMD 2.8.3.

- GPU-generated vectors work on CPU destinations if the embedding model URI and bytes, QMD and sqlite-vec versions, and Git content baseline match. If the bytes behind an unchanged model URI change, re-embed. Copy the model file if needed, not platform-specific runtime files.
- Checkpoint and close the source database before copying; never copy only a live main SQLite file. Stop the destination's QMD writers and keep the old index set for rollback.
- Check the snapshot's collection inventory. A general index may include local-only notes even when the embed command specified `-c <collection>`. Build a separate index holding only what the destination may see.
- Verify with one semantic query; counts or an integrity check alone do not prove retrieval. A changed SQLite checksum after `update` is normal.
- Git keeps the canonical notes. Snapshots only speed up bulk embedding and stay out of Git.
