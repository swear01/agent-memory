---
title: gups（ieda1、ieda2）root 登入方式與網管交接
scope: machines/gups
machine: gups
status: active
created: 2026-12-23
updated: 2026-12-23
tags: [gups, ieda1, ieda2, root, ssh, handover, 交接, PermitRootLogin]
---

# gups root 登入與網管交接

## 現行規則（兩台相同）

- SSH 登入 root 只收金鑰：`PermitRootLogin prohibit-password`，檔尾 `Match User root` 另有 `AuthenticationMethods publickey`，所以連密碼提示都不會出現。一般帳號仍可用密碼。
- root 密碼保留、帳號沒有鎖定，只能在本機螢幕鍵盤登入時使用（文字主控台或圖形登入畫面）。不要用 `passwd -l root`。
- root 的密碼和金鑰是每台各自的，不經 IPA。IPA 的 `admin` 是另一組密碼。

## 交接步驟（兩台都要做）

1. 加入新網管的公鑰，二選一：
   - 現任網管用金鑰登入，把新公鑰加到 `/root/.ssh/authorized_keys`。
   - 新網管在本機用 root 密碼登入，自己加入公鑰。
2. 新網管從外部另開連線，確認兩台都能用新金鑰登入。這一步成功前不要做下一步。
3. 從兩台的 `/root/.ssh/authorized_keys` 移除舊網管的公鑰。留意兩台之間互連用的金鑰，不要一起刪掉。
4. 在本機用 `passwd` 換 root 密碼，並換掉 IPA `admin` 的密碼。
5. 更新 `/etc/fail2ban/jail.local` 的 `ignoreip`：移除舊網管的固定來源，加入新的。

## 檢查與還原

- 檢查：`sshd -T -C user=root,host=x,addr=1.2.3.4 | grep -E '^(permitroot|authenticationmethods)'`；從外部用 `-o PubkeyAuthentication=no` 登入 root，應回 `Permission denied (publickey)`。
- 還原：在該台執行 `bash /root/root-ssh-key-only-20261223/undo.sh`。
- 金鑰全部遺失時，到機器前用 root 密碼登入再加新金鑰。

相關：[[sssd-login-memory-protect]]、[[freeipa-ieda-servers]]、[[nic-pcie-tx-corruption]]
