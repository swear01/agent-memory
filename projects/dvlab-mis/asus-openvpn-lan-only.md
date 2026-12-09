---
title: DVLab ASUS OpenVPN on a LAN-only uplink (retired)
scope: projects/dvlab-mis
status: retired
updated: 2026-12-09
---

## Retired 2026-12-09

OpenVPN moved to zeus (192.168.1.201:1194, pool 10.208.54.0/24, full tunnel). The Zyxel `.141:443` forward and policy now point at zeus, and the published `DVLAB.ovpn` is the zeus profile. The old ASUS profile is archived as `archive/DVLAB-asus-20261209.ovpn` in the shared dvlab-vpn directory. The rest of this note is history.

ASUS side, done over LAN SSH:
- Set `VPNServer_enable=0` and `vpn_serverx_eas=` (previously `1` and `1,`), ran `nvram commit` and `service stop_vpnserver1`. Verified tun21 is gone, nothing listens on 1194, and no vpnserver process runs. The stock stop also emptied `OVPNSF`.
- Removed the `cru dvlabvpnfw` job and set `script_usbmount=` back to its original empty value (committed). Deleted the running FORWARD tun21→br0 ACCEPT and the nat SNAT rule.
- `/jffs/dvlab-vpnfw*.sh*` and `/jffs/.dvlab-*.txt` are kept as records only. Nothing calls them.
- The pre-retire nvram, cru and iptables state is in `/jffs/.dvlab-pre-retire-20261209.txt`.
- Wi-Fi radios, LAN IP, `sw_mode=1` and the web UI were unchanged afterwards. sshd is back at `0`.
- Rollback: `nvram set VPNServer_enable=1 vpn_serverx_eas=1,`, commit, then `service start_vpnserver1`. Restore `script_usbmount` from the pre-retire file and run `/jffs/dvlab-vpnfw.sh`. The Zyxel forward would also have to point back at ASUS.
- Lesson: a login.cgi attempt with empty credentials, for example when stdin was redirected away from the vault pipe, counts as a failed login. After two failures ASUS returns `error_status=10` and `captcha_on=1`, and scripted logins fail until a browser login with the captcha succeeds or the lock expires. Never send `</dev/null` to the credential pipe. Do not write credentials to temp files to reuse them; open a separate `vault run` per call.

## History

The TUF-AX6000 is in ASUS router mode with DHCP disabled, a LAN uplink and disconnected WAN. The OpenVPN server supports TCP, even though the device acts as the Wi-Fi AP. Set a LAN default route via the perimeter firewall for return traffic. A public TCP 443 virtual server on the Zyxel can map to ASUS TCP 1194; the WAN-to-LAN policy matches the translated internal port. Leave existing IKEv2 UDP services alone.

On stock ASUSWRT 3.0.0.4.388, the form submission must include the selected VPN server unit. Without it, the unit-specific settings are not applied and the daemon can fail with an invalid `server-bridge` directive even when the GUI shows TUN. Verify daemon state and the actual TCP listener before opening the perimeter.

In this LAN-only setup, a successful external TLS handshake and a pushed LAN route did not prove LAN access. The ASUS IPv4 FORWARD chain had a DROP policy and no VPN chain jump. Adding a rule scoped to the VPN TUN interface, VPN pool and lab LAN, plus SNAT to the ASUS LAN IP for those same source and destination subnets, made an external SSH probe to a lab host work. A static route on Zyxel alone did not fix it; it was removed. Test an actual LAN service and confirm the public default route remains unchanged.

The stock generator filtered OpenVPN lifecycle hooks from the generated server config, even when NVRAM retained the custom directives. The test rules were installed in the running firewall only; an ASUS reboot or firewall reload can remove them. Do not describe this as reboot-persistent. For a durable deployment, prefer a supported routed attachment or a maintained internal VPN host, then test again from outside the lab. The temporary ASUS management SSH was disabled after inspection.

## Distribution and connection

