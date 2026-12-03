Measurements

All numbers were measured on the development laptop: Intel i7-9750H, 16 GB RAM, NVIDIA GTX 1650 (4 GB). Always write what was measured, with which settings, so the number can be repeated.

Chat model: qwen3.5:9b (via Ollama)

Test question (Arabic): "How much is the late payment fine?" (the answer is not in any document of this project).

Setting	Tokens generated	Total time	Eval rate
Thinking on (default)	1863	7 min 58 s	about 3.9 tokens/s
Thinking off (--think=false)	710	3 min 08 s	3.82 tokens/s
Size on disk: 6.6 GB (ollama list). Loaded in memory: 6.3 GB (ollama ps).
Processor split: 69% CPU / 31% GPU. Context length shown by ollama ps: 4096.
Prompt processing rate: 10.09 tokens/s (19 tokens) and 8.86 tokens/s (21 tokens). The samples are tiny, so measure again with a long prompt in step 3.5.
Turning thinking off cut the generated tokens by about 62%, but the speed per token stayed the same because the model mostly runs on the CPU.
Embedding model: bge-m3 (via Ollama)
Measurement	Value
Size on disk	1.2 GB
Loaded in memory (ollama ps)	689 MB, 100% GPU, context 4096
Dimensions	1024
First call (includes loading the model)	10,670 ms
Second call	72 ms

Test sentence: "How is the monthly water bill calculated?"

Retrieval quality

Not measured yet. Results will be added here after the golden set is run (step 6).