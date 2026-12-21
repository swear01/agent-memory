---
title: "Skill 載入、發現與同步後的 runtime 問題"
scope: tools/skillshare
status: active
updated: 2026-12-22
---

# Skill 載入、發現與同步後的 runtime 問題

## SKILL.md 的 description 含冒號加空格時 skill 被略過

症狀：單行、未加引號的 description 含冒號加空格，Pi parser 報 `Nested mappings` 並略過該 skill。使用 block scalar 的其他 description 沒有同樣問題。

- 讓 description 使用合法的引號或 block scalar。
- 用實際 loader 解析，再同步 canonical source 並核對可用 skill 清單。檔案存在不代表載入成功。
- 已有最小 parser/loader 重現可供參考，此修法當時尚未實施。

## 忽略 skill 內容不等於排除整個 skill

症狀：shelf skill 仍出現在多個 target。config.yaml 的 ignore 只處理 skill 內部的檔案，沒有把整個 skill 排除於 discovery。

- 排除設定先辨識作用層級。
- 驗證實際 discovery 清單與既有連結，不能只確認設定檔有寫入名字。
- 來源提出改用來源根目錄的 `.skillignore`，但沒有清除連結後的結果，此做法未驗證。
- 使用前依安裝版本重新確認 ignore 語意。

## 同步後 runtime 的實際落點

症狀：同步後 active skill 路徑成為指向 durable source 的符號連結，而原本預期的位置沒有共用的 venv。

- 同步或切換 skill 安裝方式後，解析 active path 的實際目標。
- 核對 interpreter 與依賴是否仍可用，再決定重用或重建。
- 不能假設原路徑下的 venv 必然跟著搬移。
- 不要把單一來源的重建提案當成所有 repo 的 venv 儲存政策。

未驗證。
