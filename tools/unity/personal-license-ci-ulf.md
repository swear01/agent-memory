---
title: "Unity Personal 授權給 GitHub Actions（GameCI）：Hub 只產生 UnityEntitlementLicense.xml，沒有 .ulf"
scope: tools/unity
status: active
updated: 2026-12-28
tags: [unity, gameci, license, ulf, github-actions]
---

2026-06 在 macOS、Unity 6000.3、GameCI v4 上實際走通一次。成功時 CI log 出現 `Successfully activated ULF license`、`Type: ULF`。

**症狀。** 新版 Unity Hub 啟用 Personal 後，可能只有 `~/Library/Unity/licenses/UnityEntitlementLicense.xml`，沒有 `/Library/Application Support/Unity/Unity_lic.ulf`。這個 XML 不能當 `UNITY_LICENSE` 用。

## 死路

- **`.alf` 網頁手動啟用**：網站拒絕 Personal，回 `serial can not be FREE type`。`unity-license-activate` 這類自動填網頁的工具也因此沒用。
- **在 Docker 用 `-username`／`-password` 啟用**：命令列啟用不適用 Personal。
- 「`.ulf` 必須在 Linux 產生」是錯的，它不綁作業系統或 Unity 版本。

## 可行

Hub 內附的授權程式可以直接要求 ULF：

```
/Applications/Unity Hub.app/Contents/Frameworks/UnityLicensingClient_V1.app/Contents/MacOS/Unity.Licensing.Client --activate-ulf --include-personal …
```

- 它需要有效的 Unity 登入 access token，只給上面兩個參數會以 exit 2 結束。最後成功那次的完整參數沒有留下，照 `--help` 核對。
- 回 401 `The access_token is already expired`（exit 26）代表路線正確、token 過期；先讓 Hub 或 Editor 更新登入再試。
- 先建立 `/Library/Application Support/Unity/`，成功後檔案在那裡。
- token 是憑證，不要印出來或留在 log。

