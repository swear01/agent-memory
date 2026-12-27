---
title: Shell 指令的常見陷阱：source rc 提早 return、flock 自鎖、rg 與 ugrep、awk -v、findmnt、fuser -m、密鑰外洩
scope: tools/shell
status: active
updated: 2026-12-28
tags: [shell, bash, rg, ugrep, pipeline, exit-code, source, flock, secrets]
---

# Shell 指令的常見陷阱

zsh 和 macOS 特有的錯誤（`== not found`、`no matches found`、變數不分詞、BSD sed）見 [zsh 執行 bash 寫法](zsh-equals-and-nomatch.md)。長工作的啟動與停止見 [長時間工作的腳本](long-job-script-traps.md)。

## 環境與參數

- **source shell rc 後，後段的設定沒生效。** rc 前段遇到非互動 shell 就 return。需要的設定明確傳入；檢查時只看變數是否存在，不印內容。
- `${X:-a {b} c}` 在第一個 `}` 就結束展開，後半段變成多餘文字。先把預設值放進變數。
- 外層包裝已拿著鎖，內層又對同一個檔案 `flock`，會永遠等下去，看起來像在排隊。鎖只在一層拿。

## 搜尋

- **rg 沒給路徑時可能搜 stdin**（SSH、pipe、`python3 -`）。空結果不能證明沒有；寫 `rg pattern .`。exit 1 是無匹配，exit 2 是錯誤，要看 stderr。
- **`grep` 其實是 ugrep 時，`.{0,160}關鍵字.{0,160}` 報 `exceeds complexity limits`**（exit 2）。這是樣式被拒絕，不是沒有匹配；後面接 `| head` 就容易看錯。縮小次數不一定有用（兩側 25 次也失敗過），改用固定字串找到位置，再用 Python 切前後文。

## 掛載與路徑

- **`awk -v m="$x"` 比對路徑永遠不相等。** `-v` 會解碼 `\n`、`\t`、`\x20`，而 `findmnt -r` 把路徑裡的空格輸出成 `\x20`。改用環境變數：`m="$mnt" awk '$1 != ENVIRON["m"]' <<<"$MOUNTS"`。
- `findmnt -r` 的 `\x20` 在 bash 用 `printf '%b'` 解碼；dash 的 `printf %b` 不解 `\xNN`。
- **同一裝置掛在多個路徑，檔案被算兩次。** 依 `MAJ:MIN` 去重。`find -xdev` 擋不住同一檔案系統的 bind mount，要把該裝置的其他掛載點 `-prune` 掉。
- **`fuser -vm <dir>` 永遠非空，還列出 systemd 和目前的 SSH。** `-m` 查的是該路徑所在的整個檔案系統。改用 `fuser -v <dir>`，再用 `lsof` 篩選路徑；`findmnt -T <dir>` 看它屬於哪個掛載。不要因此殺那些行程。

## 會印出密鑰的指令

- NIS（例如 `MERGE_PASSWD=true`）下，`getent passwd <user>` 的第二欄可能是完整密碼雜湊。查 UID 用 `id -u <user>`；要 home／shell 時，在主機端先去掉第二欄再帶回。
- `env` 後面沒接到指令時會印出整份環境變數，含 API key。設變數直接寫 `VAR=值 指令`。
- `at -c <job>` 會印出排程當下的整個環境。只看最後幾行的指令。
