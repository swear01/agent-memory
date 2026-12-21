---
title: 1123 BMS、Density Evolution 與 Spatial Coupling 學習進度
scope: projects/error-correcting-codes / 1123 BMS channels, irregular LDPC, spatial coupling
status: reviewed-by-user-not-assessed
updated: 2026-12-22
---

# 學習進度

- 來源為老師的 `Symbol1/Correct2026/1123.ipynb` 與逐步問答。使用者於 2026-11-23 至 2026-11-27 走完 Sum-Product Rule、BMS Channels、Density Evolution on BMS、Irregular LDPC Codes、Spatial Coupling 各章，以及週五第 1–4 題、週一第 5–8 題與額外練習 1–2。
- 狀態為使用者自述理解；尚未以獨立測驗驗證熟練度。

# 易混淆點

- **Sum-Product 的兩個域**：VN 在 likelihood / LLR 域相加；CN 在 $\mathbb{F}_2$ Fourier / bias 域以 $\beta = \tanh(L/2)$ 相乘（2 點 DFT 把 pmf convolution 變乘法）。
- 樹上算的是精確 posterior。有 cycle 時同一份證據繞回重複計入，LLR 偏高，所以 girth 越大越好。
- BPSK 送 `0`（$\mapsto +1$）、LLR 分子為 `x=0`，故機率 `0.5` 對應 LLR 中立點 `0`，送 `0` 與送 `1` 的分布以 `0` 左右鏡像對稱。通道對稱性在 LLR 座標下是 $\Pr(L=-t)=e^{-t}\Pr(L=t)$。若為高斯，必須是 Symmetric Gaussian $\mathcal{N}(m, 2m)$，變異數為平均值的 2 倍，否則高度比與刻度自相矛盾。
- **BSC 混合模型**：給定 $|L|=t$，翻轉率鎖死為 $p=\frac{1}{1+e^t}$，接收端從 $|L|$ 知道這次的 $p$。因此任何 BMS 等價於依 mixing distribution $g(p)$ 抽 $\operatorname{BSC}(p)$，不等式可先對 BSC 證再取期望值。
- **Density Evolution 夾擠**：$B = \mathbb{E}[e^{-L/2}]$ 在 VN 相乘（Laplace transform 對稱中心兼最低點 $s=1/2$）；$T = \mathbb{E}[|\tanh(L/2)|] = 1-2P_e$ 在 CN 相乘。一般 BMS 被夾在 $\operatorname{BEC}(B)$ 與 $\operatorname{BEC}(2P_e)$ 之間。同 capacity $C$ 下 BEC 的 $B$ 最小、BSC 的 $B$ 最大（$(3,6)$ 在 $C \ge 0.72$ 必成功）。
- **Irregular LDPC 的 degree-2 兩難**：沒有 degree-2（$\lambda_2=0$）時原點斜率為 $0$，容量浪費；放太多則原點斜率 $\epsilon\lambda_2\rho'(1) > 1$，撞到 Stability condition，在終點前反彈卡死。
- **Right-regular 的代價**：CN degree 固定為 $r$ 時，EXIT chart 上通道面積正比於 $(1-R)-\epsilon$。把通道擠窄會逼近容量，但最大 VN degree 暴增，迭代輪數也暴增。
- **Spatial Coupling**：把 $M$ 個 regular code 排成鏈，VN 邊往後連 $w$ 格。兩端 CN 較輕，先解開，兩道解碼波往中間推進。位能 $U(x)$ 中若 $x=0$ 比右邊卡死谷底更深（$U(x)>0$），波會推過整條鏈，讓 regular + BP 達到 MAP 門檻 $\epsilon^{\text{pot}}$（例如 $(6,12)$ 從 $0.3075$ 升至 $0.4999$）。代價是 $O(w/M)$ rate 損失與 $O(M)$ 迭代輪數。不可把 $w$ 開到接近 $M$，否則 rate 歸零且失去局部邊界。
- **Poisson channel 與 CN 合併**：$\operatorname{PC}(\lambda, q)$ 中接收端知道 $N$，所以是真正的 BMS 混合通道。在 CN 合併下靠 Poisson 可加性封閉（$\lambda+\mu$），$T=e^{-2q\lambda}$，對應 AWGN 在 VN 合併的 $B=e^{-m/4}$。
- **第 7 題極限**（$2q\lambda=s$，$\lambda\to\infty$）：只算均值不夠，須證 $\operatorname{Var}(p_N) = \frac{e^{-2s}}{4}(e^{s^2/\lambda}-1) \to 0$，再用 Chebyshev 不等式把偏離機率壓到 `0`，才證得收斂至 $\operatorname{BSC}((1-e^{-s})/2)$。
- **額外練習 1 陷阱**：$\operatorname{PC}(\lambda, W)$ 推廣到一般 BMS 在 CN 合併（$\boxdot$）成立，$N=0$ 是無雜訊 $L=+\infty$（乘法單位元素）。若換成 VN 合併（$\odot$），$N=0$ 必須改為完全抹除 $L=0$（加法單位元素），否則 $+\infty$ 會吸乾整條加法而破功。

# 作業位置

- 作業位於 `<project-root>/document/學習紀錄/碩一/錯誤更正碼/w12/`，沿用 `w11` 的 A4 11pt 20mm LaTeX 模板，課程為 `錯誤更正碼 (EE5029)`（NTU COOL）。
- 週五 `1127fri.tex`／`1127fri.pdf`（第 1–4 題），搭配 `scripts/q4_awgn_mixing.py` 與 `pgfplots` 繪製 `figures/awgn_{05,08,12}.dat`；週一 `1130mon.tex`／`1130mon.pdf`（第 5–8 題）。
