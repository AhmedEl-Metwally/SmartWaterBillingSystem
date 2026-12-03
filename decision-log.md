Decision Log

Each entry records a decision, the reason behind it, and the alternatives that were considered.

Date	Decision	Why	Alternatives considered
2026-11	Keep all AI code in a separate project, SmartWaterBillingSystem.AI (it references Application; the API references it).	AI packages change quickly, so they stay isolated in one place. Tools and RAG can reuse the existing MediatR queries. A future MCP server can reuse the same project.	Put everything inside Infrastructure.
2026-11	AI settings live in appsettings.json under AISettings and are validated at startup.	Model names and URLs change while experimenting. A wrong value should stop the app at startup with a clear message instead of failing later.	Hard-code the values in the source code.
2026-11	Use qwen3.5:9b as the only chat model.	Chosen as the working model. Measured on this laptop: 69% CPU / 31% GPU (the model is larger than the 4 GB GPU memory) and about 3.8 tokens per second. See measurements.md.	Smaller models (not measured yet).
2026-12	Use bge-m3 as the working embedding model, as a candidate to be compared later.	The knowledge base is written in Arabic and English, and bge-m3 is multilingual. Measured: 1024 dimensions, 72 ms per call once loaded, 100% on the GPU.	nomic-embed-text (to be compared in step 3.4).