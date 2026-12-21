---
title: 1005 有限域學習進度與易混淆概念
scope: projects/error-correcting-codes / 1005 finite fields tutoring
status: reviewed-by-user-not-assessed
updated: 2026-12-22
---

# 學習進度

- 來源為逐步問答與老師的 `Symbol1/Correct2026/1005.ipynb`。使用者於 2026-10-20 自述「我讀的差不多了」，已討論 field 定義到 irreducible / primitive polynomial。
- 尚未以獨立作答或測驗確認熟練度，也不代表整門課、後續講義或作業已完成。
- 下次從使用者的新問題接續。需要複習時先用具體算例確認，不預設要把 field 定義從頭重講。

# 易混淆點

- 此課的 field 譯為「域／體」。非零元素必須有乘法反元素，所以整數不是 field（2 沒有整數反元素）。
- 有限域的 characteristic 必為質數 $p$，由 1 反覆相加生成 prime subfield $\mathbb{F}_p$，$F$ 是其上的有限維向量空間，因此元素數為 $p^n$。這排除任何 6 元素的 field，不只是排除整數 mod 6 的運算。
- 不能把「prime field 只能有限」當成定義；characteristic 0 的 $\mathbb{Q}$ 也是 prime field。
- Field 公理不要求書寫唯一。固定 basis 後係數座標才唯一：spanning 保證存在，linear independence 保證唯一。
- Quotient ring $R/I$ 取商後不一定是 field。
- Splitting field 是讓指定多項式完全分解、由原域與全部根生成的最小擴張。只加一個根不一定足夠。
- **Root bound 只對整域成立**：非零 $d$ 次多項式至多有 $d$ 個不同根，不要求恰好 $d$ 個。反例：$\mathbb{Z}/8\mathbb{Z}$ 中 $x^2-1$ 有根 $1,3,5,7$。證明依賴沒有零因子，$\mathbb{Z}$ 雖非 field 仍適用；有限整域必為 field。
- **$x^q-x$ 的根集合封閉**：Frobenius 給 $(a+b)^q=a^q+b^q$；前提 $g(a)=g(b)=0$ 才給 $a^q=a$、$b^q=b$，因此 $g(a+b)=0$。不可把 $a^q=a$ 當作任意 splitting-field 元素的規則。$x^q-x$ 以 formal derivative $-1$ 非零證明無重根，故恰好 $q$ 個根；確認根集合封閉後，即得大小 $q$ 的有限域。

# GF(4) 與兩種表示

- $\mathrm{GF}(4)=\mathbb{F}_2[x]/(x^2+x+1)$，與 $\mathbb{Z}/4\mathbb{Z}$ 的運算不同。令 $\alpha=[x]$，則 $\alpha^2=\alpha+1$；$\alpha$ 不是普通整數 2。
- 元素為 $0,1,\alpha,1+\alpha$，各自唯一寫成 $a+b\alpha$（$a,b\in\mathbb{F}_2$）。加法係數 mod 2；$\alpha^{-1}=\alpha+1$。
- 先確認括號與變數：$(\alpha+1)/\alpha=\alpha$，但 $\alpha+1/\alpha=1$。
- 老師採 row-vector 慣例。$A=\begin{pmatrix}0&1\\1&1\end{pmatrix}$，$A^2=A+I$，$a+b\alpha$ 對應 $aI+bA$。只有 $0,I,A,I+A$ 代表這個 $\mathrm{GF}(4)$，不是所有 $2\times2$ 矩陣。

# Frobenius 與 primitive polynomial

- 在 characteristic $p$ 中（$p$ 為質數，中間的二項係數都是 $p$ 的倍數）$(a+b)^p=a^p+b^p$，反覆 $m$ 次得 $(a+b)^q=a^q+b^q$（$q=p^m$）。這是 Frobenius 保持加法的性質，不是實數中的一般乘方規則。
- 不可約性要指定係數域。$\mathbb{F}_p$ 上 $n$ 次不可約 $f$ 使 $\mathbb{F}_p[x]/(f)$ 成為大小 $p^n$ 的 field。
- Primitive polynomial 要求不可約，且根 $\alpha$ 的乘法階為 $p^n-1$。不可約不保證選取的根是乘法群生成元。
  - $x^2+x+1$ 在 $\mathbb{F}_2$ 上不可約且 primitive，$\alpha$ 的階為 3；到了 $\mathbb{F}_4$ 分解成 $(x-\alpha)(x-(\alpha+1))$。
  - $x^2+1$ 在 $\mathbb{F}_3$ 上不可約，能建構 $\mathbb{F}_9$，但根 $\beta$ 的階為 4，小於 8，不是 primitive。
  - $x^2+1$ 在 $\mathbb{F}_2$ 上等於 $(x+1)^2$，是可約的。其商環有非零 $\alpha+1$ 滿足 $(\alpha+1)^2=0$，不能稱為 $\mathbb{F}_4$。

# 教學偏好

- 使用繁體中文、保留標準英文術語。從具體元素與算例銜接抽象定義，拆開每個等號的依據，尤其是 Frobenius 與根的代換。
- 不把同一域的不同表示混成不同結構，也不把數學 field 轉去解釋物理場。疑似語音誤辨的「舉證」先標示可能指矩陣。
- 詳細教學與精簡作業是不同交付。這份記錄只保存學習脈絡，不改動既有作業、期中小抄或講義。
