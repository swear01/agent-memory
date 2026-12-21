---
title: 直接以 XML 編輯既有 DOCX 範本的防損毀原則
scope: tools
status: active
confidence: high
created: 2026-09-04
updated: 2026-12-22
tags:
  - docx
  - xml
  - python-docx
---

# 直接以 XML 編輯既有 DOCX 範本的防損毀原則

## 直接以 XML 編輯既有 DOCX 範本的防損毀原則

- 不要使用 Python 標準庫 `xml.etree.ElementTree` 解析並寫回 `word/document.xml`。ElementTree 預設會重寫 root `<w:document>` 的命名空間宣告（例如丟失 `mc:Ignorable`、將預設命名空間冠上 `ns0:` 前綴），且無法保障 OOXML 規範中 `<w:pPr>`、`<w:rPr>` 等子元素的嚴格先後順序，這會立即觸發 Microsoft Word 開啟時的「Word 找到無法讀取的內容」損毀阻擋提示。
- 正確做法：使用基於 `lxml` 的 `python-docx` 進行就地修改。針對範本中已有之佔位符或下劃線（如 `_____:_____` 或空格 run），直接修改 `run.text = '...'`，完整保留既有 run 的所有字型、字級、樣式屬性與 schema 順序。
- 若儲存格段落原本無 run 需新增文字，使用 `p.add_run(...)`，不可使用 `p.text = ''` 清除段落（python-docx 的 `p.text = ''` 會留下無 text 子節點的空 run `<w:r/>`，在部分嚴格版 Word 中被判定為格式異常）。
- 驗證方法：解開 docx 比對修改前後的 `word/document.xml`，確認 diff 僅為 `<w:t>` 內的純文字替換，其餘標籤與屬性完全 100% 一致。
- 表格欄位字級對稱性：公部門或學校範本常有預設年份與空白月份字級不對稱問題（如年份 14 pt、月份空格 10 pt）。填入數字時需檢查相鄰欄位的 `sz` 屬性並統一設定（例如統一改為 13 pt 置中對齊），避免視覺落差。
- 表格簽名圖檔植入：使用 `python-docx` 插入透明背景簽名圖片時，需依據表格 `trHeight` 設定圖片高度（如 `height=Inches(0.26)` 配合 423 dxa），確保段落水平置中且不膨脹表格整體高度造成分頁。
