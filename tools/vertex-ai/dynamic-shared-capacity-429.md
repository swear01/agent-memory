---
title: Vertex AI Gemini shared capacity and 429 RESOURCE_EXHAUSTED
scope: tools/vertex-ai
status: verified-with-limits
updated: 2026-12-22
---

# Vertex AI Gemini throughput and 429

Vertex AI Gemini pay-as-you-go can use Dynamic Shared Quota (DSQ): requests draw from a shared pool whose availability changes with demand. When that pool lacks capacity, the request can be rejected with HTTP 429 `RESOURCE_EXHAUSTED`, commonly `Resource exhausted, please try again later`. This is a serving-capacity failure, not evidence that Cloud Billing is disabled or prepaid balance is empty. Provisioned Throughput is a separate paid option for reserved capacity; do not purchase it just to get a practice batch through without the user's explicit decision.

Google's error guide also lists project quota exhaustion as another 429 cause, so inspect the exact error and quota state before attributing every 429 to shared capacity. For `Resource exhausted, please try again` on pay-as-you-go/DSQ, Google describes temporary shared-pool demand and recommends retrying with exponential backoff; avoid rapid repeated requests. A 429 may clear as capacity changes. See [Vertex AI inference API errors](https://cloud.google.com/vertex-ai/generative-ai/docs/model-reference/api-errors) and [throughput quota / DSQ](https://docs.cloud.google.com/vertex-ai/generative-ai/docs/resources/throughput-quota).

## 429 batch 的處理

- 在 global endpoint 上出現 `Resource exhausted. Please try again later.` 時，停止該 batch，保留已成功的結果，稍後再重試。不要快速連續重送，避免打爆 endpoint。
- 區分 project quota 與 shared-pool 競爭需要檢查 quota 狀態。quota-info CLI 查詢沒有完成，因此兩者目前無法確定（未驗證）。
- 成功的 audio 上傳與回應只證明路徑可用，不代表產出的發音或 TOEFL 分數經過校準。
