---
title: "填寫 DOCX 範本：p.text = '' 留下空 run、相鄰欄位字級不一、簽名圖撐高表格"
scope: tools/docx
status: active
updated: 2026-12-28
tags: [docx, xml, python-docx]
---

# 填寫 DOCX 範本：`p.text = ''` 留下空 run、相鄰欄位字級不一、簽名圖撐高表格

- 不要用 `xml.etree.ElementTree` 寫回 `word/document.xml`：命名空間宣告會被改寫（例如丟失 `mc:Ignorable`），Word 開啟時報「Word 找到無法讀取的內容」。用 `python-docx` 改既有的 `run.text`。
- 若儲存格段落原本無 run 需新增文字，使用 `p.add_run(...)`，不可使用 `p.text = ''` 清除段落（python-docx 的 `p.text = ''` 會留下無 text 子節點的空 run `<w:r/>`，在部分嚴格版 Word 中被判定為格式異常）。
- 表格欄位字級對稱性：公部門或學校範本常有預設年份與空白月份字級不對稱問題（如年份 14 pt、月份空格 10 pt）。填入數字時需檢查相鄰欄位的 `sz` 屬性並統一設定（例如統一改為 13 pt 置中對齊），避免視覺落差。
- 表格簽名圖檔植入：使用 `python-docx` 插入透明背景簽名圖片時，需依據表格 `trHeight` 設定圖片高度（如 `height=Inches(0.26)` 配合 423 dxa），確保段落水平置中且不膨脹表格整體高度造成分頁。
