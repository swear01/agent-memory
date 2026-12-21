---
title: bsdtar 與 RAR 封存處理：精確選取 member 與轉成 7z
scope: global
tool: bsdtar, sevenzip
tags: [bsdtar, libarchive, archive, glob, rar, rar5, 7z, macos]
status: active
created: 2026-09-03
updated: 2026-12-22
---

# bsdtar 與 RAR 封存處理

## 精確選取含 glob 字元的 archive member

`bsdtar -x` 與 `bsdtar -t` 的 positional operands 是 shell-style glob patterns。即使透過 Python `subprocess`、沒有 shell 介入，`[abc]`、`*`、`?` 仍由 `bsdtar` 解讀。`--` 只結束 option parsing，不會關閉 pattern matching，shell quoting 也無法改變這點。

因此 archive 內若有 literal 名稱 `[SumiSora][08].mkv`，這個命令可能回報 `Not found in archive`，但不代表 archive 或 payload 損壞：

```text
bsdtar -xOf <archive> -- '[SumiSora][08].mkv'
```

先以不帶 selector 的 `bsdtar -tf <archive>` 核對 raw name 與唯一 occurrence，再把 `\`、`*`、`?`、`[`、`]` 各自加上反斜線，傳給 `bsdtar`：

```python
def bsdtar_literal_pattern(path):
    return "".join("\\" + char if char in "\\*?[]" else char for char in path)
```

例如 selector 應傳成 `\[SumiSora\]\[08\].mkv`。修正後仍須檢查 return code、stderr、實際輸出 bytes 是否等於 declared member size；需要內容身分時再計算 SHA-256。這能區分 scanner selector bug、重名／正規化問題與真正 payload 問題。

## 將不相容的 RAR 轉成 7z

Homebrew `sevenzip` 26.02 的 `7zz` 可能能辨識 RAR5 清單，卻在測試或解壓時對每個檔案回報 `ERROR: Unsupported Method`。同一個封存檔可能仍可由 macOS 現有的 libarchive `bsdtar` 正常讀取與解壓。

安全轉換流程：

1. 保留原 RAR，不先刪除。
2. 用 `bsdtar -xpf source.rar -C "$tmp"` 解到 `mktemp -d` 建立的暫存目錄。
3. 用 `7zz a -t7z -mx=9 -m0=lzma2 -ms=on -mmt=on output.7z input-directory` 建立 7z。
4. 執行 `7zz t output.7z`，再解開新 7z，以 `diff -qr` 對照原解壓目錄；同時核對檔案數與未壓縮位元組數。
5. 將新 7z 放到目的地並確認雲端上傳完成後，才把舊 RAR 移到垃圾桶。

不要把 `7zz t` 的零退出碼單獨視為 RAR 可完整解壓的證明；仍須檢查輸出是否含 `Unsupported Method`。新 7z 的驗證則以 `Everything is Ok` 加上重新解壓逐檔比較為準。
