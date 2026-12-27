---
title: Background agents on a shared NFS home all claim the same machine identity
scope: tools/sqlite
status: active
updated: 2026-12-28
tags: [nfs, agent, runner, machine-id]
---

# Background agents on a shared NFS home all claim the same machine identity

Background agents or runners that read their machine ID from the shared home will all claim the same identity. Give each host its own runtime directory on local disk, and check the local settings, the supervisor, and the server's registration together.
