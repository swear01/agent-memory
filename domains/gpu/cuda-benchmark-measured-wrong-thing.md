---
title: CUDA 效能量測：假的 md5 相符、量到別的程序、nice 造成的假退步，或 nsys 拖慢複製
scope: domains/gpu
status: active
updated: 2026-12-29
tags: [CUDA, benchmark, nsys, ncu]
---

- **「md5 相符」可能是假的。** 程式當掉時會比到上次留下的輸出檔。每次先刪輸出檔並檢查 exit code。
- 外面包 `timeout` 後，按 PID 取樣顯存的對象是 wrapper，顯存欄會是空的。
- `nvidia-smi` 會少報 managed memory。
- 執行前後查有沒有其他 compute process 時，排除自己的 process tree，否則腳本會一直重試並握著鎖。
- ncu 擷取是空的，可能是 kernel 名稱的 regex 沒對上。
- **nsys 會拖慢 pageable 複製。** 曾在 nsys 下量到 3–4 GB/s，直接量是 14.5 GB/s，改 pinned 的預估收益因此從 8% 掉到約 1%。複製速度不掛 profiler 量，而且每台都要量。
- 在腳本指令之間插計時指令，可能繞過內建腳本的 handler，跑成另一個流程。先核對總時間和不插時一致。
- **忙碌的主機上用 `nice 19` 量牆鐘時間，會出現假的大退步。** GPU 程式的主機端執行緒搶不到 CPU，時間會忽快忽慢（雙峰）。用正常優先權、新舊兩版交錯跑，取中位數；同時看 kernel 時間，kernel 沒變慢就先懷疑主機。
- **加速改動要在作者沒看過的輸入上再量。** 調參時用的那批圖全部變快，換一批卻可能慢好幾倍，常見原因是把昂貴的步驟提到便宜的篩選之前。

活躍 lane、熱點與暖跑見 [Nsight 判讀](nsight-warp-lanes-and-warm-runs.md)。
