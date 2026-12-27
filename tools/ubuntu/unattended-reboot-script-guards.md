---
title: 無人值守的升級重開腳本：flock 測不出 apt 鎖、回退時 Version '' not found、pin 擋住模擬
scope: tools/ubuntu
status: active
updated: 2026-12-28
tags: [apt, dpkg, fcntl, flock, reboot]
---

# 無人值守的升級重開腳本

## 判斷 apt 或 dpkg 是否忙碌

**`flock(1)` 測不出來。** 它用另一種鎖，看不到 apt 持有的 fcntl 鎖。`pgrep` 找 `unattended-upgr` 則永遠命中：常駐的 `unattended-upgrade-shutdown` 的 comm 會截斷成這個名字。改測 apt 實際用的鎖，失敗就是忙碌：

```bash
for f in /var/lib/dpkg/lock-frontend /var/lib/dpkg/lock; do
  python3 -c 'import fcntl,sys; fcntl.lockf(open(sys.argv[1],"a"), fcntl.LOCK_EX|fcntl.LOCK_NB)' "$f"
done
```

## 終態、回退與模擬

- 條件不符只跳過這一輪，不要寫「已完成」。真的嘗試過（重開或失敗回退）才寫終態。
- 回退清單用 `dpkg-query` 萬用字元列套件時，只取 `db:Status-Abbrev` 為 `ii` 的。`un` 條目沒有版本，會讓 apt 報 `Version '' ... not found`。
- 平時用 pin 擋住該套件時，`apt-get -s` 模擬安裝要加 `-o Dir::Etc::PreferencesParts=<空目錄>`，才看得到拿掉 pin 的結果。
- 多台一起重開時，其他台重開前要連線的那台（例如協調服務）最後重開。

私人細節：用 `qmd.sh --private` 搜尋「GPU 主機 驅動 CUDA 維護」。