- Publish the current profile as `DVLAB.ovpn` in `<remote-home>/dvlab-vpn/`, next to the existing IKEv2 and L2TP packages. The shared directory is `root:admin`, mode `2775`; distributable files are `root:admin`, mode `0664`. Verified an admin can write, an ordinary lab account can download but not write, and existing package checksums still match. Leave previously private archive entries private.
- The public HackMD installation guide lists a short **OpenVPN** option. Since 2026-12-09 it says: no login, full tunnel via .141, works on the lab LAN, re-download pre-12-09 profiles (see [[shared-egress-141-for-servers]]). The restricted Google network manual records the topology and restart limitation under Remote VPN access → OpenVPN; the restricted IKEv2 guide links to it. Do not publish profile contents or login details in a guide.
- The distributed profile uses `proto tcp-client` and connects directly to the public TCP 443 endpoint. This is OpenVPN over TCP, not HTTPS or SSH. OpenVPN over SSH is a separate fallback: it requires SSH access to zeus first, then a loopback-only `ssh -L` forward from the client to ASUS TCP 1194 and a private copy of the profile with its remote set to the loopback port. Verified direct external OpenVPN authentication, LAN SSH and split routing, and separately verified zeus can reach the ASUS VPN port. Neither the dorm network nor an end-to-end SSH-wrapped VPN connection was tested.

## Authentication (stock 388)

- There is no certificate-only mode. Username/password is always required. `vpn_server1_igncrt=1` means username/password *only*, which is the opposite. `vpn_server1_userpass_auth` does not exist on this firmware (applyapp returns `modify:0`). The router's admin account (`http_username`) is also an implicit OpenVPN user, hidden in the GUI list. Never hand it out.
- appGet masks the OpenVPN passwords in `vpn_serverx_clientlist`. Resubmitting the list requires every password. To change a password, send `action_mode=apply`, `vpn_server_unit=1`, `vpn_serverx_clientlist=<user>pass`, `rc_service=restart_chpass;`. Verified 2026-12-08: this alone works, needs no OpenVPN restart, and does not disconnect connected users.
- The ASUS web token is bound to the User-Agent. Use the same UA for login and later requests. The 388 GUI is `/VPN/vpns.html` plus `/VPN/vpns_openvpn.js`.
- Since 2026-12-08, `DVLAB.ovpn` embeds the `dvlab-pilot` credentials in `<auth-user-pass>` (vault item `DVLAB OpenVPN dvlab-pilot`) and drops `auth-nocache`. The pre-change copy is in `archive/2026-12-08-before-embedded-auth-b38e0f67/`. Publishing needs `su_mazu` (swear02, sudo).
- LAN forwarding (2026-12-09). Testing from a mazu container: the pushed `192.168.1.0/24` route captures the tunnel's own packets to 192.168.1.10. Add `ip route add 192.168.1.10/32 via <container default gw>` first, or the LAN wrongly looks unreachable. That artifact caused the false "LAN broken" report on 12-08.
- After `service restart_firewall`, stock 388 builds `FORWARD -j OVPNSF` / `OVPNSF -i|-o tun21 ACCEPT` itself. Earlier the FORWARD chain was minimal and missing these. The only non-stock rule needed is `POSTROUTING -s 10.208.53.0/24 -d 192.168.1.0/24 -o br0 -j SNAT --to 192.168.1.10`, because Zyxel, not ASUS, is the LAN gateway.
- Stock 388 does not run `/jffs/scripts`. The only boot-time nvram hooks are `script_usbmount`, `script_usbumount` and `script_usbhotplug`, and they fire only when USB storage is mounted. Since 2026-12-09, idempotent `/jffs/dvlab-vpnfw.sh` holds the FORWARD+SNAT rules. `script_usbmount` runs it and adds a `cru` job (`dvlabvpnfw`) that re-runs it every minute. This survives a reboot **only if a USB storage stick is plugged into the ASUS**. The pre-change iptables dump is `/jffs/.dvlab-iptables-before-20261209.txt`. ASUS SSH is enabled via applyapp `sshd_enable=2` (LAN only) + `restart_sshd;` and is now back to `0`. Paramiko is available on mazu for password SSH (no sshpass).
- No-SNAT attempt (2026-12-09), rolled back. Zyxel had a static route 10.208.53.0/24 → 192.168.1.10 (lan1). With ASUS SNAT removed, lab hosts saw the real source 10.208.53.x and replied via their default gateway, Zyxel (dst MAC f4:4d:5c:75:2f:9a). Zyxel never hairpinned the replies back out lan1 to ASUS: ASUS conntrack stayed `SYN_SENT [UNREPLIED]`, and no ICMP redirect was seen. The ASUS side was fine (`OVPNSF -o tun21` + ESTABLISHED). Zyxel's same-interface/asymmetric-route handling must allow this before SNAT can go. A no-SNAT variant of the script is kept at `/jffs/dvlab-vpnfw-nosnat.sh.bak`.
- When tcpdumping on mazu over SSH, start it with `sudo setsid … & disown` from `su_mazu`, or it dies with the session and shows nothing.
