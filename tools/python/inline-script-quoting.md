---
title: import lxml、import pptx 報 circular import；heredoc 裡 multiprocessing 報 ConnectionResetError
scope: tools/python
status: active
updated: 2026-12-28
tags: [python, import, lxml, pptx, inspect]
---

# import 報 circular import，套件卻沒壞

`import lxml`、`import pptx` 報 circular import 時，先看同目錄有沒有自己寫的 `inspect.py` 這類與標準函式庫同名的檔案。改檔名。

## Python 3.14：heredoc 裡用 process pool 報 ConnectionResetError

`python3 - <<'EOF'` 裡用 process pool，traceback 有 `multiprocessing.forkserver` 和 `ConnectionResetError: [Errno 104] Connection reset by peer`。可能是 Linux 預設改用 forkserver，子程序無法重新匯入來自 stdin 的主程式（未做對照）。工作都在外部程式時改用 `ThreadPoolExecutor`；否則存成檔案並加 `if __name__ == "__main__":`（未驗證）。
