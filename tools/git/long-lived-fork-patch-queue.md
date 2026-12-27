---
title: 長期維護一個帶自訂 patch 的 fork：換 base、重放與發版
scope: tools/git
status: active
updated: 2026-12-28
tags: [git, fork, rebase, range-diff, cherry-pick, release, github-actions]
---

維護版從選定的上游 release 出發，依序疊上自己的 patch。每次換 base 都重建，不要一直 merge。多個 PR 疊在一起才出現的問題見 [疊加 PR 的相容性](fork-stacked-pr-compatibility.md)。

## 換 base 與重放

- 帶上游尚未合併的 PR：用 PR 的 tree 對它的 merge base 建一個 squash commit，再 `git cherry-pick`，才有正確的三方合併。直接 `git apply -3` PR diff 時，只要有一個檔案在維護版不存在，整份就中止。只 cherry-pick head commit 會漏掉前面的 commit。疊起來的 PR 只取 base PR 到 child PR 的差異。
- **複製進來的 overlay 要先 commit，再 cherry-pick。** 遇到衝突執行 `git cherry-pick --abort` 或 `git clean` 時，沒 commit 的檔案會全部消失（一次 584 個）。
- overlay 會帶回舊的 `package.json`，改版號的腳本比對不到就沒改成功。推 tag 前直接讀一次版本號。
- 若把發版紀錄放在 repo，產生 patch 時要排除該目錄，否則會一版一版放大到幾十 MB。
- Xcode 的 `.xcstrings` 按 key 的區塊拼接，`json.dumps` 還原不了它的格式與排序。

## 推送與 CI

- 同時推 PR 分支與 `main`，會讓 PR 變成 merged，它觸發的 run 可能取消 `main` 的 run。只推 `main`。
- refspec 變成 `…efs/heads/main`：zsh 把 `"$NEW:refs/heads/main"` 的 `:r` 當成修飾詞。寫 `"${NEW}:refs/heads/main"`。
- 重建的分支不是舊 `main` 的後代，PR 會顯示衝突，審查工具也會看到整個 patch 清單。另開只供審查的 PR，差異就只有兩版之間的改動：

```bash
git commit-tree "<新版>^{tree}" -p <舊 main> -m "Review only: ..."
```

## 發布檔案

- 下載後跑 `shasum -a 256 -c checksums.txt`。不符時先懷疑下載被截斷：`gh release download` 曾停在 80 MiB，用 `curl -L` 重抓就通過。
- 用完整檔名核對，`darwin-arm64` 這種子字串可能同時命中命令列版與桌面版。

私人細節：用 `qmd.sh --private` 搜尋「fork carry manifest rehearsal」
